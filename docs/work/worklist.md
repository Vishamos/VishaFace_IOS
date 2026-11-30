# 작업 목록

## 현재 진행 (갱신: 2026-11-30 저녁)
- 진행 중: 없음
- 마지막 완료: Track-3 가로 보정 제거·Roll 부호(9eca2ce, 컴파일·EditMode 22/22 통과), Build-1 ideviceinstaller 설치(ff11f41, Mac 설치 확인). 실기기 확인은 plan_review
- 우회 중: iOS 27.2.1은 Xcode 15.2로 설치 불가 → `ideviceinstaller`로 수동 설치(2026-11-30 성공). plan_review 보류 "iOS 27 기기에 설치 안 됨"
- 대기: Net-1 ← plan_review 보류(Synapse §3a), 실기기 확인(plan_review 사용자 할 일 8건. 화면 개편은 2026-11-30 확인, 이번 회차는 얼굴 추적 항목만)
- 다음: 사용자 실기기 확인(Track-3: 세로 Roll 시계 방향 +, 가로-왼쪽·오른쪽 확인 표 1a∼1i. 세로 1b∼1e·1i 결과도 아직 못 받음) → 결과로 명세 01 §3.3c·3.7 확정. 그 뒤 qa(Track-1∼3, UI-1∼3, Build-1). Net-1은 실기기 확인 결과를 받은 뒤
- 메모: VishasAgent #3(Unity 허용 규칙) 근거: 사용자 2026-11-30 "Unity CLI면 된다, `.meta`·에셋 직접 작성은 우회"(CLAUDE.md 작업 원칙에 반영). developer는 Bash에서 `Unity.exe -batchmode -nographics -quit -projectPath . -buildTarget iOS -logFile .temp/…`로 실행(Track-1·2). 자동 모드라 승인 창 근거는 없음

## 영역
Track(얼굴 추적), UI(화면), Net(송신·서버 연결), Proto(얼굴 데이터 프로토콜), Build(빌드 도구) / 다음 번호: Track-4, UI-4, Net-2, Proto-2, Build-2

## Track. 얼굴 추적

## UI. 화면

## Net. 송신·서버 연결
- [ ] Net-1 [P2] Synapse §3a 공통 연결 동작에 맞추기 — 명세: 01 §4.6b (보류 대기: plan_review "Synapse §3a 공통 연결 동작에 맞출지")

## Proto. 얼굴 데이터 프로토콜

## Build. 빌드 도구

## 올린 이슈
- 없음
