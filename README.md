# LSD: Revamped — PS4 Homebrew Port

A native PlayStation 4 homebrew port of **LSD: Revamped** (Figglewatts' remake of *LSD: Dream Emulator* for PS1), built with OpenOrbis, SDL2, and Piglet (OpenGL ES 2.0).

* **Repository:** `https://github.com`
* **Note:** No copyrighted game assets are included in this repository or its releases. You must generate the `.pak` data files on your PC using the Data Builder tool provided on the Releases page.

## Requirements

* A jailbroken PlayStation 4 running **GoldHEN**.
* A Windows PC (to run the Data Builder and Setup Wizard), or Linux/WSL to build the data from source.
* Both your PC and PS4 connected to the same local network (for FTP transfer) or a USB drive + **PS4-Xplorer**.

## What's Included in the Release

* `LSDRevamped_PS4_Wizard.exe` — Automated setup tool that prepares the `.pkg`, `.pak` game files, and Piglet shader libraries (`libScePigletv2VSH.sprx` and `libSceShaccVSH.sprx`) either by generating a local folder for manual transfer (**Option A**) or sending everything directly to your PS4 via GoldHEN FTP (**Option B**).
* `LSDRevamped-PS4-DataBuilder-win64.zip` — Standalone Windows tool (adapted from `arielxflores/LSDRevamped-Vita`) that downloads and converts the required `.pak` files from the upstream *LSD: Revamped* repository.

## Installation Guide

### Step 1: Generate the `.pak` Game Data

* Download and extract `LSDRevamped-PS4-DataBuilder-win64.zip` from the **Releases** page to a short path (for example, `C:\LSDR`).
* Double-click `Build LSD data.bat` and wait for the process to finish (it downloads about 450 MB and takes 10 to 30 minutes).
* Once finished, it creates an `lsdr` folder containing all required `.pak` files (`dreams.pak`, `dreams2.pak`, `dreams3.pak`, `intro1-4.pak`, `movies1-6.pak`, and `music1-5.pak`).

### Step 2: Prepare or Transfer the Files with the Setup Wizard

* Extract the main release archive on your PC, run `LSDRevamped_PS4_Wizard.exe`, and select the `lsdr` folder generated in **Step 1**.
* Choose one of the two installation modes in the Wizard:
  * **Option A — Generate Files Locally (Manual Transfer):** The Wizard builds an `LSDRevamped_PS4` output folder containing a pre-structured `data` directory (`pkg`, `lsdr`, and `self/system/common/lib`). Copy that `data` folder manually to the **root (`/`)** of your PS4 via an FTP client (in **Binary** transfer mode) or USB + **PS4-Xplorer**.
  * **Option B — Direct GoldHEN FTP Transfer (Automatic):** On your PS4, open **GoldHEN -> Server Settings** and enable **Enable FTP Server**. Enter your PS4's **IP address and FTP Port** (usually `2121`) into the Wizard so it automatically uploads the `.pkg`, `.pak` data, and `.sprx` libraries straight to your console.

### Step 3: Install and Play

* On your PS4, open **GoldHEN -> Package Installer** and install `IV0001-LSDR00001_00-LSDR000010100000.pkg`.
* Launch **LSD: Revamped** from your PS4 home screen.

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
