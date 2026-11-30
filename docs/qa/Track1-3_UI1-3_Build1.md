# qa 기록: Track-1∼3, UI-1∼3, Build-1

- 검증일: 2026-12-01 / 대상 커밋: d98138a, 9eca2ce, c51437b, ff11f41 (명세 01 기준 97a5fe1)
- 기준: 명세 01 §2.7, §3.3c, §3.7, §4.1, §4.2∼4.2c, §4.4a
- 판정: **통과** (실기기 동작은 2026-12-01 사용자 확인 결과를 그대로 쓰고 다시 판정하지 않음)

## 자동 테스트
- 대상 코드(`FaceTracker`, `ScreenOrientationSetting`, `DebugHud`, `ServerSettingsPanel`, `UiKit`)는 모두 `Assembly-CSharp`에 있어 테스트 asmdef가 참조할 수 없다(`qa-test` 2절). 새 테스트는 추가하지 않았다.
- 회귀: 기존 EditMode 22개 통과(iOS 대상 배치 컴파일 포함).
- 정적 대조: `DebugHud`의 그룹 표(Eye·Brow·Mouth1·Mouth2·Etc 좌우 열)가 명세 §4.2b 표와 같고, 이름 52개가 `FaceBlendShapes` 52개와 중복·누락 없이 일치.

## 구조 검토 (막을 위험 없음)
- 계층 분리: `FaceTracker`는 네트워크를 모르고 화면 방향 값만 받는다(App이 연결). `Socket`은 ARKit을 모른다.
- 카메라 영상: 씬에 `ARCameraBackground` 없음, CPU 이미지 접근 없음, HUD는 검은 배경.
- 로그·화면: 서버 주소를 출력하지 않는다(상태·에러 코드만). 로그 추가 없음.
- 화면 방향: 허용 3값 외는 무시·세로로 복원, 자동 회전 4종 모두 끔, `Face.Orientation`에 저장.
- 기울기: roll = atan2(−gx, gy), pitch = asin(gz)가 명세 §3.7 부호(시계 방향 +, 뒤로 젖힘 +)와 맞다. 0.1초 갱신, 소수 1자리, ±1° 안 초록.
- 빌드 스크립트: 명세 §2.7 4단계(ipa → `ideviceinstaller install`, 폰 연결 확인, 도구 없으면 brew 안내, 자동 실행 안 함, `--no-install` 유지)와 같다. 출력은 git 제외 폴더(`Builds/`).

## 개선점 (선택, 반려 사유 아님)
1. `FaceTracker`의 ±90° 보정 코드(`ScreenCorrection`, `Orientation`, `r`·`toDevice` 곱, 주석 "R = Rz(θ)", `NoseTipLocal` 주석의 "화면 방향 보정")는 §3.3c 확정으로 쓰이지 않는다. 비교용으로 남긴 것이지만 확정됐으니 정리 후보.
2. 코끝 선택이 "z 평균에서 가장 먼 정점(절댓값)"이라 명세 §4.2c "카메라 쪽으로 가장 튀어나온"과 표현이 다르다(이론상 뒤쪽 가장자리 정점도 후보). 실기기에서 코끝으로 확인됐으므로 그대로 둬도 된다.
3. `ScreenOrientationSetting.Changed`는 정적 이벤트(C# `static event`)이고 App의 구독을 풀지 않는다. 기기에서는 문제없고, 에디터에서 도메인 리로드를 끈 채 여러 번 Play하면 구독이 쌓일 수 있다.
