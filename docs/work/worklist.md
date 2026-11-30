# 작업 목록

## 현재 진행 (갱신: 2026-11-30 저녁)
- 진행 중: 없음
- 마지막 완료: Track-1·2 화면 방향 보정·폰 기울기(d98138a, 실기기 확인은 plan_review)
- 대기: Net-1 ← plan_review 보류(Synapse §3a), 실기기 확인(plan_review 사용자 할 일 8건)
- 다음: UI-1∼3 (developer 한 번). Track-1·2 실기기 확인은 UI-1(방향 선택)·UI-3(기울기 표시) 뒤가 편하다. Net-1은 실기기 확인 결과를 받은 뒤
- 메모: VishasAgent #3(Unity 허용 규칙) 근거: 사용자 2026-11-30 "Unity CLI면 된다, `.meta`·에셋 직접 작성은 우회"(CLAUDE.md 작업 원칙에 반영). developer는 Bash에서 `Unity.exe -batchmode -nographics -quit -projectPath . -buildTarget iOS -logFile .temp/…`로 실행(Track-1·2). 자동 모드라 승인 창 근거는 없음

## 영역
Track(얼굴 추적), UI(화면), Net(송신·서버 연결), Proto(얼굴 데이터 프로토콜) / 다음 번호: Track-3, UI-4, Net-2, Proto-2

## Track. 얼굴 추적

## UI. 화면
- [ ] UI-1 [P1] 화면 구성 개편(기어·자세 토글, FPS 우상단, 수평 표시, 방향 선택) — 명세: 01 §4.2, §4.2a
- [ ] UI-2 [P1] 블렌드셰이프 그룹 목록(◁ ▷, 세로 2열 / 가로 좌우 아래) — 명세: 01 §4.2b
- [ ] UI-3 [P1] 코끝 점·xyz 축 표시 — 명세: 01 §4.2c

## Net. 송신·서버 연결
- [ ] Net-1 [P2] Synapse §3a 공통 연결 동작에 맞추기 — 명세: 01 §4.6b (보류 대기: plan_review "Synapse §3a 공통 연결 동작에 맞출지")

## Proto. 얼굴 데이터 프로토콜

## 올린 이슈
- 없음
