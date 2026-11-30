# 작업 목록

## 현재 진행 (갱신: 2026-12-01)
- 마지막 완료: UI-4 축 표시 머리 중심 기준(171f4fa, 컴파일·EditMode 22/22 통과). qa Track-1∼3, UI-1∼3, Build-1 통과(005dccc, EditMode 22/22, 새 테스트 없음: 대상 코드가 Assembly-CSharp라 테스트에서 참조 불가). 화면 방향·기울기 실기기 확인(2026-12-01, 세 방향 모두 통과 → 명세 01 §3.3c·3.7·4.4a 확정). Track-3 가로 보정 제거·Roll 부호(9eca2ce), Build-1 ideviceinstaller 설치(ff11f41, Mac 설치 확인). 실기기 확인은 plan_review
- 우회 중: iOS 27.2.1은 Xcode 15.2로 설치 불가 → `ideviceinstaller`로 수동 설치(2026-11-30 성공). plan_review 보류 "iOS 27 기기에 설치 안 됨"
- 대기: Net-1 ← plan_review 보류(Synapse §3a), 실기기 확인(plan_review 사용자 할 일 9건)
- 진행 중: Track-4(developer)
- 다음: 사용자 실기기 확인(UI-4 축 표시 포함). Net-1은 송신 실기기 확인(plan_review 송신 첫 접속·재접속) 결과를 받은 뒤
- 메모: VishasAgent #3(Unity 허용 규칙) 근거: 사용자 2026-11-30 "Unity CLI면 된다, `.meta`·에셋 직접 작성은 우회"(CLAUDE.md 작업 원칙에 반영). developer는 Bash에서 `Unity.exe -batchmode -nographics -quit -projectPath . -buildTarget iOS -logFile .temp/…`로 실행(Track-1·2). 자동 모드라 승인 창 근거는 없음

## 영역
Track(얼굴 추적), UI(화면), Net(송신·서버 연결), Proto(얼굴 데이터 프로토콜), Build(빌드 도구) / 다음 번호: Track-5, UI-5, Net-2, Proto-2, Build-2

## Track. 얼굴 추적
- [ ] Track-4 [P3] 쓰지 않는 화면 방향 ±90° 보정 코드 제거(`FaceTracker.ScreenCorrection`·`CameraReflectsScreenOrientation`, 그것만 쓰는 `Orientation` 속성과 `AppBootstrap` 구독). 동작 변화 없음 — 명세: 01 §3.3c (qa 005dccc 개선점 1, 사용자 2026-12-01)

## UI. 화면

## Net. 송신·서버 연결
- [ ] Net-1 [P2] Synapse §3a 공통 연결 동작에 맞추기 — 명세: 01 §4.6b (보류 대기: plan_review "Synapse §3a 공통 연결 동작에 맞출지")

## Proto. 얼굴 데이터 프로토콜

## Build. 빌드 도구

## 올린 이슈
- 없음
