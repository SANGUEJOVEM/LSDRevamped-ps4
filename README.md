# LSD: Revamped — PlayStation 4 Port

An unofficial native PlayStation 4 homebrew port of **LSD: Revamped** (the fan remake of the cult-classic PS1 game *LSD: Dream Emulator*), written in C and rendered with OpenGL ES 2.0 (Piglet) and SDL2 via the **PacBrew / OpenOrbis** toolchain.

> **Disclaimer:** This repository contains **only open-source code**. No copyrighted game assets (`.pak` files) or proprietary Sony system libraries (`.sprx`) are included or distributed here. You must provide your own game data from the official free release of *LSD: Revamped* and extract the required Piglet/Shacc modules from your own PS4 environment.

---

## Features

- **Native PS4 Execution (`1920x1080 @ 60 FPS`)** built with OpenOrbis / PacBrew & SDL2.
- **Dual Visual Modes:** Toggle between classic PS1-style low-resolution dithered rendering and clean widescreen rendering on the fly.
- **Full DualShock 4 Support:** Dual analog sticks, D-Pad, Options (graphics toggle), Touchpad (Pause), Cross (Run/Interact).
- **Audio & Save Support:** Full PCM audio playback and dream journal saving on `/data/lsdr/`.
- **Windows Setup Wizard:** Includes a dark-themed Windows Forms installer (`tools/wizard/`) supporting both USB preparation and direct FTP transfer to the PS4.

---

## Installation (Jailbroken PS4 with GoldHEN)

### Method 1: Using the Windows Setup Wizard (Recommended)
1. Build the wizard using `tools/wizard/compilar_wizard.bat` (or run `LSDRevamped_PS4_Wizard.exe` if you have a pre-built release).
2. Select your source files (`.pkg`, `.pak` archives, and `.sprx` libraries) if not bundled in `payload/`.
3. Choose **Option A** to prepare an organized folder for USB transfer, or **Option B** to upload all data directly to your PS4 via GoldHEN FTP (**port `2121`**).
4. Install `IV0001-LSDR00001_00-LSDR000010100000.pkg` on your PS4 via **GoldHEN -> Package Installer**.

### Method 2: Manual Installation via FTP

#### 1. Install the `.pkg`
1. Build the package using the instructions below to generate `IV0001-LSDR00001_00-LSDR000010100000.pkg`.
2. Copy it to the root of a USB drive (exFAT/FAT32) and install it via **GoldHEN -> Package Installer** (or send via Remote Package Installer).

#### 2. Copy Game Data (`.pak` files)
1. Download the free PC version of **LSD: Revamped** (by Figglewatts) or obtain the `.pak` archives from the PS Vita port (`LSDRevamped-Vita` by arielxflores).
2. Connect to your PS4 via **FTP** (e.g., FileZilla in **Binary** transfer mode) and create `/data/lsdr/` with the following structure:
   ```text
   /data/lsdr/
   ├── dreams.pak           # Main dream textures/models
   ├── dreams2.pak          # Additional dream content
   ├── dreams3.pak          # More dream content
   ├── intro1-4.pak         # Intro videos (converted to .webm)
   ├── movies1-6.pak        # Full-motion videos
   ├── music1-5.pak         # Soundtrack (OGG Vorbis)
   └── control_scheme.json  # Control mappings (auto-generated on first boot)
   ```

#### 3. Add Piglet & Shader Compiler Modules (Required for OpenGL ES 2.0)
Because retail PS4 firmware does not expose `libSceShaccVSH.sprx` inside application sandboxes, place your extracted Piglet/Shacc modules into:
```text
/data/self/system/common/lib/libScePigletv2VSH.sprx
/data/self/system/common/lib/libSceShaccVSH.sprx
```
*(Make sure to transfer `.sprx` files using **Binary mode** in your FTP client).*

---

## Controls (DualShock 4)

| Button / Stick | Action |
| :--- | :--- |
| **Left Analog / D-Pad** | Move / Walk |
| **Right Analog** | Look / Camera |
| **Cross (`X`)** | Confirm / Interact / **Run** |
| **Circle (`O`)** | Cancel / Back |
| **Square (`[]`) / Triangle (`/_\`)** | Action / UI Functions |
| **L1 / R1** | Switch Tabs / Look |
| **L2 / R2** | (Unused) |
| **Options** | Toggle Classic / Revamped Graphics |
| **Touchpad Click** | Pause Menu |

---

## Building from Source

### Prerequisites
- Linux or **WSL2 (Ubuntu 24.04)**
- [PacBrew PS4 Toolchain](https://github.com/PacBrew/pacbrew-packages) with `ps4-openorbis` and `ps4-openorbis-sdl2` installed in `/opt/pacbrew/ps4/openorbis`
- `cmake` and `make`

### Build the PS4 `.pkg`
```bash
source /opt/pacbrew/ps4/openorbis/ps4vars.sh
mkdir -p build_cmake && cd build_cmake
openorbis-cmake ..
make -j$(nproc)
```
The compiled package will be generated at `build_cmake/IV0001-LSDR00001_00-LSDR000010100000.pkg`.

### Build the Windows Setup Wizard
Run `tools\wizard\compilar_wizard.bat` on Windows (uses the built-in .NET Framework `csc.exe` compiler).

---

## Credits & Acknowledgments

- **Figglewatts** — Creator of [LSD: Revamped](https://github.com/Figglewatts/LSDRevamped).
- **arielxflores** — Author of [LSDRevamped-Vita](https://github.com/arielxflores/LSDRevamped-Vita), whose C / OpenGL ES 2.0 port served as the foundation for this PS4 adaptation.
- **OpenOrbis & PacBrew Teams** — For the open-source PS4 toolchain and SDL2 port.
- **Asmik Ace Entertainment / Osamu Sato** — Creators of the original 1998 PlayStation classic *LSD: Dream Emulator*.