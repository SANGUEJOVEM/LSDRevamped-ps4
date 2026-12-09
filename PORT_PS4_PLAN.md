# LSD: Revamped — PS4 Port Plan (GoldHEN / .fpkg)

> **Branch:** `ps4-port` | **Base:** Unity 2021.3 LTS / C# / HDRP-ish custom renderer  
> **Target:** PS4 5.05/6.72/9.00 (GoldHEN) — Orbis OS (FreeBSD 9 derived)  
> **Output:** `.fpkg` installable on jailbroken console

---

## 1. REPOSITORY MAP

```
LSDRevamped/
├── LSDR/                          # Unity project root
│   ├── Assets/
│   │   ├── Scripts/
│   │   │   ├── Audio/             # MusicSystem, VideoPlayerVolumeSetter, LinuxAudioRetry
│   │   │   ├── Dream/             # DreamSystem, DreamSequence (core gameplay loop)
│   │   │   ├── Entities/          # Player, Greyman, Original (LBDTileMap, TODAnimation)
│   │   │   ├── Game/              # EntryPoint, GameLoadSystem, GameSaveSystem, SettingsSystem, ModLoaderSystem, PauseSystem, GameExitSystem
│   │   │   ├── InputManagement/   # ControlSchemeLoaderSystem, InputActions (Unity Input System 1.7)
│   │   │   ├── IO/                # LBDReaderSystem, LBDFastMeshSystem, OBJReader, ResourceHandlers (LBD/TIX/MOM/Texture2D)
│   │   │   ├── Lua/               # MoonSharp 2.0 (dream scripting)
│   │   │   ├── SDK/               # LibLSDUnity bridge (TIM/TIX→Texture2D, TMD→Mesh)
│   │   │   ├── Torii/             # **Custom framework** (Audio, Binding, Console, Coroutine, Event, Graphics, Pooling, Resource, Serialization, UI, Util, UnityEditor)
│   │   │   ├── UI/                # Settings, Pause, Title, Credits, Modal (uGUI + Torii UI)
│   │   │   ├── Util/              # OpenLogDirectoryInputListener, LSDUtil, Editor tools
│   │   │   └── Visual/            # Screenshotter, TIXTexture2D
│   │   ├── Shaders/               # 20+ custom shaders (PSX dither, affine, sky, water, diffuse sets)
│   │   └── Resources/             # Built-in mods, control schemes
│   ├── Packages/
│   │   ├── com.figglewatts.lsdr.sdk/  # SDK package (LibLSDUnity, shaders, assets)
│   │   └── manifest.json          # 50+ Unity package deps (see audit below)
│   ├── ProjectSettings/           # Unity 2021.3 config
│   └── packages.config            # NuGet: NVorbis, protobuf-net, SharpZipLib, MoonSharp
└── libLSD/                        # C# library (PS1 format parsers: LBD, TMD, TIM, TIX, MOM, MML, SEQ, VAB, VAG)
    └── src/libLSD/Formats/        # Pure C#, no Unity deps — **portable to C/C++**
```

---

## 2. DEPENDENCY AUDIT — WHAT BREAKS ON PS4 (ORBIS)

| Subsystem | File(s) | Issue | Severity |
|-----------|---------|-------|----------|
| **File I/O (saves, mods, settings, control schemes)** | `GameSaveSystem.cs:35`, `SettingsSystem.cs:66`, `ModLoaderSystem.cs:18`, `ControlSchemeLoaderSystem.cs:48`, `LBDFastMeshSystem.cs:32`, `ConsoleCommandHistory.cs:12`, `Screenshotter.cs` | `Application.persistentDataPath` → `/data/LSDRevamped/` on PS4; `Application.streamingAssetsPath` → `/app0/streamingAssets/` (read-only). **Needs abstraction layer.** | 🔴 Critical |
| **Directory enumeration** | `ModLoaderSystem.cs:53,125`, `ControlSchemeLoaderSystem.cs:95`, `LBDFastMeshSystem.cs:38` | `Directory.GetDirectories/GetFiles` — works on Orbis but paths differ. | 🟡 Medium |
| **File.Open/ReadAllBytes/WriteAllText** | All `ResourceHandlers/*.cs`, `OBJReader.cs`, `ToriiSerializer.cs` | `System.IO.File` works on Orbis **if path is valid**. Must redirect to `/data/LSDRevamped/` for writes. | 🟡 Medium |
| **Unity VideoPlayer** | `IntroVideoController.cs`, `VideoPlayerVolumeSetter.cs` | `UnityEngine.Video.VideoPlayer` **not supported** on PS4 (no hardware decoder in Unity's PS4 module). Must replace with native `SceVideo` or pre-render to texture stream. | 🔴 Critical |
| **Unity Input System 1.7** | `ControlSchemeLoaderSystem.cs`, `InputActions` (generated), `IntroVideoController.cs:40` | **Supported** on PS4 via `UnityEngine.PS4.Input` backend, but `Keyboard`/`Mouse` classes return null. Must map **DualShock4 → Gamepad** exclusively. | 🟡 Medium |
| **Screen.SetResolution / DisplayOptions** | `SettingsSystem.cs:131`, `DisplayOptions.cs:25` | `Screen.resolutions` / `Display.main.systemWidth` → **fixed 1920×1080** on PS4. No resolution picker. | 🟡 Medium |
| **QualitySettings / VSync** | `SettingsSystem.cs:144,170` | Works but limited preset count. VSync tied to display refresh (60 Hz). | 🟢 Low |
| **AudioSettings.Reset** | `LinuxAudioRetry.cs` | **No-op** on PS4 (audio init is deterministic). Remove. | 🟢 Low |
| **Process.Start (open folder)** | `OpenLogDirectoryInputListener.cs:39,44,49`, `MenuTools.cs` | **Impossible** on console. Strip or `#if UNITY_EDITOR`. | 🔴 Critical |
| **StandaloneFileBrowser / System.Windows.Forms** | *Not found in codebase* | Good — none used. | — |
| **MoonSharp (Lua 2.0)** | `packages.config`, `LuaManager.cs` | **Pure C#** — works on Orbis (AOT-safe with `Preserve` attributes). | 🟢 Low |
| **protobuf-net / SharpZipLib / NVorbis** | `packages.config` | **Pure C#** — work on Orbis. NVorbis needs Vorbis files → **convert to ATRAC9** for PS4 native playback. | 🟡 Medium |
| **Torii Framework (custom)** | `Assets/Scripts/Torii/**` | **100% C#** — portable. `Torii.UnityEditor` namespace must be stripped (`#if UNITY_EDITOR`). | 🟢 Low |
| **Unity Ads / Analytics / Purchasing / Collab** | `manifest.json` | **Strip entirely** — no PS4 support, adds bloat. | 🔴 Critical |
| **XR / VR modules** | `manifest.json` | **Strip** — not targeting PSVR. | 🔴 Critical |
| **Linux toolchain package** | `manifest.json` | `com.unity.toolchain.linux-x86_64` — irrelevant. | 🟢 Low |
| **Shader Graph / URP / HDRP** | *Not used* | Good — uses built-in render pipeline with custom shaders. | — |

---

## 3. PORT STRATEGY — TWO PATHS

### PATH A: Unity PS4 Build Support + Sony Orbis SDK (Official)
| | |
|---|---|
| **Prereqs** | Unity 2021.3 LTS + **PS4 Build Support module** (requires Sony partner access) + **Orbis SDK 9.00+** + **PS4 devkit OR testkit** |
| **Workflow** | 1. Switch Unity target to `PS4`  2. Fix all `#if UNITY_PS4` compile errors  3. Build `.elf` → `orbis-pub-gen` → `.fpkg` |
| **Pros** | Native Unity runtime, managed C#, AssetBundles work, VideoPlayer *may* work via Sony codec, profiler/debugger via LAN |
| **Cons** | **Requires Sony NDA/partner status**, devkit hardware ($$), cannot distribute toolchain, legal risk for homebrew |
| **Effort** | ~3–4 weeks for compile fixes + SDK setup |

### PATH B: OpenOrbis + SDL2 + OpenGL (Open Source, No Sony SDK)
| | |
|---|---|
| **Prereqs** | **OpenOrbis toolchain** (Clang/LLVM targeting Orbis), **SDL2-Orbis**, **OpenGL-ES 2/3 wrapper** (libGNM / GNMX), **liborbis** (homebrew syscalls) |
| **Workflow** | 1. **Rewrite engine core in C/C++** using `libLSD` logic as reference  2. Port shaders to GLSL (PSGL / GNM)  3. Reimplement: DreamSystem, LBD/TMD/TIX loaders, audio (ATRAC9 via libatrac9), input (libScePad), save I/O (sceFile)  4. Link → `.elf` → `orbis-pub-gen` (open) → `.fpkg` |
| **Pros** | **Zero Sony proprietary code**, runs on retail + testkit, fully open toolchain, smaller binary, total control |
| **Cons** | **Massive rewrite** (Unity → custom engine), no Unity Editor iteration, must reimplement UI, physics, coroutines, Lua binding |
| **Effort** | ~6–12 months for feature parity |

---

## 4. RECOMMENDATION: **PATH A (Unity PS4) IF YOU HAVE SDK ACCESS**  
**Otherwise → PATH B (OpenOrbis) is the only legal route for homebrew distribution.**

> **QUESTION FOR YOU:**  
> Do you have **Unity PS4 Build Support + Orbis SDK** installed on this machine (or access to a devkit)?  
> - **YES** → We refactor C# in-place, add `#if UNITY_PS4` shims, build via Unity → `.fpkg`.  
> - **NO** → We start **OpenOrbis C/C++ rewrite** using `libLSD` as the format spec.

---

## 5. IMMEDIATE ACTION — ABSTRACTION LAYER (BRANCH `ps4-port`)

Regardless of path, **these abstractions are required now**. Creating stubs in `LSDR/Assets/Scripts/Platform/`:

### 5.1 `IPlatformIO` — File/Save Abstraction
```csharp
// LSDR/Assets/Scripts/Platform/IPlatformIO.cs
namespace LSDR.Platform
{
    public interface IPlatformIO
    {
        string SaveDataRoot { get; }           // /data/LSDRevamped/
        string StreamingAssetsRoot { get; }    // /app0/streamingAssets/
        string PersistentDataRoot { get; }     // alias for SaveDataRoot
        
        bool FileExists(string path);
        byte[] ReadAllBytes(string path);
        void WriteAllBytes(string path, byte[] data);
        string ReadAllText(string path);
        void WriteAllText(string path, string text);
        void CreateDirectory(string path);
        bool DirectoryExists(string path);
        string[] GetDirectories(string path);
        string[] GetFiles(string path, string pattern);
        void DeleteFile(string path);
    }
}
```

### 5.2 `PlatformIO_PS4.cs` (stub — implements via `sceFile` / `System.IO` with remapped roots)
```csharp
// LSDR/Assets/Scripts/Platform/PlatformIO_PS4.cs
#if UNITY_PS4 || ORBIS
namespace LSDR.Platform
{
    public class PlatformIO_PS4 : IPlatformIO
    {
        public string SaveDataRoot => "/data/LSDRevamped/";
        public string StreamingAssetsRoot => "/app0/streamingAssets/";
        public string PersistentDataRoot => "/data/LSDRevamped/";
        
        // TODO: Implement via System.IO (works on Orbis) or native sceFile for perf
        public bool FileExists(string path) => System.IO.File.Exists(Remap(path));
        public byte[] ReadAllBytes(string path) => System.IO.File.ReadAllBytes(Remap(path));
        public void WriteAllBytes(string path, byte[] data) => System.IO.File.WriteAllBytes(Remap(path), data);
        public string ReadAllText(string path) => System.IO.File.ReadAllText(Remap(path));
        public void WriteAllText(string path, string text) => System.IO.File.WriteAllText(Remap(path), text);
        public void CreateDirectory(string path) => System.IO.Directory.CreateDirectory(Remap(path));
        public bool DirectoryExists(string path) => System.IO.Directory.Exists(Remap(path));
        public string[] GetDirectories(string path) => System.IO.Directory.GetDirectories(Remap(path));
        public string[] GetFiles(string path, string pattern) => System.IO.Directory.GetFiles(Remap(path), pattern);
        public void DeleteFile(string path) => System.IO.File.Delete(Remap(path));
        
        private string Remap(string path)
        {
            // Redirect Application.persistentDataPath → /data/LSDRevamped/
            // Redirect Application.streamingAssetsPath → /app0/streamingAssets/
            if (path.Contains("persistentDataPath") || path.Contains("saves") || path.Contains("settings") || path.Contains("new-input-schemes"))
                return path.Replace(Application.persistentDataPath, SaveDataRoot);
            if (path.Contains("streamingAssetsPath") || path.Contains("mods"))
                return path.Replace(Application.streamingAssetsPath, StreamingAssetsRoot);
            return path;
        }
    }
}
#endif
```

### 5.3 `PlatformIO_Desktop.cs` (editor/PC fallback)
```csharp
// LSDR/Assets/Scripts/Platform/PlatformIO_Desktop.cs
#if UNITY_EDITOR || UNITY_STANDALONE
namespace LSDR.Platform
{
    public class PlatformIO_Desktop : IPlatformIO
    {
        public string SaveDataRoot => Application.persistentDataPath;
        public string StreamingAssetsRoot => Application.streamingAssetsPath;
        public string PersistentDataRoot => Application.persistentDataPath;
        // ... pass-through to System.IO
    }
}
#endif
```

### 5.4 `PlatformInput` — DualShock4 Mapping
```csharp
// LSDR/Assets/Scripts/Platform/IPlatformInput.cs
namespace LSDR.Platform
{
    public interface IPlatformInput
    {
        Vector2 GetLeftStick();
        Vector2 GetRightStick();
        bool GetButtonSouth();   // Cross
        bool GetButtonEast();    // Circle
        bool GetButtonWest();    // Square
        bool GetButtonNorth();   // Triangle
        bool GetL1(); bool GetR1();
        bool GetL2(); bool GetR2();
        bool GetL3(); bool GetR3();
        bool GetDPadUp(); bool GetDPadDown(); bool GetDPadLeft(); bool GetDPadRight();
        bool GetOptions(); bool GetTouchpadClick();
        bool IsGamepadConnected { get; }
    }
}
```

### 5.5 `PlatformVideo` — Intro Video Replacement
```csharp
// LSDR/Assets/Scripts/Platform/IPlatformVideo.cs
namespace LSDR.Platform
{
    public interface IPlatformVideo
    {
        void PlayIntroVideo(Action onComplete); // Play pre-baked texture stream or skip
        void Stop();
    }
}
```

---

## 6. FILES TO MODIFY (FIRST PASS)

| File | Change |
|------|--------|
| `GameSaveSystem.cs` | Inject `IPlatformIO`, replace `_saveDataDirectory` → `PlatformIO.SaveDataRoot + "saves/"` |
| `SettingsSystem.cs` | Inject `IPlatformIO`, replace `SettingsPath` → `PlatformIO.PersistentDataRoot + "settings.json"` |
| `ModLoaderSystem.cs` | Inject `IPlatformIO`, replace `_modsDirectory` → `PlatformIO.StreamingAssetsRoot + "mods/"` + platform fragment `ps4/` |
| `ControlSchemeLoaderSystem.cs` | Inject `IPlatformIO`, replace `_controlSchemesPath` → `PlatformIO.PersistentDataRoot + "input-schemes/"` |
| `LBDFastMeshSystem.cs` | Inject `IPlatformIO`, replace `Application.streamingAssetsPath` usage |
| `ConsoleCommandHistory.cs` | Inject `IPlatformIO`, replace history path |
| `Screenshotter.cs` | Inject `IPlatformIO`, replace screenshot dir |
| `IntroVideoController.cs` | Replace `VideoPlayer` with `IPlatformVideo` implementation |
| `OpenLogDirectoryInputListener.cs` | Wrap in `#if UNITY_EDITOR` — **delete on PS4** |
| `LinuxAudioRetry.cs` | Wrap in `#if UNITY_STANDALONE_LINUX` — **delete on PS4** |
| `manifest.json` | **Remove**: `com.unity.ads`, `com.unity.analytics`, `com.unity.purchasing`, `com.unity.collab-proxy`, `com.unity.modules.vr`, `com.unity.modules.xr`, `com.unity.xr.legacyinputhelpers`, `com.unity.toolchain.linux-x86_64`, `com.unity.toolchain.macos-x86_64-linux-x86_64` |
| `packages.config` | Keep all (NVorbis→ATRAC9 later, others pure C#) |

---

## 7. SHADER PORT NOTES

| Shader | PS4 Notes |
|--------|-----------|
| `PSXDither.shader` | Port to GLSL (ordered dither 4×4 matrix) — works on GNM |
| `LSDRSky.shader` / `LSDSkyGradient.shader` | Procedural sky — port math to compute shader or vertex/fragment |
| `ClassicDiffuse*.shader` / `RevampedDiffuse*.shader` | Affine mapping (PS1 wobble) — implement in vertex shader via `gl_Position` manipulation |
| `ClassicWater.shader` | Scroll UV + vertex displacement — trivial port |
| All shaders use `Texture2D` from TIX VRAM atlas | Keep VRAM atlas layout (2056×512) — upload as single `sceGnmTexture` |

---

## 8. AUDIO PIPELINE

| Format | Current | PS4 Target |
|--------|---------|------------|
| Music (SEQ/VAB) | NVorbis → OGG → `AudioClip` | **ATRAC9** (native HW decode) — use `libatrac9` + `SceAudioOut` |
| SFX (VAG) | `ToriiAudioClipHandler` → `AudioClip` | **VAG → ATRAC9** transcode at build time |
| Video audio | `VideoPlayer` | Mux into ATRAC9 stream |

**Action:** Add build step `Tools/ConvertAudioToAtrac9.cs` (Editor script) to transcode all `StreamingAssets/Audio/*.ogg` → `*.at9`.

---

## 9. BUILD PIPELINE (PATH A)

```
Unity (PS4 target)
    │
    ├─► Build .elf (Development / Release)
    │
    ├─► orbis-pub-gen (Sony CLI)
    │     ├─► param.sfo (TITLE_ID: LSDREVAMP)
    │     ├─► icon0.png (512×512)
    │     ├─► pic1.png (1920×1080)
    │     └─► sce_sys/
    │
    └─► LSDRevamped.fpkg  (install via GoldHEN)
```

**CI/CD:** GitHub Actions with `orbis-pub-gen` Docker image (if licensed) or local build only.

---

## 10. NEXT STEPS — YOUR CALL

1. **Confirm path**: Do you have **Unity PS4 + Orbis SDK**? (YES → Path A, NO → Path B)
2. **If Path A**: I'll create the `Platform/` abstraction layer, wire DI via `GameLoadSystem`, strip manifest, add `#if UNITY_PS4` guards.
3. **If Path B**: I'll scaffold OpenOrbis CMake project, port `libLSD` → C, write GNM renderer, SDL2 input, scePad, sceFile, sceAudioOut.

**Awaiting your answer before writing any more code.**  
The `ps4-port` branch is ready — just say the word.