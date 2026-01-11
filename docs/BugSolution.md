# BugSolution - 버그 및 해결책 기록

> 작업 과정에서 발생한 문제와 해결책을 기록합니다.

---

## [2026-01-12] Auto 모드 가장자리 잔여물 문제

### 문제
- Auto 모드로 배경 투명화 시 이미지 가장자리에 아주 가느다란 원본 색상이 남음
- 특히 안티앨리어싱된 이미지에서 두드러짐

### 원인
- Auto 모드가 4개 코너의 정확한 색상만 감지
- 가장자리 픽셀은 안티앨리어싱/압축으로 인해 미세하게 다른 색상
- tolerance가 Auto 모드에 적용되지 않았음

### 해결책
- Auto 모드에서도 tolerance 설정 UI를 표시
- 사용자가 tolerance 값을 조절하여 가장자리 잔여물 제거 가능
- 기본값 tolerance 20으로 대부분의 경우 해결

### 변경 파일
- `Form1.cs`: CmbColorMode_SelectedIndexChanged에서 모든 모드에 tolerance 표시

### 코드
```csharp
// Edge Erosion 적용 예시
var result = AlphaProcessor.ProcessImage(filePath, mode, color, tolerance, edgeErosion);
```

---

## [2026-01-12] Edge Erosion 기능 추가

### 해결책 상세
- **Edge Erosion 슬라이더**: 0~10px 범위로 조절 가능
- 투명 영역과 인접한 불투명 픽셀을 점진적으로 투명화
- **Before/After 미리보기**: 적용 전후를 시각적으로 비교 가능

### 권장 설정
| 이미지 유형 | Tolerance | Edge Erosion |
|-------------|-----------|--------------|
| 일반 이미지 | 20-30 | 1-2px |
| 안티앨리어싱 많은 이미지 | 30-50 | 2-3px |
| 압축 아티팩트 있는 이미지 | 50-80 | 3-5px |
