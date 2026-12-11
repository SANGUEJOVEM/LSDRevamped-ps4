# LSD: Revamped — PlayStation 4 Port

An unofficial native PlayStation 4 homebrew port of LSD: Revamped (the fan remake of the cult-classic PS1 game LSD: Dream Emulator), written in C and rendered with OpenGL ES 2.0 (Piglet) and SDL2 via the PacBrew / OpenOrbis toolchain.

**Disclaimer:** This repository contains only open-source code. No copyrighted game assets (.pak files) or proprietary Sony system libraries (.sprx) are hosted in the git tree.

---

## Features

• **Native PS4 Execution (1920x1080 @ 60 FPS)** built with OpenOrbis / PacBrew & SDL2.
• **Dual Visual Modes:** Toggle on the fly between classic PS1-style low-resolution dithered rendering and clean widescreen rendering.
• **Full DualShock 4 Support:** Dual analog sticks, D-Pad, Options (graphics toggle), Touchpad (Pause), and Cross (Run/Interact).
• **Audio & Save Support:** Full PCM audio playback and dream journal saving on /data/lsdr/.
• **All-in-One Windows Setup Wizard:** Ready-to-use installer available in Releases (includes the .pkg and required .sprx modules).

---

## Installation (Jailbroken PS4 with GoldHEN)

### Method 1: Using the Windows Setup Wizard (Recommended)

1. Download `LSDRevamped_PS4_Wizard.zip` from the Releases page and extract it.
2. Run `LSDRevamped_PS4_Wizard.exe` (the .pkg and required .sprx modules are already included — just point it to your .pak files from LSD: Revamped if not bundled).
3. Choose **Option A** to prepare an organized folder for USB transfer, or **Option B** to upload everything directly to your PS4 via GoldHEN FTP (port 2121).
4. Install `IV0001-LSDR00001_00-LSDR000010100000.pkg` on your PS4 via **GoldHEN -> Package Installer**.

### Method 2: Manual Installation via FTP

1. **Install the .pkg:** Install `IV0001-LSDR00001_00-LSDR000010100000.pkg` on your PS4 via GoldHEN -> Package Installer.
2. **Copy Game Data (.pak files):** Download the free PC version of LSD: Revamped (by Figglewatts) or use the .pak files from LSDRevamped-Vita (by arielxflores), and transfer them via FTP (Binary mode) to `/data/lsdr/`:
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
3. **Copy OpenGL Modules (.sprx):** Place `libScePigletv2VSH.sprx` and `libSceShaccVSH.sprx` into `/data/self/system/common/lib/` via FTP (Binary mode).

   ---
   
### How to Obtain / Generate the `.pak` Files

You can get the required `.pak` archives in two free ways:

#### Option 1: Extract from the Official PS Vita Release (Fastest)
1. Download the latest `LSDRevamped.vpk` from [arielxflores/LSDRevamped-Vita Releases](https://github.com).
2. Rename `LSDRevamped.vpk` to `LSDRevamped.zip` and extract it.
3. Copy all `.pak` files from the extracted `data/lsdr/` folder (`dreams.pak`–`dreams3.pak`, `intro1.pak`–`intro4.pak`, `movies1.pak`–`movies6.pak`, `music1.pak`–`music5.pak`).

#### Option 2: Pack from the PC Version of LSD: Revamped
1. Download the free PC release of **LSD: Revamped** by Figglewatts.
2. Clone or download [arielxflores/LSDRevamped-Vita](https://github.com) and run its included Python asset packer script pointing to your PC game folder to generate all `.pak` files automatically.

---

## Controls (DualShock 4)

| Button / Stick | Action |
| :--- | :--- |
| **Left Analog / D-Pad** | Move / Walk |
| **Right Analog** | Look / Camera |
| **Cross (X)** | Confirm / Interact / Run |
| **Circle (O)** | Cancel / Back |
| **Square ([]) / Triangle (/\\)** | Action / UI Functions |
| **L1 / R1** | Switch Tabs / Look |
| **L2 / R2** | (Unused) |
| **Options** | Toggle Classic / Revamped Graphics |
| **Touchpad Click** | Pause Menu |

---

## Building from Source

### Prerequisites

• Linux or WSL2 (Ubuntu 24.04) with PacBrew PS4 Toolchain (`ps4-openorbis` and `ps4-openorbis-sdl2`) installed in `/opt/pacbrew/ps4/openorbis`
• `cmake` and `make`

### Build the PS4 .pkg

```bash
source /opt/pacbrew/ps4/openorbis/ps4vars.sh
mkdir -p build_cmake && cd build_cmake
openorbis-cmake ..
make -j$(nproc)
```
The compiled package will be generated at `build_cmake/IV0001-LSDR00001_00-LSDR000010100000.pkg`.

---

## Credits & Acknowledgments

• **Figglewatts** — Creator of [LSD: Revamped](https://github.com/Figglewatts/LSDRevamped).
• **arielxflores** — Author of [LSDRevamped-Vita](https://github.com/arielxflores/LSDRevamped-Vita), whose C / OpenGL ES 2.0 port served as the foundation for this PS4 adaptation.
• **OpenOrbis & PacBrew Teams** — For the open-source PS4 toolchain and SDL2 port.
• **Asmik Ace Entertainment / Osamu Sato** — Creators of the original 1998 PlayStation classic *LSD: Dream Emulator*.
