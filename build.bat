@echo off
echo Building AutoAlphaChannel (Python)...
if not exist .venv\Scripts\pyinstaller.exe (
    echo PyInstaller not found. Installing...
    python -m pip install pyinstaller
)

.venv\Scripts\pyinstaller --noconfirm --onefile --console --name "AutoAlphaChannel" --add-data "gui;gui" --add-data "core;core" main.py

echo.
echo Build Complete!
echo Output: dist\AutoAlphaChannel.exe
pause
