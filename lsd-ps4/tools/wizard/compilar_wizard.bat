@echo off
chcp 65001 >nul

set "CSC_PATH=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "OUT_DIR=%USERPROFILE%\Desktop\LSDRevamped_PS4_Wizard"
set "PAYLOAD_DIR=%OUT_DIR%\payload"
set "PAK_SRC=C:\Users\mathe\LSDRevamped\lsd-ps4\ps4_data_to_copy\lsdr"
set "PKG_SRC=C:\Users\mathe\LSDRevamped\lsd-ps4\build_cmake\IV0001-LSDR00001_00-LSDR000010100000.pkg"
set "SPRX_SRC=C:\Users\mathe\Downloads\bibliotecas"
set "WIZARD_CS=%~dp0WizardForm.cs"

echo ==========================================
echo LSD: Revamped PS4 - Wizard Compiler
echo ==========================================
echo.

if not exist "%CSC_PATH%" (
    echo [ERRO] csc.exe nao encontrado em: %CSC_PATH%
    pause
    exit /b 1
)

if not exist "%WIZARD_CS%" (
    echo [ERRO] WizardForm.cs nao encontrado em: %WIZARD_CS%
    pause
    exit /b 1
)

echo [0/4] Criando pasta de saida...
mkdir "%OUT_DIR%" 2>nul

echo [1/4] Compilando WizardForm.cs...
"%CSC_PATH%" /target:winexe /out:"%OUT_DIR%\LSDRevamped_PS4_Wizard.exe" "%WIZARD_CS%" /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Net.Http.dll
if errorlevel 1 (
    echo [ERRO] Falha na compilacao
    pause
    exit /b 1
)
echo [OK] Executavel gerado: %OUT_DIR%\LSDRevamped_PS4_Wizard.exe

echo.
echo [2/4] Criando estrutura de pastas payload...
mkdir "%PAYLOAD_DIR%\pkg" 2>nul
mkdir "%PAYLOAD_DIR%\paks" 2>nul
mkdir "%PAYLOAD_DIR%\sprx" 2>nul

echo.
echo [3/4] Copiando arquivos para payload...

echo Copiando .pkg...
if exist "%PKG_SRC%" (
    copy /Y "%PKG_SRC%" "%PAYLOAD_DIR%\pkg\" >nul
    echo [OK] PKG copiado
) else (
    echo [AVISO] PKG nao encontrado em: %PKG_SRC%
)

echo Copiando .pak...
if exist "%PAK_SRC%\*.pak" (
    copy /Y "%PAK_SRC%\*.pak" "%PAYLOAD_DIR%\paks\" >nul
    echo [OK] %PAK_SRC%\*.pak copiados
) else (
    echo [AVISO] Arquivos .pak nao encontrados em: %PAK_SRC%
)

echo Copiando .sprx...
if exist "%SPRX_SRC%\libScePigletv2VSH.sprx" (
    copy /Y "%SPRX_SRC%\libScePigletv2VSH.sprx" "%PAYLOAD_DIR%\sprx\" >nul
    echo [OK] libScePigletv2VSH.sprx copiado
) else (
    echo [AVISO] libScePigletv2VSH.sprx nao encontrado em: %SPRX_SRC%
)
if exist "%SPRX_SRC%\libSceShaccVSH.sprx" (
    copy /Y "%SPRX_SRC%\libSceShaccVSH.sprx" "%PAYLOAD_DIR%\sprx\" >nul
    echo [OK] libSceShaccVSH.sprx copiado
) else (
    echo [AVISO] libSceShaccVSH.sprx nao encontrado em: %SPRX_SRC%
)

echo.
echo [4/4] Verificando resultado...
echo.
echo Conteudo de %OUT_DIR%:
dir "%OUT_DIR%"
echo.
echo Conteudo de %PAYLOAD_DIR%:
dir "%PAYLOAD_DIR%\pkg"
dir "%PAYLOAD_DIR%\paks"
dir "%PAYLOAD_DIR%\sprx"

echo.
echo ==========================================
echo CONCLUIDO!
echo Pasta pronta em: %OUT_DIR%
echo Execute: %OUT_DIR%\LSDRevamped_PS4_Wizard.exe
echo ==========================================
pause