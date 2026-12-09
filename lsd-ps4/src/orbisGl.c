/* orbisGl - OpenGL ES 2 via Piglet (libScePigletv2VSH) for PS4 OpenOrbis */
#include "orbisGl.h"
#include <orbis/libkernel.h>
#include <orbis/pigletv2.h>
#include <orbis/video_out.h>
#include <stdlib.h>
#include <stdio.h>

static OrbisVideoOutHandle g_video_handle = -1;
static OrbisVideoOutBuffer g_video_buffers[2];
static int g_video_buffer_count = 2;
static int g_current_buffer = 0;
static int g_vsync = 1;
static uint32_t g_fb_width = 1920;
static uint32_t g_fb_height = 1080;
static int g_piglet_init = 0;

int orbisGlInit(uint32_t width, uint32_t height)
{
    g_fb_width = width;
    g_fb_height = height;

    int ret = scePigletv2Init(width, height);
    if (ret < 0) {
        printf("orbisGl: scePigletv2Init failed: 0x%08x\n", ret);
        return -1;
    }
    g_piglet_init = 1;
    printf("orbisGl: initialized %dx%d via Piglet\n", width, height);
    return 0;
}

void orbisGlSwapBuffers(int vsync)
{
    g_vsync = vsync;
    if (!g_piglet_init) return;

    scePigletv2SwapBuffers();
    if (g_video_handle >= 0) {
        sceVideoOutFlip(g_video_handle, g_current_buffer, vsync ? 1 : 0);
        g_current_buffer = (g_current_buffer + 1) % g_video_buffer_count;
    }
    if (vsync) sceVideoOutWaitForFlip(g_video_handle);
}

void orbisGlShutdown(void)
{
    if (g_piglet_init) {
        scePigletv2Term();
        g_piglet_init = 0;
    }
    printf("orbisGl: shutdown\n");
}

GLuint orbisGlGetFramebuffer(void) { return 0; }

void orbisGlGetFramebufferSize(int *width, int *height)
{
    if (width) *width = g_fb_width;
    if (height) *height = g_fb_height;
}

/* Set video handle from platform layer */
void orbisGlSetVideoHandle(OrbisVideoOutHandle handle, OrbisVideoOutBuffer *buffers, int count)
{
    g_video_handle = handle;
    if (buffers && count > 0) {
        for (int i = 0; i < count && i < 2; i++) g_video_buffers[i] = buffers[i];
        g_video_buffer_count = count;
    }
}