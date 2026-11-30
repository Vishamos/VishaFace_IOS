# 작업 목록

## 현재 진행 (갱신: 2026-11-30 저녁)
- 진행 중: Build-1(developer)
- 마지막 완료: 가로 사용·화면 개편 묶음 Track-1·2(d98138a), UI-1∼3(c51437b). 실기기 확인은 plan_review
- 우회 중: iOS 27.2.1은 Xcode 15.2로 설치 불가 → `ideviceinstaller`로 수동 설치(2026-11-30 성공). plan_review 보류 "iOS 27 기기에 설치 안 됨"
- 대기: Net-1 ← plan_review 보류(Synapse §3a), 실기기 확인(plan_review 사용자 할 일 8건. 화면 개편은 2026-11-30 확인, 이번 회차는 얼굴 추적 항목만)
- 다음: 새 세션에서 qa(Track-1·2, UI-1∼3, 명세 01 §3.3c·3.7·4.2∼4.2c·4.4a, 커밋 d98138a·c51437b). security: push 안 한 커밋(∼eef5b71) 문제 없음(2026-11-30). Net-1은 실기기 확인 결과를 받은 뒤
- 메모: VishasAgent #3(Unity 허용 규칙) 근거: 사용자 2026-11-30 "Unity CLI면 된다, `.meta`·에셋 직접 작성은 우회"(CLAUDE.md 작업 원칙에 반영). developer는 Bash에서 `Unity.exe -batchmode -nographics -quit -projectPath . -buildTarget iOS -logFile .temp/…`로 실행(Track-1·2). 자동 모드라 승인 창 근거는 없음

## 영역
Track(얼굴 추적), UI(화면), Net(송신·서버 연결), Proto(얼굴 데이터 프로토콜), Build(빌드 도구) / 다음 번호: Track-3, UI-4, Net-2, Proto-2, Build-2

## Track. 얼굴 추적

## UI. 화면

## Net. 송신·서버 연결
- [ ] Net-1 [P2] Synapse §3a 공통 연결 동작에 맞추기 — 명세: 01 §4.6b (보류 대기: plan_review "Synapse §3a 공통 연결 동작에 맞출지")

## Proto. 얼굴 데이터 프로토콜

## Build. 빌드 도구
- [ ] Build-1 [P1] 빌드 스크립트 4단계를 `ideviceinstaller` 설치로 바꾸기(`.ipa` 묶기, 연결·도구 확인, 자동 실행 없음, 예시 설정에서 `DEVICE_ID` 정리) — 명세: 01 §2.7, §2.1a. 사용자 선택 2026-11-30. `tools/`라 security 대상

## 올린 이슈
- 없음
