# LSD Revamped - PS4 Port (OpenOrbis)

This is a native C/C++ port of LSD Revamped for PlayStation 4 using the OpenOrbis toolchain. It's based on the excellent [PS Vita port](https://github.com/arielxflores/LSDRevamped-Vita) by arielxflores.

## Requirements

### On Windows (Host)
- Windows 10/11 with WSL2 enabled
- Ubuntu 22.04 or later installed in WSL2

### In WSL2 (Ubuntu)
```bash
# Install dependencies
sudo apt update && sudo apt install -y \
    build-essential cmake ninja-build git python3 python3-pip \
    python3-numpy python3-pil python3-yaml ffmpeg \
    libssl-dev pkg-config wget curl unzip

# Install .NET SDK (for PkgTool.Core)
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update && sudo apt install -y dotnet-sdk-8.0
```

## Setting Up OpenOrbis Toolchain

### Option 1: Use Pre-built Toolchain (Recommended)
```bash
cd ~
git clone --recursive https://github.com/OpenOrbis/openorbis-sdk.git
cd openorbis-sdk
./build.sh
# This installs to /opt/openorbis
```

### Option 2: Use Docker
```bash
docker pull openorbis/sdk:latest
# Then mount your project and build inside container
```

## Building the Game Data

Before building the FPKG, you need to convert the game assets:

```bash
# From the lsd-ps4 directory in WSL2
cd /mnt/c/Users/mathe/LSDRevamped/lsd-ps4
python3 tools/build_data_ps4.py --out lsdr-data --jobs 4
```

This will:
1. Clone LSD Revamped at the correct commit
2. Download LFS files (dreams, videos, music, etc.)
3. Convert all assets to the Vita/PS4 format
4. Pack them into `.pak` files in `lsdr-data/lsdr/`

**Copy the resulting `lsdr-data/lsdr/` folder to `/data/lsdr/` on your PS4** (via FTP or USB).

## Building the FPKG

### From Windows (using WSL2)
```cmd
# In PowerShell or cmd from the lsd-ps4 folder
wsl -d Ubuntu -- bash -c "cd /mnt/c/Users/mathe/LSDRevamped/lsd-ps4 && make"
```

### From Inside WSL2
```bash
cd /mnt/c/Users/mathe/LSDRevamped/lsd-ps4
make
```

### Build Output
- `build/ps4/eboot.bin` - Signed ELF executable
- `build/ps4/param.sfo` - Application metadata
- `build/ps4/LSDR00001_01.00.fpkg` - **Install this on your PS4 with GoldHEN**

## Installing on PS4

### Quick Install (Recommended) — Use the Wizard Installer

**The easiest way to install LSD: Revamped on PS4 is using the provided Wizard installer.**

1. Download the latest release: `LSDRevamped_PS4_Wizard.zip` from [Releases](https://github.com/SANGUEJOVEM/LSDRevamped-ps4/releases)
2. Extract the zip to a folder on your PC
3. Run `LSDRevamped_PS4_Wizard.exe`
4. Choose your installation method:
   - **Option A — Prepare folder on PC/USB**: Creates a ready-to-copy folder structure with the PKG, all `.pak` files, and required `.sprx` libraries. Copy the folder to a USB drive, then on PS4 use GoldHEN File Manager to copy `data/` to the root of the internal HDD (`/data/`).
   - **Option B — Direct FTP to PS4**: Enter your PS4's IP address (GoldHEN FTP runs on port 2121). The wizard uploads everything directly to your PS4 and saves the PKG to your Desktop for manual installation.
5. Click **INSTALAR** and wait for completion
6. Install the `.pkg` on PS4: Settings → Debug Settings → Game → Package Installer
7. Launch the game from the PS4 home screen

### Manual Install (Advanced)

1. Enable GoldHEN on your PS4 (5.05/6.72/7.00/7.55/9.00/10.00/11.00)
2. Copy the `.fpkg` file to a USB drive or transfer via FTP
3. On PS4: Settings → Debug Settings → Game → Package Installer
4. Select the `.fpkg` and install
5. Copy the `lsdr/` folder from `lsdr-data/` to `/data/lsdr/` on PS4:
   ```bash
   # Via FTP (using GoldHEN FTP server on port 2121)
   # Or via USB to /mnt/usb0/ then copy in GoldHEN file manager
   ```
6. **Required libraries**: Copy `libScePigletv2VSH.sprx` and `libSceShaccVSH.sprx` to `/data/self/system/common/lib/` on PS4 (the wizard does this automatically)

---

## Controls (PS4)

| Action | Button |
|--------|--------|
| Move / Look | Left Stick / Right Stick |
| Walk/Run | L2 (hold) / R2 (hold) |
| Jump | Cross (×) |
| Interact / Open Doors | Circle (○) |
| Menu / Pause | Options |
| Flashlight Toggle | Triangle (△) |
| Screenshot | Share (hold) |
| Quick Save | L1 + R1 |
| Quick Load | L1 + R2 |

> **Note**: The game uses a custom control scheme. If controls feel wrong, delete `control_scheme.json` from `/data/lsdr/` on PS4 to reset to defaults.

---

## Extracting Game Assets (.pak files)

If you need to extract or repack the `.pak` files (e.g., for modding or custom content):

### Prerequisites
- Python 3.8+
- `lz4` package: `pip install lz4`

### Extract a .pak file
```bash
cd lsd-ps4
python3 tools/extract_pak.py data/lsdr/dreams.pak output_folder/
```

### Repack a folder into .pak
```bash
python3 tools/repack_pak.py output_folder/ data/lsdr/dreams.pak
```

### Batch extract all .pak files
```bash
for f in data/lsdr/*.pak; do
    python3 tools/extract_pak.py "$f" "extracted/$(basename "$f" .pak)/"
done
```

### Asset Structure
```
data/lsdr/
├── dreams.pak      # Main dream textures/models
├── dreams2.pak     # Additional dream content
├── dreams3.pak     # More dream content
├── intro1-4.pak    # Intro videos (converted to .webm)
├── movies1-6.pak   # Full-motion videos
├── music1-5.pak    # Soundtrack (OGG Vorbis)
└── control_scheme.json  # Control mappings (auto-generated)
```

---

## Tutorial: First Steps in LSD: Revamped

1. **Install the game** using the Wizard (see Quick Install above)
2. **Launch the game** — you'll see the LSD Revamped logo, then the intro video
3. **Press any button** to skip the intro and enter the dream world
4. **Explore** — walk around using the left stick, look with the right stick
5. **Interact with objects** — press Circle (○) near doors, items, or NPCs
6. **Use the flashlight** — press Triangle (△) to toggle in dark areas
7. **Link/Travel** — find the special "link" points (glowing or distinct objects) to travel between dreams
8. **Day counter** — each dream increments the day counter (top-left). After certain days, new content unlocks
9. **Save/Load** — the game auto-saves on day change. Use L1+R1 to quick save, L1+R2 to quick load

### Tips for New Players
- **Don't rush** — LSD is about exploration, not objectives
- **Textures may look blurry at first** — they sharpen as you approach (LOD system)
- **Audio is important** — wear headphones for the full experience
- **If stuck** — press Options to pause, check the day counter for progress
- **Custom content** — place custom `.pak` files in `/data/lsdr/` on PS4 to add mods

## Project Structure

```
lsd-ps4/
├── Makefile                 # Build system
├── README.md               # This file
├── sce_sys/
│   ├── param.sfo           # App metadata (title ID, version, etc.)
│   └── icon0.png           # 512x512 app icon
├── src/
│   ├── platform_ps4.c      # PS4 platform layer (GNM, libScePad, libSceAudioOut)
│   ├── orbisGl.c/.h        # OpenGL ES 2 compatibility layer over GNM
│   ├── common.h            # Shared declarations (from Vita port)
│   ├── *.c/*.h             # Game source (ported from Vita)
│   └── lua/                # Lua 5.1 interpreter
├── tools/
│   ├── build_data_ps4.py   # Asset conversion pipeline
│   └── *.py                # Conversion tools (from Vita port)
├── include/
│   ├── GLES2/              # OpenGL ES 2 headers
│   ├── EGL/                # EGL headers
│   └── KHR/                # Khronos platform headers
└── art/src/                # Source art assets
```

## Platform Layer (platform_ps4.c)

The platform layer implements the Vita port's platform API for PS4:

| Vita API | PS4 Implementation |
|----------|-------------------|
| `vitaGL` (OpenGL ES 2) | `orbisGl` (GNM wrapper) |
| `sceCtrl` | `libScePad` |
| `sceAudioOut` | `libSceAudioOut` |
| `sceImeDialog` | `libSceImeDialog` |
| `sceAppUtil` | `libSceAppUtil` |
| `ux0:data/lsdr/` | `/data/lsdr/` |
| Thread affinity (cores 0/1/2) | Thread affinity (cores 0/1/2) |

## Key Differences from Vita Port

1. **Resolution**: 1920x1080 (PS4) vs 960x544 (Vita)
2. **Graphics**: GNM (low-level) via orbisGl vs vitaGL
3. **Audio**: 48kHz default (PS4) vs 44.1kHz (Vita) - code uses 44.1kHz
4. **Storage**: `/data/` (PS4) vs `ux0:data/` (Vita)
5. **FPKG**: Standard PS4 package format vs VPK

## Troubleshooting

### Build Errors
- **OpenOrbis not found**: Set `OPENORBIS_SDK` in Makefile or environment
- **Missing headers**: Ensure `include/` directory has GLES2/EGL/KHR headers
- **Linker errors**: Check that all stub libraries are in OpenOrbis SDK

### Runtime Issues
- **Black screen**: Check orbisGl initialization, ensure video out is configured
- **No audio**: Verify libSceAudioOut is loaded, check port allocation
- **Crash on startup**: Check log at `/data/lsdr/log.txt` on PS4
- **Missing assets**: Ensure `lsdr/` folder is at `/data/lsdr/` on PS4

### Performance
- Use `plat_set_gpu_clock()` equivalent for profiling
- Enable `LOG_ERRORS` build for vitaGL-style diagnostics
- Profile with `prof_add()` markers in code

## Credits

- **Original LSD Revamped**: figglewatts and contributors
- **PS Vita Port**: arielxflores (https://github.com/arielxflores/LSDRevamped-Vita)
- **PS4 Port**: Based on Vita port, adapted for OpenOrbis
- **OpenOrbis SDK**: OpenOrbis team
- **PkgTool.Core**: For FPKG creation

## License

Same as LSD Revamped - see LICENSE file.