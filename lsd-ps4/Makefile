# PS4 OpenOrbis build (OpenOrbis-PS4-Toolchain + PkgTool.Core)
# Based on LSDRevamped-Vita port
# Container: openorbisofficial/toolchain:latest (Docker Hub)
# Tools (clang, orbis-fake-sign, orbis-pub-gen) are in PATH via /lib/OpenOrbisSDK/bin/linux
# SDK headers/libs at /lib/OpenOrbisSDK
# PkgTool.Core at /opt/PkgTool.Core/PkgTool.Core.dll

CC          := clang
CXX         := clang++
AR          := llvm-ar
OBJCOPY     := llvm-objcopy

SDK_ROOT    := /lib/OpenOrbisSDK

TITLE       := LSD Revamped
TITLEID     := LSDR00001
VERSION     := 01.00
BUILD       := build/ps4

# Source files (ported from Vita)
SRC := src/main.c src/util.c src/dream.c src/collide.c src/render.c src/text.c src/game.c \
       src/dreamsys.c src/entities.c src/scene.c src/luaapi.c src/greyman.c src/audio.c \
       src/synth.c src/skyfx.c src/video.c src/lz4.c src/ui.c src/title.c src/settings.c \
       src/controls.c src/vorbis.c src/pak.c src/script.c src/shot.c src/platform_ps4.c \
       src/orbisGl.c

LUA_SRC := $(wildcard src/lua/*.c)
OBJ := $(patsubst src/%.c,$(BUILD)/%.o,$(SRC)) $(patsubst src/lua/%.c,$(BUILD)/lua/%.o,$(LUA_SRC))

# PS4 OpenOrbis flags - use Piglet for OpenGL ES 2
CFLAGS := -O2 -g -Wall -Wno-unused-parameter -ffast-math -Isrc \
          -target x86_64-scei-ps4 -fPIC \
          -D__PS4__ -D__ORBIS__ \
          -I$(SDK_ROOT)/include \
          -I$(SDK_ROOT)/usr/include

# Link against Piglet (OpenGL ES 2) + required stubs
LIBS := -lSceLibKernel_stub -lScePigletv2VSH_stub -lSceVideoOut_stub \
        -lSceAudioOut_stub -lScePad_stub -lSceSystemService_stub -lSceKernelDmacMgr_stub \
        -lSceImeDialog_stub -lSceCommonDialog_stub -lSceSysmodule_stub \
        -lSceAppUtil_stub -lScePower_stub -lSceAppMgr_stub \
        -lSceHttp_stub -lSceSsl_stub -lSceNet_stub -lSceNetCtl_stub \
        -lz -lm -lc -lstdc++

LDFLAGS := -target x86_64-scei-ps4 -fPIC \
           -L$(SDK_ROOT)/lib -L$(SDK_ROOT)/usr/lib \
           -Wl,--allow-shlib-undefined

# Synth needs exact float maths
$(BUILD)/synth.o: CFLAGS += -fno-fast-math -ffp-contract=off

$(BUILD)/%.o: src/%.c src/*.h
	@mkdir -p $(BUILD)
	$(CC) $(CFLAGS) -c -o $@ $<

$(BUILD)/lua/%.o: src/lua/%.c src/lua/*.h
	@mkdir -p $(BUILD)/lua
	$(CC) -O2 -target x86_64-scei-ps4 -w -c -o $@ $<

# Link ELF
$(BUILD)/lsdr.elf: $(OBJ)
	$(CC) $(LDFLAGS) -o $@ $^ $(LIBS)

# Create SELF (fake-signed eboot.bin)
$(BUILD)/eboot.bin: $(BUILD)/lsdr.elf
	@mkdir -p $(BUILD)
	orbis-fake-sign $< $@

# Create param.sfo
$(BUILD)/param.sfo:
	@mkdir -p $(BUILD)
	orbis-pub-gen --create-sfo $(BUILD)/param.sfo \
	  --title "$(TITLE)" --title-id $(TITLEID) --version $(VERSION) \
	  --category Game --attr 0x1200

# Create FPKG
FPKG := $(BUILD)/$(TITLEID)_$(VERSION).fpkg
GP4  := $(BUILD)/$(TITLEID).gp4

all: $(FPKG)

# Generate GP4 project for PkgTool.Core
$(GP4): $(BUILD)/eboot.bin $(BUILD)/param.sfo sce_sys/icon0.png
	@mkdir -p $(BUILD)
	@echo '<?xml version="1.0" encoding="utf-8"?>' > $@
	@echo '<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003" ToolsVersion="4.0">' >> $@
	@echo '  <PropertyGroup>' >> $@
	@echo '    <TitleId>$(TITLEID)</TitleId>' >> $@
	@echo '    <Title>$(TITLE)</Title>' >> $@
	@echo '    <Version>$(VERSION)</Version>' >> $@
	@echo '    <ContentId>UP0001-$(TITLEID)_00-0000000000000000</ContentId>' >> $@
	@echo '    <Passcode></Passcode>' >> $@
	@echo '    <Region>int</Region>' >> $@
	@echo '  </PropertyGroup>' >> $@
	@echo '  <ItemGroup>' >> $@
	@echo '    <Files Include="$(BUILD)/eboot.bin" TargetPath="eboot.bin" />' >> $@
	@echo '    <Files Include="$(BUILD)/param.sfo" TargetPath="sce_sys/param.sfo" />' >> $@
	@echo '    <Files Include="sce_sys/icon0.png" TargetPath="sce_sys/icon0.png" />' >> $@
	@echo '  </ItemGroup>' >> $@
	@echo '</Project>' >> $@

$(FPKG): $(GP4)
	cd $(BUILD) && dotnet /opt/PkgTool.Core/PkgTool.Core.dll build "$(TITLEID).gp4" --output "$(TITLEID)_$(VERSION).fpkg"

# Copy Vita data conversion tools
tools:
	cp -r LSDRevamped-Vita/tools/* tools/
	cp LSDRevamped-Vita/tools/build_data.py tools/

clean:
	rm -rf $(BUILD)

.PHONY: all clean tools