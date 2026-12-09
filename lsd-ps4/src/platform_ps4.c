/* PS4 OpenOrbis platform layer (OpenGL / Piglet + libScePad + libSceAudioOut) */
#include <orbis/libkernel.h>
#include <orbis/libgnm.h>
#include <orbis/libgnmx.h>
#include <orbis/video_out.h>
#include <orbis/audio_out.h>
#include <orbis/pad.h>
#include <orbis/ime_dialog.h>
#include <orbis/common_dialog.h>
#include <orbis/app_util.h>
#include <orbis/sysmodule.h>
#include <orbis/power.h>
#include <orbis/system_service.h>
#include <orbis/kernel.h>
#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>
#include <sys/stat.h>
#include <fcntl.h>
#include "common.h"

/* Heap size for newlib */
int _newlib_heap_size_user = 128 * 1024 * 1024;

static OrbisPadData g_prev_pad;
static uint32_t g_prev_held = 0;
static double g_last = 0;
static double g_quit_hold = 0;
static int g_have_dialog = 0;
static int g_ime_on = 0;
static int g_ime_have = 0;
static char g_ime_preset[64] = {0};
static SceImeDialogParam g_ime_param;
static SceImeDialogResult g_ime_result;
static SceWChar16 g_ime_title[64];
static SceWChar16 g_ime_initial[64];
static SceWChar16 g_ime_buf[SCE_IME_DIALOG_MAX_TEXT_LENGTH + 1];

/* Video/GL context */
static OrbisVideoOutHandle g_video_handle = -1;
static OrbisVideoOutBuffer g_video_buffers[2];
static int g_video_buffer_count = 2;
static int g_current_buffer = 0;
static int g_vsync = 1;
static uint32_t g_width = 1920;
static uint32_t g_height = 1080;

/* Audio */
#define AUDIO_GRAIN 1024
#define AUDIO_SAMPLE_RATE 44100
static SceAudioOutPort g_audio_port = -1;
static OrbisKernelThread g_audio_thread = 0;
static volatile int g_audio_run = 0;
static AudioMixFn g_mix_fn = NULL;
static OrbisKernelLwMutex g_audio_mutex;
static int g_audio_mutex_ok = 0;
static volatile double g_audio_load = 0;

/* Log threading */
#define LOG_QUEUE (64 * 1024)
static OrbisKernelLwMutex g_log_mutex;
static int g_log_mutex_ok = 0;
static char g_logq[LOG_QUEUE];
static unsigned g_logq_n = 0, g_log_dropped = 0;
static OrbisKernelSema g_log_sema = 0;
static int g_log_fd = -1;
static volatile int g_log_run = 0;
static OrbisKernelThread g_log_thread = 0;

/* Worker thread */
static OrbisKernelThread g_work_thread = 0;
static OrbisKernelSema g_work_sema = 0;
static OrbisKernelLwMutex g_work_mutex;
static int g_work_mutex_ok = 0;
static volatile int g_work_run = 0;
static WorkFn g_work_fn = NULL;
static void *g_work_arg = NULL;

/* Clock management */
static int g_clk_cpu = 0, g_clk_gpu = 0;

/* Forward declarations */
static int audio_thread_entry(uint64_t arg);
static int log_thread_entry(uint64_t arg);
static int work_thread_entry(uint64_t arg);
static void to_utf16(SceWChar16 *dst, size_t n, const char *src);

/* ---------------------------------------------------------------- platform init args */
int plat_init_args(int argc, char **argv)
{
    (void)argc;
    (void)argv;
    return 1;
}

/* ---------------------------------------------------------------- time */
double plat_seconds(void)
{
    OrbisKernelSysClock t;
    sceKernelGetProcessTime(&t);
    return (double)t / 1000000.0;
}

/* ---------------------------------------------------------------- paths */
const char *plat_data_dir(void) { return "/data/lsdr"; }
const char *plat_pak_path(void) { return "/data/lsdr/dreams.pak"; }
GLuint plat_backbuffer(void) { return 0; } /* We manage our own framebuffers */
const char *plat_write_dir(void) { return "/data/lsdr"; }
const char *plat_shot_dir(void) { return "/data/lsdr/shots"; }

/* ---------------------------------------------------------------- vsync */
void plat_set_vsync(int on)
{
    g_vsync = on;
}

int plat_vsync_on(void) { return g_vsync; }
void plat_after_shot(void) {}

/* ---------------------------------------------------------------- frame timing */
static double g_interval = 1.0 / 60.0, g_begin_prev = 0;
double plat_frame_interval(void) { return g_interval; }

/* ---------------------------------------------------------------- GPU/CPU clocks */
void plat_set_gpu_clock(int mhz)
{
    (void)mhz;
    /* PS4 clocks are managed by the system; we can only query */
    OrbisPowerClockFreq freq;
    if (scePowerGetClockFrequency(&freq) == 0) {
        lsd_log("clocks: CPU %d MHz, GPU %d MHz", freq.cpu, freq.gpu);
    }
}

void plat_check_clocks(void)
{
    OrbisPowerClockFreq freq;
    if (scePowerGetClockFrequency(&freq) != 0) return;
    if (!g_clk_cpu) {
        g_clk_cpu = freq.cpu;
        g_clk_gpu = freq.gpu;
        return;
    }
    if (freq.cpu != g_clk_cpu || freq.gpu != g_clk_gpu) {
        lsd_log("clocks changed by system: CPU %d -> %d, GPU %d -> %d",
                g_clk_cpu, freq.cpu, g_clk_gpu, freq.gpu);
    }
}

void plat_cpu_boost(int on) { (void)on; }
void plat_cpu_bench(void) {}

/* ---------------------------------------------------------------- keep awake */
void plat_keep_awake(void)
{
    sceKernelPowerTick(SCE_KERNEL_POWER_TICK_DEFAULT);
}

static int g_test_awake = 1;
void plat_test_keep_awake(int on) { g_test_awake = on; }

/* ---------------------------------------------------------------- memory logging */
void plat_log_memory(const char *when)
{
    OrbisKernelMemoryInfo info;
    if (sceKernelGetMemoryInfo(&info) == 0) {
        lsd_log("memory %s: free %zu KB, available %zu KB", when,
                info.free / 1024, info.available / 1024);
    }
}

/* ---------------------------------------------------------------- logging (async, threaded) */
void plat_log_lock(void)
{
    if (g_log_mutex_ok) sceKernelLockLwMutex(&g_log_mutex, 1, NULL);
}

void plat_log_unlock(void)
{
    if (g_log_mutex_ok) sceKernelUnlockLwMutex(&g_log_mutex, 1);
}

static void log_out(const char *s, unsigned n)
{
    if (g_log_fd < 0) {
        mkdir("/data/lsdr", 0777);
        g_log_fd = open("/data/lsdr/log.txt", O_WRONLY | O_CREAT | O_TRUNC, 0666);
    }
    if (g_log_fd >= 0)
        write(g_log_fd, s, n);
}

static unsigned log_take(char *out, unsigned cap)
{
    plat_log_lock();
    unsigned n = g_logq_n < cap ? g_logq_n : cap;
    memcpy(out, g_logq, n);
    g_logq_n = 0;
    unsigned dropped = g_log_dropped;
    g_log_dropped = 0;
    plat_log_unlock();
    if (dropped && n + 64 < cap)
        n += (unsigned)snprintf(out + n, cap - n, "[log: %u lines did not fit in the queue]\n", dropped);
    return n;
}

static int log_thread_entry(uint64_t arg)
{
    (void)arg;
    static char out[LOG_QUEUE + 128];
    while (g_log_run) {
        sceKernelWaitSema(g_log_sema, 1, NULL);
        unsigned n = log_take(out, sizeof(out));
        if (n) log_out(out, n);
    }
    return 0;
}

void plat_log_write(const char *s, size_t n)
{
    if (g_log_thread == 0) {
        plat_log_lock();
        log_out(s, (unsigned)n);
        plat_log_unlock();
        return;
    }
    plat_log_lock();
    if (g_logq_n + n <= LOG_QUEUE) {
        memcpy(g_logq + g_logq_n, s, n);
        g_logq_n += (unsigned)n;
    } else {
        g_log_dropped++;
    }
    int half = g_logq_n > LOG_QUEUE / 2;
    plat_log_unlock();
    if (half)
        sceKernelSignalSema(g_log_sema, 1);
}

static void log_stop_thread(void)
{
    if (g_log_thread) {
        g_log_run = 0;
        sceKernelSignalSema(g_log_sema, 1);
        sceKernelWaitThreadEnd(g_log_thread, NULL, NULL);
        sceKernelDeleteThread(g_log_thread);
        g_log_thread = 0;
    }
    static char out[LOG_QUEUE + 128];
    unsigned n = log_take(out, sizeof(out));
    if (n) log_out(out, n);
}

void plat_log_flush(void)
{
    log_stop_thread();
    if (g_log_fd >= 0) {
        close(g_log_fd);
        g_log_fd = -1;
    }
}

static void log_start_thread(void)
{
    if (g_log_thread || !g_log_mutex_ok || !g_log_sema)
        return;
    g_log_run = 1;
    OrbisKernelThread th;
    int ret = sceKernelCreateThread(&th, "lsd_logw", 0x10000100, 0x4000, 0, 0, NULL);
    if (ret == 0) {
        ret = sceKernelStartThread(th, 0, NULL);
        if (ret == 0)
            g_log_thread = th;
        else
            sceKernelDeleteThread(th);
    }
}

static void log_start(void)
{
    g_log_mutex_ok = sceKernelCreateLwMutex(&g_log_mutex, "lsd_log", 0, 0, NULL) == 0;
    g_log_sema = sceKernelCreateSema("lsd_log", 0, 0, 1, NULL);
    log_start_thread();
}

void plat_log_async(int on)
{
    if (on) log_start_thread();
    else log_stop_thread();
}

/* ---------------------------------------------------------------- init/shutdown */
int plat_init(int *width, int *height)
{
    mkdir("/data/lsdr", 0777);
    mkdir("/data/lsdr/shots", 0777);
    log_start();
    lsd_log("LSD Revamped PS4 %s (OpenOrbis)", LSD_VERSION);

    /* Load required sysmodules */
    sceSysmoduleLoadModule(SCE_SYSMODULE_PAD);
    sceSysmoduleLoadModule(SCE_SYSMODULE_AUDIO_OUT);
    sceSysmoduleLoadModule(SCE_SYSMODULE_IME_DIALOG);
    sceSysmoduleLoadModule(SCE_SYSMODULE_COMMON_DIALOG);
    sceSysmoduleLoadModule(SCE_SYSMODULE_APP_UTIL);

    /* Initialize AppUtil for dialogs */
    SceAppUtilInitParam init_param = {0};
    SceAppUtilBootParam boot_param = {0};
    g_have_dialog = sceAppUtilInit(&init_param, &boot_param) == 0;
    if (g_have_dialog) {
        SceCommonDialogConfigParam cfg = {0};
        sceCommonDialogConfigParamInit(&cfg);
        sceCommonDialogSetConfigParam(&cfg);
    }

    /* Initialize video output */
    OrbisVideoOutConfiguration config = {0};
    config.resolution = ORBIS_VIDEO_OUT_RESOLUTION_1920x1080;
    config.format = ORBIS_VIDEO_OUT_PIXEL_FORMAT_RGBA8;
    config.dr_mode = ORBIS_VIDEO_OUT_DR_MODE_SDR;
    config.flags = 0;
    int ret = sceVideoOutOpen(&g_video_handle, &config, g_video_buffer_count, g_video_buffers);
    if (ret < 0) {
        lsd_log("sceVideoOutOpen failed: 0x%08x", ret);
        return 0;
    }
    g_width = g_video_buffers[0].width;
    g_height = g_video_buffers[0].height;

    /* Initialize OpenGL/Piglet context (using orbisGl) */
    extern int orbisGlInit(uint32_t width, uint32_t height);
    if (orbisGlInit(g_width, g_height) != 0) {
        lsd_log("orbisGlInit failed");
        return 0;
    }
    /* Pass video handle to orbisGl for buffer flipping */
    extern void orbisGlSetVideoHandle(OrbisVideoOutHandle, OrbisVideoOutBuffer*, int);
    orbisGlSetVideoHandle(g_video_handle, g_video_buffers, g_video_buffer_count);

    /* Initialize pad */
    scePadInit();

    /* Set up CPU affinity: game thread on core 0, audio on core 1, worker on core 2 */
    OrbisKernelThread self = sceKernelGetThreadId();
    sceKernelSetThreadAffinity(self, 0x1); /* Core 0 */

    *width = g_width;
    *height = g_height;
    g_last = plat_seconds();
    lsd_log("display: %dx%d @ %.4f Hz", g_width, g_height, plat_refresh_hz());
    return 1;
}

void plat_shutdown(void)
{
    plat_audio_stop();
    plat_worker_stop();
    plat_log_flush();
    if (g_video_handle >= 0) {
        sceVideoOutClose(g_video_handle);
        g_video_handle = -1;
    }
    scePadTerm();
    if (g_have_dialog) sceAppUtilTerm();
    sceKernelExitProcess(0);
}

/* ---------------------------------------------------------------- message dialog */
void plat_present_message(const char *msg)
{
    lsd_log("message: %s", msg);
    if (!g_have_dialog) return;

    SceMsgDialogUserMessageParam up = {0};
    up.buttonType = SCE_MSG_DIALOG_BUTTON_TYPE_OK;
    up.msg = (const SceChar8 *)msg;
    SceMsgDialogParam p = {0};
    sceMsgDialogParamInit(&p);
    p.mode = SCE_MSG_DIALOG_MODE_USER_MSG;
    p.userMsgParam = &up;
    if (sceMsgDialogInit(&p) < 0) return;

    while (sceMsgDialogGetStatus() != SCE_COMMON_DIALOG_STATUS_FINISHED) {
        glClearColor(0, 0, 0, 1);
        glClear(GL_COLOR_BUFFER_BIT);
        orbisGlSwapBuffers(g_vsync);
    }
    sceMsgDialogTerm();
}

/* ---------------------------------------------------------------- input */
static float stick_norm(int16_t v)
{
    float f = (float)v / 32767.0f;
    if (f > 1) f = 1;
    if (f < -1) f = -1;
    return f;
}

int plat_frame_begin(Input *in, float *dt)
{
    double begin = plat_seconds();
    if (g_begin_prev > 0) g_interval = begin - g_begin_prev;
    g_begin_prev = begin;

    if (script_active()) {
        if (g_test_awake)
            sceKernelPowerTick(SCE_KERNEL_POWER_TICK_DEFAULT);
        g_last = plat_seconds();
        *dt = 1.0f / 60.0f;
        return script_input(in);
    }

    OrbisPadData pad = {0};
    scePadReadState(0, &pad);

    static const struct { uint32_t sce; uint32_t b; } map[] = {
        {SCE_PAD_BUTTON_UP, BTN_UP}, {SCE_PAD_BUTTON_DOWN, BTN_DOWN},
        {SCE_PAD_BUTTON_LEFT, BTN_LEFT}, {SCE_PAD_BUTTON_RIGHT, BTN_RIGHT},
        {SCE_PAD_BUTTON_CROSS, BTN_CROSS}, {SCE_PAD_BUTTON_CIRCLE, BTN_CIRCLE},
        {SCE_PAD_BUTTON_SQUARE, BTN_SQUARE}, {SCE_PAD_BUTTON_TRIANGLE, BTN_TRIANGLE},
        {SCE_PAD_BUTTON_L1, BTN_L}, {SCE_PAD_BUTTON_R1, BTN_R},
        {SCE_PAD_BUTTON_OPTIONS, BTN_START}, {SCE_PAD_BUTTON_SHARE, BTN_SELECT}
    };

    memset(in, 0, sizeof(*in));
    for (size_t i = 0; i < sizeof(map)/sizeof(map[0]); i++)
        if (pad.buttons & map[i].sce)
            in->held |= map[i].b;

    in->pressed = in->held & ~g_prev_held;
    g_prev_held = in->held;

    in->lx = stick_norm(pad.leftStick.x);
    in->ly = stick_norm(pad.leftStick.y);
    in->rx = stick_norm(pad.rightStick.x);
    in->ry = stick_norm(pad.rightStick.y);

    in->touch = 0; /* No touch on PS4 */

    double now = plat_seconds();
    double d = now - g_last;
    g_last = now;
    if (d < 0) d = 0;
    if (d > 0.1) d = 0.1;
    if (d > 1.0 / 40.0 && game_screen_covered()) d = 1.0 / 60.0;
    *dt = (float)d;

    /* Hold OPTIONS+SHARE for 2s to quit */
    if ((in->held & (BTN_START | BTN_SELECT)) == (BTN_START | BTN_SELECT)) {
        g_quit_hold += d;
        if (g_quit_hold > 2.0) return 0;
    } else {
        g_quit_hold = 0;
    }
    return 1;
}

void plat_frame_end(void)
{
    orbisGlSwapBuffers(g_vsync);
}

/* ---------------------------------------------------------------- IME (system keyboard) */
static void to_utf16(SceWChar16 *dst, size_t n, const char *src)
{
    size_t i = 0;
    for (; src[i] && i + 1 < n; i++)
        dst[i] = (unsigned char)src[i];
    dst[i] = 0;
}

int plat_text_input_begin(const char *title, const char *initial, int max_len)
{
    if (g_ime_on) return 0;
    if (g_ime_have) {
        lsd_log("keyboard: %s (test text '%s')", title, g_ime_preset);
        g_ime_on = 2;
        return 1;
    }
    if (!g_have_dialog) return 0;

    to_utf16(g_ime_title, 64, title);
    to_utf16(g_ime_initial, 64, initial);
    memset(g_ime_buf, 0, sizeof(g_ime_buf));

    sceImeDialogParamInit(&g_ime_param);
    g_ime_param.supportedLanguages = SCE_IME_LANGUAGE_ENGLISH;
    g_ime_param.languagesForced = 1;
    g_ime_param.type = SCE_IME_TYPE_BASIC_LATIN;
    g_ime_param.option = 0;
    g_ime_param.textBoxMode = SCE_IME_DIALOG_TEXTBOX_MODE_DEFAULT;
    g_ime_param.title = g_ime_title;
    g_ime_param.maxTextLength = (max_len > 0 && max_len < SCE_IME_DIALOG_MAX_TEXT_LENGTH) ? max_len : 31;
    g_ime_param.initialText = g_ime_initial;
    g_ime_param.inputTextBuffer = g_ime_buf;

    int r = sceImeDialogInit(&g_ime_param);
    if (r < 0) {
        lsd_log("keyboard: sceImeDialogInit failed (0x%08x)", r);
        return 0;
    }
    g_ime_on = 1;
    lsd_log("keyboard: open (%s)", title);
    return 1;
}

int plat_text_input_poll(char *out, size_t n)
{
    if (!g_ime_on) return -1;
    if (g_ime_on == 2) {
        g_ime_on = 0;
        g_ime_have = 0;
        snprintf(out, n, "%s", g_ime_preset);
        return 1;
    }
    if (sceImeDialogGetStatus() != SCE_COMMON_DIALOG_STATUS_FINISHED)
        return 0;

    memset(&g_ime_result, 0, sizeof(g_ime_result));
    sceImeDialogGetResult(&g_ime_result);
    int ok = g_ime_result.button == SCE_IME_DIALOG_BUTTON_ENTER;
    lsd_log("keyboard: %s (result 0x%x, button %d)", ok ? "entered" : "closed",
            (unsigned)g_ime_result.result, (int)g_ime_result.button);

    if (ok) {
        size_t i = 0;
        for (; g_ime_buf[i] && i + 1 < n; i++)
            out[i] = g_ime_buf[i] < 128 ? (char)g_ime_buf[i] : '?';
        out[i] = 0;
    }
    sceImeDialogTerm();
    g_ime_on = 0;
    return ok ? 1 : -1;
}

void plat_text_input_abort(void)
{
    if (g_ime_on == 1)
        lsd_log("keyboard: abort -> 0x%08x", sceImeDialogAbort());
}

void plat_text_input_set(const char *text)
{
    snprintf(g_ime_preset, sizeof(g_ime_preset), "%s", text);
    g_ime_have = 1;
}

/* ---------------------------------------------------------------- audio */
static int audio_thread_entry(uint64_t arg)
{
    (void)arg;
    g_audio_port = sceAudioOutOpenPort(SCE_AUDIO_OUT_PORT_TYPE_MAIN, AUDIO_GRAIN, AUDIO_SAMPLE_RATE, SCE_AUDIO_OUT_CHANNEL_STEREO);
    if (g_audio_port < 0) {
        lsd_log("audio: no output port (0x%08x); running silent", (unsigned)g_audio_port);
        return 0;
    }
    int vol[2] = {SCE_AUDIO_VOLUME_MAX, SCE_AUDIO_VOLUME_MAX};
    sceAudioOutSetVolume(g_audio_port, SCE_AUDIO_VOLUME_FLAG_L_CH | SCE_AUDIO_VOLUME_FLAG_R_CH, vol);

    static int16_t buf[2][AUDIO_GRAIN * 2] __attribute__((aligned(64)));
    int cur = 0;
    const double grain_us = AUDIO_GRAIN * 1000000.0 / AUDIO_SAMPLE_RATE;

    while (g_audio_run) {
        uint64_t t0 = sceKernelGetProcessTime();
        g_mix_fn(buf[cur], AUDIO_GRAIN);
        uint64_t t1 = sceKernelGetProcessTime();
        g_audio_load = g_audio_load * 0.95 + 0.05 * ((double)(t1 - t0) / grain_us);
        sceAudioOutOutput(g_audio_port, buf[cur]);
        cur ^= 1;
    }
    sceAudioOutOutput(g_audio_port, NULL);
    sceAudioOutClosePort(g_audio_port);
    g_audio_port = -1;
    return 0;
}

void plat_audio_start(AudioMixFn mix)
{
    if (!g_audio_mutex_ok) {
        g_audio_mutex_ok = sceKernelCreateLwMutex(&g_audio_mutex, "lsd_audio", 0, 0, NULL) == 0;
        if (!g_audio_mutex_ok) {
            lsd_log("audio: no mutex; running silent");
            return;
        }
    }
    g_mix_fn = mix;
    g_audio_run = 1;
    /* Audio thread on core 1 */
    int ret = sceKernelCreateThread(&g_audio_thread, "lsd_audio", 0x10000100, 0x10000, 0, 0x2, NULL);
    if (ret == 0) {
        ret = sceKernelStartThread(g_audio_thread, 0, NULL);
        if (ret != 0) {
            sceKernelDeleteThread(g_audio_thread);
            g_audio_thread = 0;
        }
    }
    if (!g_audio_thread) {
        lsd_log("audio: thread failed; running silent");
        g_audio_run = 0;
    }
}

void plat_audio_stop(void)
{
    if (g_audio_thread) {
        g_audio_run = 0;
        sceKernelWaitThreadEnd(g_audio_thread, NULL, NULL);
        sceKernelDeleteThread(g_audio_thread);
        g_audio_thread = 0;
    }
}

void plat_audio_pump(float dt) { (void)dt; }
double plat_audio_latency(void) { return (double)AUDIO_GRAIN / AUDIO_SAMPLE_RATE; }
double plat_refresh_hz(void) { return 60.0; } /* PS4 is 60Hz */

void plat_audio_lock(void)
{
    if (!g_audio_mutex_ok) return;
    if (sceKernelTryLockLwMutex(&g_audio_mutex, 1) >= 0) return;
    uint64_t t0 = sceKernelGetProcessTime();
    sceKernelLockLwMutex(&g_audio_mutex, 1, NULL);
    static volatile double g_lock_wait_us = 0;
    g_lock_wait_us += (double)(sceKernelGetProcessTime() - t0);
}

double plat_audio_lock_wait_ms(void)
{
    static volatile double g_lock_wait_us = 0;
    double ms = g_lock_wait_us / 1000.0;
    g_lock_wait_us = 0;
    return ms;
}

void plat_audio_unlock(void)
{
    if (g_audio_mutex_ok) sceKernelUnlockLwMutex(&g_audio_mutex, 1);
}

double plat_audio_load(void) { return g_audio_load; }

/* ---------------------------------------------------------------- worker thread */
static int work_thread_entry(uint64_t arg)
{
    (void)arg;
    for (;;) {
        sceKernelWaitSema(g_work_sema, 1, NULL);
        if (!g_work_run) break;
        g_work_fn(g_work_arg);
    }
    return 0;
}

int plat_worker_start(WorkFn fn, void *arg)
{
    plat_worker_stop();
    if (!g_work_mutex_ok)
        g_work_mutex_ok = sceKernelCreateLwMutex(&g_work_mutex, "lsd_work", 0, 0, NULL) == 0;
    g_work_sema = sceKernelCreateSema("lsd_work", 0, 0, 1, NULL);
    if (!g_work_mutex_ok || !g_work_sema) {
        lsd_log("worker: no semaphore/mutex");
        if (g_work_sema) sceKernelDeleteSema(g_work_sema);
        g_work_sema = 0;
        return 0;
    }
    g_work_fn = fn;
    g_work_arg = arg;
    g_work_run = 1;
    int ret = sceKernelCreateThread(&g_work_thread, "lsd_work", 0x10000100, 0x40000, 0, 0x2, NULL);
    if (ret == 0) {
        ret = sceKernelStartThread(g_work_thread, 0, NULL);
        if (ret != 0) {
            sceKernelDeleteThread(g_work_thread);
            g_work_thread = 0;
        }
    }
    if (!g_work_thread) {
        lsd_log("worker: thread failed");
        if (g_work_sema) sceKernelDeleteSema(g_work_sema);
        g_work_sema = 0;
        g_work_run = 0;
        return 0;
    }
    return 1;
}

void plat_worker_kick(void)
{
    if (g_work_sema) sceKernelSignalSema(g_work_sema, 1);
}

void plat_worker_stop(void)
{
    if (g_work_thread) {
        g_work_run = 0;
        sceKernelSignalSema(g_work_sema, 1);
        sceKernelWaitThreadEnd(g_work_thread, NULL, NULL);
        sceKernelDeleteThread(g_work_thread);
        g_work_thread = 0
    }
    if (g_work_sema) {
        sceKernelDeleteSema(g_work_sema);
        g_work_sema = 0;
    }
}

void plat_worker_lock(void)
{
    if (g_work_mutex_ok) sceKernelLockLwMutex(&g_work_mutex, 1, NULL);
}

void plat_worker_unlock(void)
{
    if (g_work_mutex_ok) sceKernelUnlockLwMutex(&g_work_mutex, 1);
}

/* ---------------------------------------------------------------- task threads (one-off) */
typedef struct { WorkFn fn; void *arg; } TaskStart;

static int task_thread_entry(uint64_t arg)
{
    TaskStart *t = (TaskStart *)arg;
    t->fn(t->arg);
    return 0;
}

int plat_task_start(WorkFn fn, void *arg, int core)
{
    TaskStart t = {fn, arg};
    uint32_t affinity = (core == 2) ? 0x2 : 0x4; /* Core 1 or 2 (0 is game) */
    OrbisKernelThread th;
    int ret = sceKernelCreateThread(&th, "lsd_task", 0x10000100, 0x10000, 0, affinity, NULL);
    if (ret == 0) {
        ret = sceKernelStartThread(th, sizeof(t), &t);
        if (ret == 0) return (int)th;
        sceKernelDeleteThread(th);
    }
    lsd_log("task thread failed (0x%08x): running it here", ret);
    fn(arg);
    return -1;
}

void plat_task_join(int task)
{
    if (task < 0) return;
    sceKernelWaitThreadEnd((OrbisKernelThread)task, NULL, NULL);
    sceKernelDeleteThread((OrbisKernelThread)task);
}

void plat_task_yield(void) { sceKernelDelayThread(100); }

void plat_wait_until(double t)
{
    double now = plat_seconds();
    if (t > now + 0.0005)
        sceKernelDelayThread((uint64_t)((t - now) * 1e6));
}

/* ---------------------------------------------------------------- web browser */
void plat_open_url(const char *url)
{
    SceAppUtilWebBrowserParam p = {0};
    p.str = url;
    p.strlen = strlen(url);
    p.launchMode = 1;
    int r = sceAppUtilLaunchWebBrowser(&p);
    lsd_log("opening %s in web browser (0x%08x)", url, (unsigned)r);
}
