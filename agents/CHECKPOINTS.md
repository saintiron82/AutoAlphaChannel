# AutoAlphaChannel (Python) - 체크포인트 문서

> **Jina**와 **Lily**가 관리하는 Python 포팅 프로젝트 체크포인트입니다.

---

## 체크포인트 개요

| CP | 목표 | 담당 | 상태 | 테스트 | 커밋 |
|----|------|------|------|--------|------|
| CP-1 | 환경 설정 & GUI 기초 | Lily | ✅ 완료 | 2/2 | - |
| CP-2 | GUI 레이아웃 구현 | Lily | ✅ 완료 | 2/2 | - |
| CP-3 | 이미지 처리 로직 (NumPy) | Lily | ✅ 완료 | 2/2 | - |
| CP-4 | 기능 통합 (이벤트/Config) | Lily | ✅ 완료 | 2/2 | - |
| CP-5 | CLI & PyInstaller 배포 | Lily | ✅ 완료 | 2/2 | - |


**상태**: ⬜ 대기 | 🔄 진행중 | ✅ 완료 | ❌ 실패

---

## CP-1: 환경 설정 & GUI 기초
- [ ] 가상환경 (`venv`) 생성 및 활성화
- [ ] `requirements.txt` 작성 (`PyQt6`, `Pillow`, `numpy`, `pyinstaller`)
- [ ] `main.py` 진입점 생성 (빈 윈도우 띄우기)

## CP-2: GUI 레이아웃 구현
- [ ] `gui/main_window.py` 작성
- [ ] 3단 레이아웃 (파일목록, 옵션, 미리보기)
- [ ] 기존 C# 디자인과 동일하게 위젯 배치 (QListWidget, QSlider 등)

## CP-3: 이미지 처리 로직
- [ ] `core/processor.py` 작성
- [ ] `Pillow` 이미지 로드/저장
- [ ] `NumPy` 기반 투명화 연산 (Auto/Single/Tolerance)
- [ ] Edge Erosion 알고리즘 이식

## CP-4: 기능 통합
- [ ] 파일/폴더 선택 다이얼로그 연결
- [ ] 옵션 변경 시 미리보기 자동 갱신
- [ ] `core/config.py` 설정 저장/로드
- [ ] 덮어쓰기 로직 구현

## CP-5: CLI & 배포
- [ ] `argparse` CLI 인자 처리
- [ ] `PyInstaller`로 단일 EXE 빌드
- [ ] 최종 테스트 및 배포

---
## 참조
- 기존 C# 소스 코드 (로직 참조용)
