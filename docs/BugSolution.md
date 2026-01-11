# BugSolution - 버그 및 해결책 기록

> 작업 과정에서 발생한 문제와 해결책을 기록합니다.

---

<!-- 예시 형식:
## [2026-01-11] 이미지 로딩 실패 문제

### 문제
- 특정 PNG 파일에서 `OutOfMemoryException` 발생
- 파일 크기가 10MB 이상일 때 발생

### 원인
- `Bitmap` 객체가 메모리를 즉시 해제하지 않음

### 해결책
- `using` 문으로 `Bitmap` 객체 즉시 해제
- 대용량 이미지는 스트림으로 처리

### 코드
```csharp
using (var bitmap = new Bitmap(filePath))
{
    // 처리 로직
}
```
-->

(아직 기록된 버그가 없습니다)
