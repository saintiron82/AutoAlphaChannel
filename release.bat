@echo off
setlocal enabledelayedexpansion
chcp 65001 > nul

:: ============================================
:: AutoAlphaChannel Release Build Script
:: 사용법: release.bat [--bump major|minor|patch]
:: // turbo-all
:: ============================================

set "VERSION_FILE=VERSION"
set "RELEASE_DIR=release"

:: 버전 파일 읽기
if not exist %VERSION_FILE% (
    echo 1.0.0 > %VERSION_FILE%
)
set /p VERSION=<%VERSION_FILE%

:: 버전 파싱
for /f "tokens=1,2,3 delims=." %%a in ("%VERSION%") do (
    set MAJOR=%%a
    set MINOR=%%b
    set PATCH=%%c
)

:: 버전 증가 처리
if "%1"=="--bump" (
    if "%2"=="major" (
        set /a MAJOR+=1
        set MINOR=0
        set PATCH=0
    ) else if "%2"=="minor" (
        set /a MINOR+=1
        set PATCH=0
    ) else if "%2"=="patch" (
        set /a PATCH+=1
    ) else (
        echo [ERROR] Invalid bump type. Use: major, minor, or patch
        exit /b 1
    )
    set VERSION=!MAJOR!.!MINOR!.!PATCH!
    echo !VERSION! > %VERSION_FILE%
    echo [VERSION] Bumped to !VERSION!
)

echo.
echo ============================================
echo   AutoAlphaChannel Release Build v%VERSION%
echo ============================================
echo.

:: 릴리즈 폴더 초기화
if exist %RELEASE_DIR% rmdir /s /q %RELEASE_DIR%
mkdir %RELEASE_DIR%

:: ============================================
:: C# 빌드 (Framework-Dependent Folder Publish)
:: ============================================
echo [1/2] Building C# version (Folder Publish)...
dotnet publish -c Release -r win-x64 --self-contained false -p:Version=%VERSION% -o %RELEASE_DIR%\AutoAlphaChannel -v q

if errorlevel 1 (
    echo [ERROR] C# build failed!
    exit /b 1
)
echo [OK] C# build complete

:: ============================================
:: README 복사
:: ============================================
copy "README.md" "%RELEASE_DIR%\AutoAlphaChannel\" > nul
echo [OK] README.md copied

:: ============================================
:: C# 설치 파일 생성 (MSI - WiX)
:: ============================================
echo [1.5/2] Creating MSI Installer...
wix build Package.wxs -o %RELEASE_DIR%\AutoAlphaChannel_v%VERSION%.msi -ext WixToolset.UI.wixext

if not errorlevel 1 (
    echo [OK] MSI Installer created
) else (
    echo [WARNING] MSI creation failed. (WiX Error)
)

:: ============================================
:: Python 빌드 (최적화)
:: ============================================
echo [2/2] Building Python version (optimized)...
.venv\Scripts\pyinstaller --noconfirm --onefile --windowed --name "AutoAlphaChannel_Py" --exclude-module PyQt6.QtWebEngineWidgets --exclude-module PyQt6.QtWebEngineCore --exclude-module PyQt6.QtMultimedia --exclude-module PyQt6.QtMultimediaWidgets --exclude-module PyQt6.QtNetwork --exclude-module PyQt6.Qt3DCore --exclude-module PyQt6.Qt3DRender --exclude-module PyQt6.QtBluetooth --exclude-module PyQt6.QtDBus --exclude-module PyQt6.QtPositioning --exclude-module PyQt6.QtSensors --add-data "gui;gui" --add-data "core;core" --add-data "VERSION;." --distpath %RELEASE_DIR% main.py

if errorlevel 1 (
    echo [ERROR] Python build failed!
    exit /b 1
)
echo [OK] Python build complete

:: ============================================
:: 정리
:: ============================================
echo.
echo [CLEANUP] Removing unnecessary files...
del /q %RELEASE_DIR%\*.pdb 2>nul
del /q %RELEASE_DIR%\*.config 2>nul

:: 빌드 아티팩트 정리
rmdir /s /q build 2>nul
rmdir /s /q dist 2>nul
del /q *.spec 2>nul

:: ============================================
:: 완료
:: ============================================
echo.
echo ============================================
echo   Build Complete!
echo ============================================
echo.
echo   Version: %VERSION%
echo   Output:  %RELEASE_DIR%\
if exist %RELEASE_DIR%\*_Setup_*.exe echo   Installer: Included
echo.
dir /b %RELEASE_DIR%
echo.
