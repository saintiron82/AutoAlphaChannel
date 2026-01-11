import sys
import ctypes
from PyQt6.QtWidgets import QApplication
from gui.main_window import MainWindow
from core.batch_processor import BatchProcessor

def hide_console():
    """GUI 모드 실행 시 콘솔 창 숨기기"""
    kernel32 = ctypes.WinDLL('kernel32')
    user32 = ctypes.WinDLL('user32')
    hWnd = kernel32.GetConsoleWindow()
    if hWnd:
        user32.ShowWindow(hWnd, 0)

if __name__ == "__main__":
    # 인자가 있으면 CLI 모드
    if len(sys.argv) > 1:
        BatchProcessor.run()
    else:
        # GUI 모드 - 콘솔 숨기기
        hide_console()
        app = QApplication(sys.argv)
        window = MainWindow()
        window.show()
        sys.exit(app.exec())
