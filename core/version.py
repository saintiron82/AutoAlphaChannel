import os
import sys

def get_version() -> str:
    """VERSION 파일에서 버전 정보를 읽어 반환"""
    # PyInstaller 번들링된 경우
    if getattr(sys, 'frozen', False):
        base_path = sys._MEIPASS
    else:
        base_path = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    
    version_file = os.path.join(base_path, 'VERSION')
    
    try:
        with open(version_file, 'r', encoding='utf-8') as f:
            return f.read().strip()
    except:
        return "1.0.0"

__version__ = get_version()
