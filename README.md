# LSD: Revamped — PS4 Homebrew Port

A native PlayStation 4 homebrew port of **LSD: Revamped** (Figglewatts' remake of *LSD: Dream Emulator* for PS1), built with OpenOrbis, SDL2, and Piglet (OpenGL ES 2.0).

* **Repository:** `https://github.com`
* **Note:** No copyrighted game assets are included in this repository or its releases. You must generate the `.pak` data files on your PC using the Data Builder tool provided on the Releases page.

## Requirements

* A jailbroken PlayStation 4 running **GoldHEN**.
* A Windows PC (to run the Data Builder and Setup Wizard), or Linux/WSL to build the data from source.
* An FTP client (such as FileZilla set to **Binary** transfer mode) or a USB drive + **PS4-Xplorer**.

## What's Included in the Release

* `LSDRevamped_PS4_Wizard.exe` — Automated setup tool that organizes the `.pkg`, `.pak` game files, and Piglet shader libraries (`libScePigletv2VSH.sprx` and `libSceShaccVSH.sprx`) into a ready-to-transfer folder structure, or sends them directly to your PS4 via FTP.
* `LSDRevamped-PS4-DataBuilder-win64.zip` — Standalone Windows tool (adapted from `arielxflores/LSDRevamped-Vita`) that downloads and converts the required `.pak` files from the upstream *LSD: Revamped* repository.

## Installation Guide

### Step 1: Generate the `.pak` Game Data

* Download and extract `LSDRevamped-PS4-DataBuilder-win64.zip` from the **Releases** page to a short path (for example, `C:\LSDR`).
* Double-click `Build LSD data.bat` and wait for the process to finish (it downloads about 450 MB and takes 10 to 30 minutes).
* Once finished, it creates an `lsdr` folder containing all required `.pak` files (`dreams.pak`, `dreams2.pak`, `dreams3.pak`, `intro1-4.pak`, `movies1-6.pak`, and `music1-5.pak`).

### Step 2: Prepare the Files with the Setup Wizard

* Download and extract the main release archive on your PC, then run `LSDRevamped_PS4_Wizard.exe`.
* Select the `lsdr` folder generated in **Step 1** as your `.pak` source folder.
* Select your desired **output directory** (or connect directly to your PS4 IP via GoldHEN FTP).
* The Wizard generates a folder named `LSDRevamped_PS4` containing a pre-configured `data` folder with all files in their exact PS4 paths:
  * `LSDRevamped_PS4/data/pkg/IV0001-LSDR00001_00-LSDR000010100000.pkg`
  * `LSDRevamped_PS4/data/lsdr/*.pak`
  * `LSDRevamped_PS4/data/self/system/common/lib/libScePigletv2VSH.sprx`
  * `LSDRevamped_PS4/data/self/system/common/lib/libSceShaccVSH.sprx`

### Step 3: Transfer and Install on Your PS4

* Open `LSDRevamped_PS4` and copy the `data` folder directly to the **root (`/`)** of your PS4 internal storage via FTP (**Binary** mode) or USB + PS4-Xplorer so it merges with your console's `/data` directory.
* On your PS4, open **GoldHEN -> Package Installer** (which reads `/data/pkg` by default) and install `IV0001-LSDR00001_00-LSDR000010100000.pkg`.
* Launch **LSD: Revamped** from the PS4 home screen.

## Controls

* **Left Stick / D-Pad:** Move
* **Right Stick:** Look around (Revamped controls)
* **Cross (`X`):** Run
* **Circle (`O`):** Interact
* **Triangle / Square:** Look up / down
* **L1 / R1:** Strafe
* **Touchpad / Select:** Switch graphics profile
* **Options / Start:** Pause menu

## Credits and Acknowledgments

* **Figglewatts (Sam Gibson):** Creator of *LSD: Revamped*, `libLSD`, and `EZSynth`.
* **arielxflores:** C/OpenGL port architecture and Data Builder tools from `LSDRevamped-Vita`.
* **Osamu Sato / OutSide Directors Company / Asmik Ace:** Creators of the original *LSD: Dream Emulator* (1998).
* **OpenOrbis Team:** PS4 open-source toolchain and SDK.
