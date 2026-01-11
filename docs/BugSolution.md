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

### 권장 사용법
```
Auto 모드 사용 시 tolerance 20~30 권장
가장자리가 남으면 tolerance 값 증가
```
