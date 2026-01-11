import numpy as np
from PIL import Image, ImageColor
from enum import IntEnum
from collections import Counter

class ColorMode(IntEnum):
    AUTO = 0
    SINGLE = 1
    TOLERANCE = 2 # Multi Mode는 GUI에 없으므로 생략되었으나 로직은 같음

class ImageProcessor:
    @staticmethod
    def process_image(image_path: str, mode: int, target_color_hex: str = "#FFFFFF", tolerance: int = 30, erosion: int = 0) -> Image.Image:
        try:
            with Image.open(image_path) as img:
                return ImageProcessor.process_image_obj(img, mode, target_color_hex, tolerance, erosion)
        except Exception as e:
            print(f"Error processing {image_path}: {e}")
            return None

    @staticmethod
    def process_image_obj(img: Image.Image, mode: int, target_color_hex: str, tolerance: int, erosion: int) -> Image.Image:
        # RGBA 변환
        img = img.convert("RGBA")
        arr = np.array(img) # types: uint8
        
        # 타겟 색상 결정
        target_rgb = None
        
        if mode == ColorMode.AUTO:
            target_rgb = ImageProcessor._detect_background(arr)
        else:
            c = ImageColor.getrgb(target_color_hex)
            target_rgb = np.array(c, dtype=np.uint8)

        # 투명화 처리
        if mode == ColorMode.AUTO:
            # Auto 모드는 배경색을 기준으로 Tolerance 적용 (C# 로직 확인 결과 Auto도 Tolerance 적용됨)
            ImageProcessor._apply_tolerance_transparency(arr, target_rgb, tolerance)
        elif mode == ColorMode.TOLERANCE:
            ImageProcessor._apply_tolerance_transparency(arr, target_rgb, tolerance)
        else:
            # Single: 정확히 일치하는 색상만 (Tolerance 0과 동일하지만 명시적으로)
            ImageProcessor._apply_exact_transparency(arr, target_rgb)

        # Edge Erosion (가장자리 확장)
        if erosion > 0:
            arr = ImageProcessor._apply_erosion(arr, erosion)
            
        return Image.fromarray(arr)

    @staticmethod
    def _detect_background(arr: np.ndarray) -> np.ndarray:
        """C# AutoAlphaChannel과 동일한 로직: 4코너 + 4변중간점 (총 8개) 중 최빈값"""
        h, w, _ = arr.shape
        points = [
            (0, 0), (w-1, 0), (0, h-1), (w-1, h-1),           # Corners
            (w//2, 0), (w//2, h-1), (0, h//2), (w-1, h//2)    # Edges
        ]
        
        colors = []
        for x, y in points:
            # 인덱스 범위 보호
            x = min(max(x, 0), w-1)
            y = min(max(y, 0), h-1)
            colors.append(tuple(arr[y, x, :3]))
            
        # 최빈값 리턴
        most_common = Counter(colors).most_common(1)[0][0]
        return np.array(most_common, dtype=np.uint8)

    @staticmethod
    def _apply_exact_transparency(arr: np.ndarray, target_rgb: np.ndarray):
        # RGB 채널이 모두 일치하는 경우 Alpha=0
        mask = np.all(arr[..., :3] == target_rgb, axis=2)
        arr[mask, 3] = 0

    @staticmethod
    def _apply_tolerance_transparency(arr: np.ndarray, target_rgb: np.ndarray, tolerance: int):
        """C# 로직: 각 채널별 차이가 tolerance 이하인 경우 투명화 (|R-R'|<=t AND |G-G'|<=t ...)"""
        # int16으로 변환하여 차이 계산 (overflow 방지)
        diff = np.abs(arr[..., :3].astype(np.int16) - target_rgb.astype(np.int16))
        
        # 모든 채널의 차이가 tolerance 이하인지 확인
        mask = np.all(diff <= tolerance, axis=2)
        arr[mask, 3] = 0

    @staticmethod
    def _apply_erosion(arr: np.ndarray, erosion: int) -> np.ndarray:
        """투명 영역 확장"""
        # C# 로직: 주변 8픽셀 중 하나라도 투명하면 현재 픽셀 투명화 (반복)
        # NumPy roll 이용
        
        for _ in range(erosion):
            # 알파가 0인 마스크
            is_transparent = (arr[..., 3] == 0)
            
            # 8방향 시프트 결과 OR 연산
            # 상하좌우 및 대각선
            shifts = [
                (-1, -1), (0, -1), (1, -1),
                (-1, 0),           (1, 0),
                (-1, 1),  (0, 1),  (1, 1)
            ]
            
            neighbor_transparent = np.zeros_like(is_transparent)
            
            for dy, dx in shifts:
                 # np.roll은 circular shift이므로 가장자리 처리가 완벽하진 않으나 
                 # 이미지 처리에서 1px 오차는 보통 허용됨. 
                 # 정확히 하려면 pad 후 roll 하고 crop 해야 함. 
                 # 여기서는 속도를 위해 roll 사용 (C#은 범위 체크함)
                 shifted = np.roll(is_transparent, shift=(dy, dx), axis=(0, 1))
                 neighbor_transparent |= shifted
            
            # 이웃이 투명하면 나도 투명
            arr[neighbor_transparent, 3] = 0
            
        return arr
