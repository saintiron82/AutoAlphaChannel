import os
import sys
from PyQt6.QtWidgets import (QMainWindow, QWidget, QVBoxLayout, QHBoxLayout, 
                             QPushButton, QLabel, QListWidget, QGroupBox, 
                             QComboBox, QSlider, QCheckBox, QFileDialog, QMessageBox, 
                             QColorDialog, QAbstractItemView, QMenu)
from PyQt6.QtCore import Qt, QThread, pyqtSignal, QFileSystemWatcher
from PyQt6.QtGui import QPixmap, QImage, QAction, QFont, QIcon, QColor, QDragEnterEvent, QDropEvent, QMouseEvent, QCursor
from PIL import Image
from PIL.ImageQt import ImageQt

from core.config import AppConfig
from core.processor import ImageProcessor, ColorMode
from core.version import __version__

class ClickableLabel(QLabel):
    clicked = pyqtSignal(QMouseEvent)
    
    def mousePressEvent(self, event):
        self.clicked.emit(event)
        super().mousePressEvent(event)

class Worker(QThread):
    progress = pyqtSignal(int)
    finished = pyqtSignal(int, int) # success, fail

    def __init__(self, files, config: AppConfig):
        super().__init__()
        self.files = files
        self.config = config

    def run(self):
        success = 0
        fail = 0
        total = len(self.files)
        
        for i, file_path in enumerate(self.files):
            try:
                # 처리
                img = ImageProcessor.process_image(
                    file_path, 
                    self.config.color_mode, 
                    self.config.selected_color, 
                    self.config.tolerance, 
                    self.config.edge_erosion
                )
                
                if img:
                    # 저장 경로 결정
                    output_path = self.get_output_path(file_path)
                    
                    # 덮어쓰기 로직
                    if os.path.normpath(file_path).lower() == os.path.normpath(output_path).lower():
                        temp = output_path + ".tmp"
                        img.save(temp, "PNG")
                        os.replace(temp, output_path)
                    else:
                        img.save(output_path, "PNG")
                        
                    success += 1
                else:
                    fail += 1
            except Exception as e:
                print(f"Failed {file_path}: {e}")
                fail += 1
            
            self.progress.emit(i + 1)
            
        self.finished.emit(success, fail)

    def get_output_path(self, input_path):
        if self.config.overwrite:
            base, _ = os.path.splitext(input_path)
            return base + ".png"
        
        dir_name = os.path.dirname(input_path) if self.config.same_folder else os.path.dirname(input_path)
        base = os.path.basename(input_path)
        name, _ = os.path.splitext(base)
        return os.path.join(dir_name, f"{name}A.png")

class MainWindow(QMainWindow):
    def __init__(self):
        super().__init__()
        self.setWindowTitle(f"AutoAlphaChannel (Python v{__version__})")
        self.resize(1200, 750)
        self.setMinimumSize(1100, 650)
        self.setAcceptDrops(True) # 윈도우 전체 드래그 허용
        
        self.config = AppConfig.load()
        self.selected_files = []
        self.current_preview_original = None
        
        self.setup_watcher()
        self.init_ui()
        self.setup_menu()
        self.apply_config()
        self.setup_connections()

    def setup_watcher(self):
        self.watcher = QFileSystemWatcher()
        self.watcher.directoryChanged.connect(self.on_directory_changed)
        self.current_folder = None

    def init_ui(self):
        central_widget = QWidget()
        self.setCentralWidget(central_widget)
        main_layout = QHBoxLayout(central_widget)
        main_layout.setContentsMargins(10, 10, 10, 10)
        main_layout.setSpacing(10)
        
        # 패널 생성
        self.setup_left_panel()
        self.setup_center_panel()
        self.setup_right_panel()
        
        main_layout.addWidget(self.panel_left, 1)
        main_layout.addWidget(self.panel_center, 0)
        main_layout.addWidget(self.panel_right, 2)

    def setup_menu(self):
        menubar = self.menuBar()
        
        # 파일 메뉴
        file_menu = menubar.addMenu("파일(&F)")
        
        open_action = QAction("폴더 열기(&O)...", self)
        open_action.triggered.connect(self.select_folder)
        file_menu.addAction(open_action)
        
        exit_action = QAction("종료(&X)", self)
        exit_action.triggered.connect(self.close)
        file_menu.addAction(exit_action)
        
        # 도움말 메뉴
        help_menu = menubar.addMenu("도움말(&H)")
        
        usage_action = QAction("사용 방법(&U)...", self)
        usage_action.triggered.connect(self.show_usage)
        help_menu.addAction(usage_action)
        
        about_action = QAction("정보(&A)...", self)
        about_action.triggered.connect(self.show_about)
        help_menu.addAction(about_action)

    def setup_left_panel(self):
        self.panel_left = QWidget()
        layout = QVBoxLayout(self.panel_left)
        layout.setContentsMargins(0, 0, 0, 0)
        
        lbl_files = QLabel("파일 목록")
        lbl_files.setFont(QFont("Malgun Gothic", 9, QFont.Weight.Bold))
        layout.addWidget(lbl_files)
        
        self.list_files = QListWidget()
        self.list_files.setSelectionMode(QAbstractItemView.SelectionMode.ExtendedSelection)
        layout.addWidget(self.list_files)
        
        lbl_hint = QLabel("파일 또는 폴더를 드래그하세요")
        lbl_hint.setAlignment(Qt.AlignmentFlag.AlignCenter)
        lbl_hint.setStyleSheet("color: gray;")
        layout.addWidget(lbl_hint)
        
        self.btn_select_files = QPushButton("📄 파일 선택...")
        self.btn_select_files.setMinimumHeight(35)
        layout.addWidget(self.btn_select_files)
        
        self.btn_select_folder = QPushButton("📁 폴더 선택...")
        self.btn_select_folder.setMinimumHeight(35)
        layout.addWidget(self.btn_select_folder)

    def setup_center_panel(self):
        self.panel_center = QWidget()
        self.panel_center.setFixedWidth(400)
        layout = QVBoxLayout(self.panel_center)
        layout.setContentsMargins(10, 0, 10, 0)
        
        group_box = QGroupBox("설정")
        group_box.setFont(QFont("Malgun Gothic", 9))
        group_layout = QVBoxLayout(group_box)
        group_layout.setSpacing(15)
        
        # Color Mode
        group_layout.addWidget(QLabel("색상 모드:"))
        self.combo_mode = QComboBox()
        self.combo_mode.addItems(["Auto (자동)", "Single (지정)", "Tolerance (유사)"])
        group_layout.addWidget(self.combo_mode)
        
        # Bg Color
        h_layout = QHBoxLayout()
        h_layout.addWidget(QLabel("배경 색상:"))
        self.btn_pick_color = QPushButton("선택")
        self.preview_color = QLabel()
        self.preview_color.setFixedSize(30, 25)
        self.preview_color.setStyleSheet("background-color: white; border: 1px solid gray;")
        h_layout.addWidget(self.btn_pick_color)
        h_layout.addWidget(self.preview_color)
        h_layout.addStretch()
        group_layout.addLayout(h_layout)
        
        # Tolerance
        group_layout.addWidget(QLabel("색상 허용치:"))
        h_layout = QHBoxLayout()
        self.slider_tolerance = QSlider(Qt.Orientation.Horizontal)
        self.slider_tolerance.setRange(0, 100)
        self.lbl_tolerance_val = QLabel("30")
        self.lbl_tolerance_val.setStyleSheet("color: blue; font-weight: bold;")
        h_layout.addWidget(self.slider_tolerance)
        h_layout.addWidget(self.lbl_tolerance_val)
        group_layout.addLayout(h_layout)
        
        # Erosion
        group_layout.addWidget(QLabel("가장자리:"))
        h_layout = QHBoxLayout()
        self.slider_erosion = QSlider(Qt.Orientation.Horizontal)
        self.slider_erosion.setRange(0, 10)
        self.lbl_erosion_val = QLabel("1px")
        self.lbl_erosion_val.setStyleSheet("color: blue; font-weight: bold;")
        h_layout.addWidget(self.slider_erosion)
        h_layout.addWidget(self.lbl_erosion_val)
        group_layout.addLayout(h_layout)
        
        # Checkboxes
        self.chk_same_folder = QCheckBox("원본 폴더에 저장")
        group_layout.addWidget(self.chk_same_folder)
        
        self.chk_overwrite = QCheckBox("원본 덮어쓰기 (주의!)")
        self.chk_overwrite.setStyleSheet("color: red; font-weight: bold;")
        group_layout.addWidget(self.chk_overwrite)
        
        layout.addWidget(group_box)
        layout.addStretch()
        
        self.btn_preview = QPushButton("미리보기")
        self.btn_preview.setMinimumHeight(40)
        layout.addWidget(self.btn_preview)
        
        self.btn_process = QPushButton("처리 시작")
        self.btn_process.setMinimumHeight(50)
        self.btn_process.setStyleSheet("font-size: 14px; font-weight: bold; background-color: #0078D7; color: white;")
        layout.addWidget(self.btn_process)

    def setup_right_panel(self):
        self.panel_right = QWidget()
        layout = QVBoxLayout(self.panel_right)
        layout.setContentsMargins(0, 0, 0, 0)
        
        self.lbl_before_title = QLabel("Before (원본)")
        layout.addWidget(self.lbl_before_title)
        
        self.frame_before = ClickableLabel()
        self.frame_before.setAlignment(Qt.AlignmentFlag.AlignCenter)
        self.frame_before.setStyleSheet("background-color: #E0E0E0; border: 1px solid #C0C0C0;")
        self.frame_before.setMouseTracking(True)
        layout.addWidget(self.frame_before, 1)
        
        self.lbl_after_title = QLabel("After (결과)")
        layout.addWidget(self.lbl_after_title)
        
        self.frame_after = QLabel()
        self.frame_after.setAlignment(Qt.AlignmentFlag.AlignCenter)
        self.frame_after.setStyleSheet("background-color: #F0F0F0; border: 1px solid #C0C0C0;")
        # 체크무늬 패턴 대신 간단하게 회색 배경 (추후 개선 가능)
        layout.addWidget(self.frame_after, 1)

    def setup_connections(self):
        self.btn_select_files.clicked.connect(self.select_files)
        self.btn_select_folder.clicked.connect(self.select_folder)
        self.list_files.currentRowChanged.connect(self.on_file_selected)
        
        self.combo_mode.currentIndexChanged.connect(self.on_option_changed)
        self.btn_pick_color.clicked.connect(self.pick_color)
        self.slider_tolerance.valueChanged.connect(self.on_tolerance_changed)
        self.slider_erosion.valueChanged.connect(self.on_erosion_changed)
        self.chk_same_folder.stateChanged.connect(self.save_config)
        self.chk_overwrite.stateChanged.connect(self.save_config)
        
        self.btn_preview.clicked.connect(self.process_preview)
        self.btn_process.clicked.connect(self.process_all)
        self.frame_before.clicked.connect(self.pick_color_from_image) # 스포이드 연결

    def pick_color_from_image(self, event):
        if not self.current_preview_original:
            return
            
        # 좌표 변환 로직
        label_size = self.frame_before.size()
        pix_size = self.current_preview_original.size()
        
        if pix_size.width() == 0 or pix_size.height() == 0:
            return
            
        # 스케일링 비율 계산 (KeepAspectRatio)
        ratio_w = label_size.width() / pix_size.width()
        ratio_h = label_size.height() / pix_size.height()
        ratio = min(ratio_w, ratio_h)
        
        drawn_w = pix_size.width() * ratio
        drawn_h = pix_size.height() * ratio
        
        # 오프셋 (중앙 정렬)
        offset_x = (label_size.width() - drawn_w) / 2
        offset_y = (label_size.height() - drawn_h) / 2
        
        # 클릭 좌표 (상대 좌표)
        click_x = event.position().x()
        click_y = event.position().y()
        
        # 이미지 영역 내부인지 확인
        if (click_x >= offset_x and click_x < offset_x + drawn_w and
            click_y >= offset_y and click_y < offset_y + drawn_h):
            
            # 원본 좌표 역산
            org_x = int((click_x - offset_x) / ratio)
            org_y = int((click_y - offset_y) / ratio)
            
            # 범위 안전 장치
            org_x = max(0, min(org_x, pix_size.width() - 1))
            org_y = max(0, min(org_y, pix_size.height() - 1))
            
            # 색상 추출 (QPixmap -> QImage)
            color = self.current_preview_original.toImage().pixelColor(org_x, org_y)
            
            # 설정 적용
            self.config.selected_color = color.name()
            self.preview_color.setStyleSheet(f"background-color: {color.name()}; border: 1px solid gray;")
            self.save_config()
            
            # Auto 모드라면 Single 모드로 변경 제안? (사용자 편의)
            # 일단 색상만 변경. 모드는 사용자가 바꿀 수 있음.
            # 피드백: "색상 지정방식은 스포이드 기능이 있어야 한다"
            
            # 툴팁 표시 또는 상태바 (여기선 콘솔 로그)
            print(f"Picked Color: {color.name()} at ({org_x}, {org_y})")

    def apply_config(self):
        self.combo_mode.setCurrentIndex(self.config.color_mode)
        self.preview_color.setStyleSheet(f"background-color: {self.config.selected_color}; border: 1px solid gray;")
        self.slider_tolerance.setValue(self.config.tolerance)
        self.slider_erosion.setValue(self.config.edge_erosion)
        self.chk_same_folder.setChecked(self.config.same_folder)
        self.chk_overwrite.setChecked(self.config.overwrite)
        self.update_ui_state()

    def update_config_from_ui(self):
        self.config.color_mode = self.combo_mode.currentIndex()
        # color는 pick_color에서 갱신됨
        self.config.tolerance = self.slider_tolerance.value()
        self.config.edge_erosion = self.slider_erosion.value()
        self.config.same_folder = self.chk_same_folder.isChecked()
        self.config.overwrite = self.chk_overwrite.isChecked()
        self.config.save()

    def save_config(self):
        self.update_config_from_ui()

    def on_option_changed(self):
        self.update_ui_state()
        self.save_config()

    def on_tolerance_changed(self, val):
        self.lbl_tolerance_val.setText(str(val))
        self.save_config()
        
    def on_erosion_changed(self, val):
        self.lbl_erosion_val.setText(f"{val}px")
        self.save_config()

    def update_ui_state(self):
        mode = self.combo_mode.currentIndex()
        self.btn_pick_color.setEnabled(mode != ColorMode.AUTO)
        has_files = len(self.selected_files) > 0
        self.btn_preview.setEnabled(has_files)
        self.btn_process.setEnabled(has_files)

    def pick_color(self):
        color = QColorDialog.getColor(QColor(self.config.selected_color), self, "색상 선택")
        if color.isValid():
            self.config.selected_color = color.name()
            self.preview_color.setStyleSheet(f"background-color: {color.name()}; border: 1px solid gray;")
            self.save_config()

    def select_files(self):
        files, _ = QFileDialog.getOpenFileNames(self, "파일 선택", "", "Images (*.png *.jpg *.jpeg *.bmp *.webp);;All Files (*.*)")
        if files:
            self.add_files(files)

    def select_folder(self):
        folder = QFileDialog.getExistingDirectory(self, "폴더 선택")
        if folder:
            # Watcher 설정
            if self.current_folder:
                self.watcher.removePath(self.current_folder)
            
            self.current_folder = folder
            self.watcher.addPath(folder)
            
            # 초기화 및 로드
            self.refresh_folder_list()

    def on_directory_changed(self, path):
        if path == self.current_folder:
            print(f"Folder changed: {path}")
            self.refresh_folder_list()

    def refresh_folder_list(self):
        # 기존 선택 파일명 저장 (복구용)
        # 단순히 전체 리셋 후 다시 로드
        self.selected_files = []
        self.list_files.clear()
        self.frame_before.clear()
        self.frame_after.clear()
        self.btn_preview.setEnabled(False)
        self.btn_process.setEnabled(False)
        
        if not self.current_folder or not os.path.exists(self.current_folder):
            return

        files = []
        extensions = {'.png', '.jpg', '.jpeg', '.bmp', '.webp', '.gif'}
        try:
            for f in os.listdir(self.current_folder):
                if os.path.splitext(f)[1].lower() in extensions:
                    files.append(os.path.join(self.current_folder, f))
            self.add_files(files)
        except Exception as e:
            print(f"Scan error: {e}")

    def add_files(self, paths):
        for path in paths:
            path = os.path.normpath(path)
            if path not in self.selected_files:
                self.selected_files.append(path)
                self.list_files.addItem(os.path.basename(path))
        
        self.update_ui_state()
        if self.list_files.count() > 0 and self.list_files.currentRow() == -1:
            self.list_files.setCurrentRow(0)

    def on_file_selected(self, row):
        if row >= 0 and row < len(self.selected_files):
            file_path = self.selected_files[row]
            self.load_original_image(file_path)

    def load_original_image(self, path):
        try:
            pixmap = QPixmap(path)
            if not pixmap.isNull():
                self.current_preview_original = pixmap
                self.frame_before.setPixmap(pixmap.scaled(self.frame_before.size(), Qt.AspectRatioMode.KeepAspectRatio, Qt.TransformationMode.SmoothTransformation))
                self.frame_before.setCursor(Qt.CursorShape.CrossCursor) # 스포이드 커서
                self.frame_after.clear()
        except Exception as e:
            print(f"Load error: {e}")

    def process_preview(self):
        row = self.list_files.currentRow()
        if row < 0: return # 메시지 박스 생략 (자주 뜰 수 있음)
        
        path = self.selected_files[row]
        
        try:
            img = ImageProcessor.process_image(
                path, 
                self.config.color_mode, 
                self.config.selected_color, 
                self.config.tolerance, 
                self.config.edge_erosion
            )
            
            if img:
                # PIL Image -> QPixmap
                qim = ImageQt(img)
                pixmap = QPixmap.fromImage(qim)
                self.frame_after.setPixmap(pixmap.scaled(self.frame_after.size(), Qt.AspectRatioMode.KeepAspectRatio, Qt.TransformationMode.SmoothTransformation))
        except Exception as e:
            QMessageBox.critical(self, "오류", f"미리보기 실패: {e}")

    def process_all(self):
        self.btn_process.setEnabled(False)
        self.worker = Worker(self.selected_files, self.config)
        self.worker.finished.connect(self.on_process_finished)
        self.worker.start()

    def on_process_finished(self, success, fail):
        self.btn_process.setEnabled(True)
        QMessageBox.information(self, "완료", f"처리 완료!\n\n성공: {success}\n실패: {fail}")

    # Drag & Drop
    def dragEnterEvent(self, event: QDragEnterEvent):
        if event.mimeData().hasUrls():
            event.accept()
        else:
            event.ignore()

    def dropEvent(self, event: QDropEvent):
        files = []
        for url in event.mimeData().urls():
            path = url.toLocalFile()
            if os.path.isdir(path):
                extensions = {'.png', '.jpg', '.jpeg', '.bmp', '.webp', '.gif'}
                for f in os.listdir(path):
                    if os.path.splitext(f)[1].lower() in extensions:
                        files.append(os.path.join(path, f))
            else:
                files.append(path)
        
        if files:
            self.add_files(files)

    def closeEvent(self, event):
        self.save_config()
        event.accept()
    
    def show_usage(self):
        QMessageBox.information(self, "사용 방법", "1. 파일을 드래그하거나 선택하세요.\n2. 옵션을 설정하세요.\n3. 처리 시작 버튼을 누르세요.")

    def show_about(self):
        QMessageBox.information(self, "정보", f"AutoAlphaChannel Python v{__version__}\n\ngithub.com/saintiron82/AutoAlphaChannel")
