# 01. VishaFaceI 앱 명세

- 작성: 2026-11-17 / 갱신: 2026-11-30
- 상태: **초안**
- 위치: 2026-11-26 `docs/spec.md`에서 옮김(`visha-common` 문서 구조). 프로토콜 문서·코드 주석의 "사양 §x"·"명세 §x"는 이 문서의 절이다.
- 근거
  - `iPhone_Capture_준비사항.md` (2026-11-16, 사용자 작성) — 아래 표의 "준비 문서"
  - 근거 노션: `VishaFace_IOS` (수정 2026-11-16 15:33), `VishaSTD` 장비 목록 (16:24). 비교할 때만 다시 읽는다.
- 참조 규약
  - `Vishamos/VishaSynapse:docs/protocol/README.md @c424b9e` — 아래 표의 "Synapse 프로토콜". 2026-11-30 대조: 기존 항목(§1∼§4, §6∼§8)은 그대로 맞고, 새로 생긴 §3a(클라이언트 공통 연결 동작)·§5b(컨트롤러 ↔ 기기 설정·로그)는 4.6a∼4.7에 반영
  - `Vishamos/VishaFace @c3f0a88` — 기존 Android 앱 (Unity 6000.3, ARCore). **테스트용 앱이라 단순 비교 참고만 한다.** 수치(FPS·메시지 크기 등)는 iOS 기준으로 정한다(사용자 2026-11-18).

항목 구분: `확정` 근거 문서·사용자 결정에 명확한 것 / `해석` 모호한 부분을 보충한 것(승인 필요) / `확인 필요` 결정이 필요한 것 / `AI 제안` 근거에 없는 것 / `불일치` 근거끼리 다른 것

---

## 1. 범위

| # | 내용 | 구분 | 근거 |
|---|---|---|---|
| 1.1 | iPhone 전면 카메라로 얼굴을 추적하고, 결과를 VishaSynapse로 보낸다. | 확정 | 준비 문서 §0 |
| 1.2 | 받는 쪽(Vishamos / Unity)은 범위 밖이다. | 확정 | 준비 문서 §0 |
| 1.3 | 웹캠 트래커와 저장소를 분리한 별도 프로젝트로 둔다. | 확정 | 준비 문서 §0 |
| 1.4 | 기기 식별값(시그니처)은 **22 (Face iOS)**. 묶음 시그니처는 없다. | 확정 | Synapse 프로토콜 §2 |

## 2. 개발 환경

| # | 내용 | 구분 | 근거 |
|---|---|---|---|
| 2.1 | 기기: **iPhone SE 2세대 (A13, MXD22KH/A, `iPhone12,8`), iOS 27.2.1**(2026-11-17에는 18.7.8, 11-23 이후 업데이트됨). TrueDepth 없음 → RGB 카메라로 ARKit 얼굴 추적. iOS는 내릴 수 없다(Apple이 이전 버전 서명을 멈춤). | 확정 | 사용자 답변 2026-11-17, 2026-11-30 |
| 2.1a | 설치: Xcode 15.2에서 iOS 18.7.8 폰에는 직접 설치가 됐다(공식 지원은 iOS 17.2까지지만 2026-11-18 설치·실행·얼굴 추적 확인). **iOS 27.2.1에서는 안 된다**: 개발자 디스크 이미지 마운트 실패(`0xe8000076 Could not support development`). 스크립트·Xcode Run 모두 같고, Finder 끌어다 놓기는 반응 없음, Apple Configurator는 macOS 15.7 이상 요구. **우회 설치는 된다(2026-11-30)**: Archive 안의 `.app`을 `Payload/`에 넣어 zip한 `.ipa`를 `ideviceinstaller install <ipa>`(Homebrew)로 설치. 이 버전은 `-i` 옵션이 없고 명령어 형식을 쓴다. 자동 실행은 안 되므로 폰에서 직접 연다. 근본 해결은 새 Mac(plan_review 보류 "iOS 27 기기에 설치 안 됨") | 확정 | Mac 실기기 시험 2026-11-18, 2026-11-30 |
| 2.1b | iPhone 업데이트 원칙: 자동 업데이트(iOS 업데이트 다운로드·설치)는 끈다. "보안 응답 및 시스템 파일"은 켜 둔다. iOS는 빌드 Mac의 Xcode가 그 버전을 지원하는 것을 확인한 뒤에 올린다(Xcode 먼저, iPhone 나중). 방송 직전에는 올리지 않는다. 업데이트를 아예 막지는 않는다(보안 패치, 새 Xcode의 최소 지원 iOS가 올라감). 지금 Mac(2.4)에서 우회 설치가 되면 새 Mac을 마련할 때까지 올리지 않는다 | 확정 | 사용자 결정 2026-11-30 (2.1a 설치 불가 뒤) |
| 2.2 | 개발 방식: **Unity 6.0 LTS (6000.0.x) + AR Foundation·Apple ARKit XR Plugin 6.0.x** | 확정 | 사용자 답변 2026-11-17 |
| 2.2a | Unity 6.3은 쓰지 않는다. iOS 빌드에 Xcode 16이 필요하고, 실제로 Xcode 15에서 UnityFramework 헤더 에러로 컴파일되지 않았다(2026-11-17). Xcode 16이 필요한 버전으로 올리지 않는다. | 확정 | Mac 빌드 시험 |
| 2.2b | Xcode 설정 User Script Sandboxing: Unity 6.3에서는 No로 바꿔야 했다(`Sandbox: il2cpp deny file-read-data`). 6.0 빌드는 바꾸지 않고도 성공했다. 다시 에러가 나면 `Unity-iPhone`·`UnityFramework`·`GameAssembly` 타깃에서 No로 바꾼다. | 확정(6.3) / 해석(6.0 불필요) | Mac 빌드 시험 2026-11-17, 18 |
| 2.3 | 코드 작성은 Windows, **빌드·실기기 설치만 Mac**에서 한다. 두 PC 사이는 git으로 옮긴다. | 확정 | 사용자 답변 2026-11-17 |
| 2.4 | 빌드 Mac: iMac Retina 4K 2017, Intel i5 3GHz, 32GB, Radeon Pro 555, **macOS Ventura 13.7.8 → Xcode 15.2가 상한** (15.3부터 Sonoma 필요). 이 기종은 공식 지원 macOS가 Ventura까지라 더 올릴 수 없다. | 확정 | 사용자 답변, Apple Xcode 지원 표 |
| 2.5 | 개발자 계정: 무료 Apple ID(Personal Team). 7일마다 재설치. Bundle ID `com.VishaSTD.VishaFaceIOS`는 바꾸지 않는다(무료 계정은 7일에 App ID 10개 제한). 네트워크: 서버와 같은 공유기 LAN(Wi-Fi). | 확정 | 사용자 답변 2026-11-17, Synapse 프로토콜 §1 |
| 2.6 | 배포: **App Store에 올리지 않는다.** 개인 기기에 직접 설치만 한다. | 확정 | 사용자 답변 2026-11-17 |
| 2.7 | 빌드 자동화: Mac에서 `bash tools/build_ios.sh`(또는 `tools/Build_iOS.command` 더블클릭) 한 번으로 pull → Unity 배치 빌드(`Assets/Editor/IosBuildScript.cs`) → xcodebuild → 설치. Team ID는 `tools/build_ios.local.sh`(git 제외). **4단계 설치(2026-11-30 변경, 2.1a 때문)**: ③에서 만든 서명된 `.app`을 `Builds/` 아래 `Payload/`에 복사해 zip한 `.ipa`를 만들고 `ideviceinstaller install <ipa>`로 설치한다. `devicectl`은 쓰지 않는다(iOS 27에서 디스크 이미지 마운트 실패). 기기는 지정하지 않는다(연결된 폰 1대 전제, `idevice_id -l`로 연결 확인. 없으면 "폰 연결·잠금 해제·신뢰" 안내 후 실패). `DEVICE_ID` 설정은 더 쓰지 않는다. `ideviceinstaller`가 없으면 `brew install ideviceinstaller` 안내 후 실패. 자동 실행은 하지 않고 "폰에서 직접 실행" 안내를 출력한다(실행에 디스크 이미지가 필요). 설치 도구 버전에 따라 옵션 형식이 다르다: 지금 Mac의 버전은 `-i`가 없고 `install` 명령어 형식만 된다. `--no-install`은 그대로. Jenkins·GitHub Actions는 쓰지 않는다(1인 개발, 무료 계정 서명, 공개 저장소라 self-hosted runner 위험). 2026-11-21 유선 설치까지 4단계 통과. 무선 설치는 `Failed to allocate RSD device`로 실패(원인 미확정). | 확정(유선) / 확인 필요(무선) | 사용자 결정·Mac 시험 2026-11-21 |

## 3. 얼굴 추적

| # | 내용 | 구분 | 근거 |
|---|---|---|---|
| 3.1 | ARKit 얼굴 추적(AR Foundation `ARFaceManager`, 전면 카메라). | 확정 | 준비 문서 §1 |
| 3.2 | **ARKit 얼굴 추적은 RGB 전면 카메라로 쓰고, TrueDepth(적외선 깊이 카메라)만 쓰지 않는다**(SE2에 없음, 깊이 값 없음. A12 이상이면 RGB만으로 ARKit 얼굴 추적 지원). 블렌드셰이프·시선은 같은 API로 나오지만 정확도가 낮을 수 있다(어두운 조명, 볼 부풀림·혀 같은 미세 표정). 방송 조명에서의 품질은 실기기에서 확인한다(plan_review 사용자 할 일). | 확정 | 사용자 결정 2026-11-22 (기기 사양) |
| 3.3 | 보낼 데이터: **블렌드셰이프 52개 + 머리 회전(쿼터니언)·위치**. 머리 자세는 `ARFace` Transform을 카메라 기준으로 바꿔 보낸다(VishasBody의 얼굴 회전 인식이 부정확해서 이 앱이 맡음). 시선은 블렌드셰이프 `eyeLook*` 8개로 보내고 눈 Transform은 보내지 않는다. 캐릭터 모델은 아직 없고 이 구성에 맞춰 만든다(눈을 본으로 움직이려면 받는 쪽에서 `eyeLook*` 값을 회전으로 바꾼다). | 확정 | 사용자 결정 2026-11-21, 22, 23 |
| 3.3b | 블렌드셰이프 좌우와 머리 자세는 **ARKit 값 그대로(거울 기준)** 보낸다. 앱에서 좌우를 뒤집지 않으며, 본인 기준으로 쓸지는 받는 쪽이 정한다. 측정값과 변환 방법은 프로토콜 §4a·§5a. 정면은 단위 회전. 위치 x 부호와 z가 거리(m)인지는 실기기 확인(plan_review 사용자 할 일) | 확정 (위치는 확인 필요) | 실기기 2026-11-23·24, GitHub issue #1, 사용자 결정 2026-11-24 |
| 3.3a | 표정은 정점 좌표가 아니라 **ARKit 블렌드셰이프(0∼1)**로 보낸다. 혀는 `tongueOut` 1개(내민 정도만), 시선은 `eyeLook{Up,Down,In,Out}` 좌우 8개(눈 Transform `ARFace.leftEye`·`rightEye`·`fixationPoint`는 보내지 않음, 3.3). | 확정 | 2026-11-18 논의, 사용자 결정 2026-11-22 |
| 3.3c | 머리 회전·위치는 **선택한 화면 방향(4.4a)의 아래 변 기준**으로 보낸다. 화면 위쪽이 y+이고, 정면은 단위 회전, 축 부호는 프로토콜 §5a 표와 같다. 폰을 세로·가로 어느 방향으로 두어도 받는 쪽 값의 의미는 같다(프로토콜 판 유지). AR 카메라 Transform이 화면 방향을 이미 반영하면 보정하지 않고, 반영하지 않으면 화면 방향에 맞춰 카메라 시선 축(z) 기준 ±90° 보정을 회전·위치에 곱한다. 보정은 트래킹 계층(`FaceTracker`)에서 한다. 판정(실기기): 가로에서 정면을 보면 단위 회전 근처, 고개를 들면 x+, 왼쪽으로 돌리면 y+. | 확정(대화) | 사용자 결정 2026-11-30 |
| 3.4 | 프레임레이트 목표 **60 FPS** (`Application.targetFrameRate = 60`, Unity iOS 기본 30). 짧은 실행에서는 60 유지(2026-11-23). 장시간 유지되는지 실측하고(plan_review 사용자 할 일), 발열로 안 되면 30으로 낮춘다. | 확정(목표) / 확인 필요(유지) | 사용자 결정 2026-11-22 |
| 3.5 | 블렌드셰이프 순서는 ARKit 이름 → 인덱스 고정 표로 정한다. | 확정 | 준비 문서 §3 |
| 3.6 | 얼굴 일부가 가려지거나 옆으로 돌아도 ARKit은 52개 값을 **모두** 준다(안 보이는 쪽은 추정 값, 항목별 신뢰도 없음). 추적이 끊기면 flags로 알리고 마지막 값을 보낸다(프로토콜 §5). 끊기는 각도는 실기기 확인(plan_review 사용자 할 일). | AI 제안 | ARKit 동작, 2026-11-21 논의 |
| 3.7 | **폰 기울기(수평)**: AR 카메라 자세와 중력 방향(AR 월드 y축)으로, 선택한 화면 방향 기준 좌우 기울기(roll, 시계 방향 +)와 앞뒤 기울기(pitch, 화면 위쪽이 뒤로 젖혀지면 +)를 구한다. 화면을 수직으로 세우고 아래 변이 수평이면 둘 다 0°. 단위 °, 소수 1자리, 0.1초마다 갱신. 둘 다 ±1° 안이면 초록, 아니면 흰색. 화면 표시만 하고 송신하지 않으며, 이 값으로 회전을 자동 보정하지 않는다(기준 자세 보정은 받는 쪽). | 확정(대화) | 사용자 결정 2026-11-30 |

## 4. 화면·동작

| # | 내용 | 구분 | 근거 |
|---|---|---|---|
| 4.1 | 카메라 영상은 화면에 표시하지 않는다(방송 사고 방지). 현재 씬은 `AR Camera Background` 없이 구성. | 해석 | 준비 문서 §0 "기본", §2에서 최종 확인 예정 |
| 4.2 | 화면 구성(검은 배경, 카메라 영상 없음 4.1). 위치는 선택한 화면 방향 기준이다. 왼쪽 위: **기어 버튼**(설정 패널 열기·닫기)과 **자세 버튼**(머리 자세 숫자 열기·닫기, 4.2a). 위 가운데: **수평 표시**(3.7, 항상 표시). 오른쪽 위: **FPS**(0.5초 평균)와 추적 상태 `Tracking`/`Lost`(항상 표시). 가운데: 코끝·축(4.2c). 아래: 블렌드셰이프 목록(4.2b). 화면 글자는 영어. 배치는 써 보며 옮길 수 있다. 레이아웃은 Unity 에디터에서 확인한다(에디터에서는 얼굴 값이 0이고 코끝·축이 나오지 않음). | 확정(대화) | 사용자 결정 2026-11-30 |
| 4.2b | 블렌드셰이프 목록: 그룹 하나씩 보여 준다. 맨 아래 `[◁] 그룹명 [▷]` 바, ▷는 Eye → Brow → Mouth1 → Mouth2 → Etc → Eye로 돌고 ◁는 반대로 돈다. 시작 그룹은 Eye(저장하지 않음). 각 줄은 이름과 값(소수 2자리), 0.1초마다 갱신. 열 배치는 아래 "블렌드셰이프 그룹" 표. 세로 화면: 바 위에 2열. 가로 화면: 왼쪽 열은 왼쪽 아래, 오른쪽 열은 오른쪽 아래. 목록은 바닥 기준이라 항목 수만큼 위로 늘고 준다. | 확정(대화) | 사용자 결정 2026-11-30 |
| 4.2c | 코끝 점과 xyz 축: 얼굴 메시에서 얼굴 앞쪽(카메라 쪽)으로 가장 튀어나온 정점을 코끝으로 본다(정점 배치가 고정이라 처음 찾은 인덱스를 계속 쓴다). 코끝에 점을 찍고, 얼굴 회전 방향으로 x 빨강·y 초록·z 파랑 선(각 5cm)을 3D로 그린다. 항상 표시하고 추적이 끊기면(`Lost`) 숨긴다. 축은 보내는 회전(프로토콜 §5a)을 그대로 그린다: 정면 = 단위 회전이라 z+(파랑)는 카메라에서 멀어지는 쪽, 즉 뒤통수 쪽이고 앞(코 방향)은 그 반대다. 화면에서 z는 오른쪽 위로 비스듬히 그린다. 앞 방향 선은 따로 그리지 않는다(축을 바꾸면 Vishamos 쪽도 바꿔야 함, 사용자 2026-11-30). 실기기 확인(2026-11-30): 정면에서 파랑 = 뒤통수, 초록 = 정수리, 빨강 = 화면에서 보는 사람의 왼쪽 귀 쪽. | 확정(대화, 실기기) | 사용자 결정·실기기 확인 2026-11-30 |
| 4.2a | 설정 패널(기어 버튼): 서버 IP·포트 입력과 Connect, 연결 상태·에러 코드, 화면 방향 선택(4.4a). 머리 자세 숫자(자세 버튼): 회전(오일러 °)·위치(지금 HUD의 머리 자세 줄). 둘 다 **기본 닫힘**이고 열림 상태는 저장하지 않는다. 저장된 서버 IP가 없으면 설정 패널을 연 채 시작한다. 방송 중 iPhone 화면은 방송 카메라에 잡히지 않는다. | 확정(대화) / 해석(IP 없을 때 열림) | 사용자 결정 2026-11-30 |
| 4.3 | 백그라운드 동작 불가 → 화면을 켜 둔 채 사용, 자동 잠금 끔(`isIdleTimerDisabled`) | 확정 | 준비 문서 §2 |
| 4.4 | 장시간 방송 시 발열 대책(충전기 종류, FPS 낮추기). Mac USB 전원은 부족할 수 있어 방송 중에는 벽 충전기를 쓴다. | 확인 필요 | 준비 문서 §2 |
| 4.4a | 화면 방향: 설정 패널(4.2a)에서 **세로 / 가로-왼쪽 / 가로-오른쪽** 중 하나를 골라 고정한다(Unity `ScreenOrientation.Portrait`·`LandscapeLeft`·`LandscapeRight`). 자동 회전은 쓰지 않는다(방송 중 폰이 기울어 기준 축이 90° 바뀌지 않게). 고르면 재시작 없이 바로 적용하고 `PlayerPrefs` 키 `Face.Orientation`에 저장한다. 기본은 세로. 회전·위치 보정은 3.3c. | 확정(대화) | 사용자 결정 2026-11-21, 2026-11-30 (마이크 배치로 가로 사용) |
| 4.5 | 서버 IP·포트는 앱 화면(UI)에서 입력해 저장한다(하드코딩 금지). iOS 기기에서 파일·설정으로 넣는 방식은 쓰지 않는다. 저장은 `PlayerPrefs`(iOS에서 UserDefaults) 키 `Synapse.Host`/`Synapse.Port`. | 확정 | CLAUDE.md 비밀 값 취급, 사용자 결정 2026-11-23 |
| 4.6 | 연결이 끊기면 자동 재접속하고 **다시 등록**한다. | 확정 | Synapse 프로토콜 §7 |
| 4.6a | 현재 연결 동작: 접속 직후 등록을 보내고, **접속 시작∼`client.registered` 10초**를 넘으면 포기한다. 끊기거나 포기하면 **3초 뒤** 재접속. Connect 버튼·앱 복귀 때는 대기 없이 바로 재접속. iOS에서 `ConnectAsync`·`ReceiveAsync`가 취소를 무시하고 멈출 수 있어(2026-11-23 첫 접속 멈춤 버그) 연결 작업을 직접 기다리지 않고 포기 신호와 경쟁시키며, 버려진 연결은 세대 번호로 상태를 못 바꾼다. 서버 에러를 받아도 연결을 유지한 채 10초 제한까지 기다린다. | 확정(구현) | B2 버그 수정 2026-11-24 (a9e6035) |
| 4.6b | Synapse §3a 공통 연결 동작(권장)과 다른 점: ① §3a는 "접속 후 5초 안에 등록 전송, 전송 후 10초 안에 답장", 4.6a는 접속 시간까지 포함해 10초 ② §3a는 주소 형식 오류·404(없는 시그니처)면 재시도를 멈추고 오류 표시를 권장, 4.6a는 계속 재시도 ③ §3a는 5초·10초·3초를 앱 로컬 설정에 두고 컨트롤러가 바꿀 수 있게 함(4.7), 4.6a는 코드 상수. 맞출지 정해야 한다. | 확인 필요 | Synapse 프로토콜 §3a, plan_review 보류 |
| 4.7 | 컨트롤러(41) ↔ 기기 설정·로그(`config.get`·`config.set`·`log`). 모든 기기가 같은 `type` 이름을 쓰고, `data` 키는 기기마다 정한다. 이 앱은 지금 받지도 보내지도 않는다(모르는 `type`은 무시). 지원할지, 지원하면 어떤 설정 키(4.6b ③의 시간 값, 서버 주소 등)와 어떤 로그를 보낼지 정해야 한다. 비밀 값은 넣지 않는다(41은 LAN의 누구나 등록 가능). | 보류 | Synapse 프로토콜 §5b, plan_review 보류 |
| 4.8 | 얼굴 추적 정지·재개. 정지는 **AR 세션 정지**(카메라·얼굴 추적을 멈춰 발열·배터리를 줄임. 송신도 자연히 멈춤, 화면은 `Paused` 표시). 정지 기능은 끄는 방법과 분리해 여러 방법이 붙을 수 있게 한다. 첫 방법은 컨트롤러(41) 명령(`config.set`, 4.7과 함께 설정 키를 정함). 기기에서 끌 때는 앱을 종료한다(화면 정지 버튼은 두지 않음, 사용자 2026-11-30). 후보: 서버 미등록이 일정 시간 이어지면 자동 정지. 주의: 컨트롤러 명령은 서버에 연결돼 있어야 받으므로 미연결 상태의 낭비는 막지 못하고, 41은 LAN의 누구나 등록할 수 있다. 앱 시작 때 상태(추적 켜짐 기본)와 재개 방법을 정해야 한다. | 확인 필요 | 사용자 결정 2026-11-30, plan_review |

**블렌드셰이프 그룹** (4.2b. 왼쪽 열은 이름이 `…Left`인 항목, 오른쪽 열은 `…Right`인 항목 중심. 위에서 아래 순서)

| 그룹 | 왼쪽 열 | 오른쪽 열 |
|---|---|---|
| `Eye` | eyeBlinkLeft, eyeLookDownLeft, eyeLookInLeft, eyeLookOutLeft, eyeLookUpLeft, eyeSquintLeft, eyeWideLeft | eyeBlinkRight, eyeLookDownRight, eyeLookInRight, eyeLookOutRight, eyeLookUpRight, eyeSquintRight, eyeWideRight |
| `Brow` | browDownLeft, browOuterUpLeft, browInnerUp | browDownRight, browOuterUpRight |
| `Mouth1` | mouthSmileLeft, mouthFrownLeft, mouthDimpleLeft, mouthStretchLeft, mouthPressLeft, mouthLowerDownLeft, mouthUpperUpLeft, mouthLeft | mouthSmileRight, mouthFrownRight, mouthDimpleRight, mouthStretchRight, mouthPressRight, mouthLowerDownRight, mouthUpperUpRight, mouthRight |
| `Mouth2` | mouthClose, mouthFunnel, mouthPucker, mouthRollLower | mouthRollUpper, mouthShrugLower, mouthShrugUpper |
| `Etc` | jawLeft, jawOpen, jawForward, cheekSquintLeft, noseSneerLeft | jawRight, cheekPuff, cheekSquintRight, noseSneerRight, tongueOut |

## 5. 통신

**헤더·등록 규격은 VishaSynapse가 기준**이고, 이 앱은 그 안의 데이터 부분만 정한다. 데이터 부분은 이 저장소의 **`docs/protocol/README.md`**(얼굴 데이터 프로토콜)에 두고, Vishamos는 그 문서를 보고 수신부를 만든다.

| # | 내용 | 구분 | 근거 |
|---|---|---|---|
| 5.1 | 전송: WebSocket(`ws://<서버 LAN IP>:<포트>`, 기본 4000) 하나로 등록·데이터. 인증 없음. | 확정 | Synapse 프로토콜 §1 |
| 5.2 | 명령(등록 등)은 JSON, 실시간 데이터는 바이너리 | 확정 | Synapse 프로토콜 §4 |
| 5.3 | 바이너리 헤더는 `[to, from]` 각 1바이트. **`from`은 앱이 22를 넣는다**(서버는 바꾸지 않음). 등록과 다르면 서버가 에러 없이 끊는다(1008 `from_mismatch`). | 확정 | Synapse 프로토콜 §4.2 |
| 5.4 | 데이터 부분 배치·종류 번호(`0x16`)·블렌드셰이프 순서는 얼굴 데이터 프로토콜(`docs/protocol/README.md`)이 기준이다. float32 그대로 보내고 1바이트 압축은 하지 않는다(60Hz × 250바이트 ≈ 15KB/s로 충분히 작음). | 확정 | 사용자 결정 2026-11-22 (전송 기준은 이 저장소에서 정함) |
| 5.5 | 숫자는 float32, 리틀 엔디언 | 확정 | Synapse 프로토콜 §4.2 |
| 5.6 | 목적지: **11**(Vishamos. 방송용·테스트용 모두 11). | 확정 | Synapse 프로토콜 §2 |
| 5.7 | 등록: 접속 직후 앱이 먼저 JSON `{"to":0,"from":22,"type":"client.register","data":""}`를 보낸다. **30초 안에** 안 보내면 끊긴다(1008). 응답 `client.registered`를 받은 뒤부터 바이너리를 보낸다. JSON 키는 소문자. | 확정 | Synapse 프로토콜 §3, §4.1 |
| 5.7a | 연결 유지: 서버가 30초마다 ping, 약 3분간 pong이 없으면 끊는다. `ClientWebSocket`은 **`ReceiveAsync` 대기 중일 때만** pong을 자동으로 보내므로 수신 루프를 항상 돌린다. | 확정(규격) / AI 제안(구현) | Synapse 프로토콜 §7 |
| 5.7b | 서버 에러는 JSON `type: "error"`, `data: {code, message}`. 바이너리 문제에는 에러가 오지 않는다. 앱은 에러 코드만 표시한다. | 확정 | Synapse 프로토콜 §5, §6 |
| 5.8 | 메시지 크기·빈도: 250바이트 고정 × 최대 60회/초. 서버 한도 64KB, Vishamos 수신 버퍼 1KB 이하. 메시지별 크기는 서버 문서가 아니라 보내는 쪽(이 앱의 프로토콜 문서)이 정한다. | 확정 | Synapse 프로토콜 §4, §8 (2026-11-25 main: 용량 표 삭제) |
| 5.8a | 송신 구현: .NET 내장 `ClientWebSocket`을 쓴다(추가 라이브러리 없음). Android `SocketClient.cs`는 재사용하지 않고 다시 짠다 — 송신을 겹쳐 호출(60Hz에서 예외), `Aborted` 시 재접속 안 함, 매 송신 로그, IP 하드코딩, 추적·송신 혼재. 송신은 최신값 한 칸 + 단일 송신 루프로 한다. iOS 추가: **로컬 네트워크 권한**(거부하면 모든 접속 실패, `NSLocalNetworkUsageDescription`을 빌드 후처리로 `Info.plist`에 넣음), 앱 복귀 시 재접속. `ws://`는 ATS 대상이 아니다. | AI 제안 | `Vishamos/VishaFace:Assets/Scripts/SocketClient.cs` 검토 2026-11-21 |

### 5.9 데이터 부분 배치
`docs/protocol/README.md` §2로 옮겼다(v1: 헤더 2 + type·version·flags·reserved·seq·timeMs 12 + 블렌드셰이프 208 + 머리 회전 16 + 위치 12 = 250바이트).

## 6. 단계

| # | 내용 | 구분 | 근거 |
|---|---|---|---|
| 6.1 | 1단계: ARKit 얼굴 추적 + 화면에 수치만 표시 (송신 없음) | 확정 | 준비 문서 §4-3 |
| 6.2 | 2단계: 송신 계층. 데이터 형식은 프로토콜 v1로 정해졌다. | 확정 | 준비 문서 §4-4 |

## 7. 결정 필요 질문

열린 질문은 plan_review "보류"에 있다(4.6b Synapse §3a 맞추기, 4.7 컨트롤러 설정·로그). 해결된 질문은 위 표에 반영하고 지웠다(Q1 개발 방식, Q2 TrueDepth 미사용, Q3 FPS 60, Q4 종류 번호 `0x16`·프로토콜 문서화, Q5 기존 iOS 코드 없음, Q6 Xcode 프로젝트, Q7 설치 경로, Q8 시선은 블렌드셰이프로만, 프로토콜 경계값은 프로토콜 §5·§5a와 issue #5: 블렌드셰이프는 자르지 않음, 회전은 w ≥ 0).

## 구현 현황

메인 스레드가 갱신한다. 남은 실기기 확인은 plan_review "사용자 할 일"에 있다.

| 항목 | 상태 | 커밋 |
|---|---|---|
| §2.7 빌드 자동화 (`tools/build_ios.sh`, `Build_iOS.command`) | 유선 설치까지 확인(2026-11-21). 4단계를 ideviceinstaller 설치로 변경, Mac에서 설치까지 확인(2026-11-30, 이전보다 빠름). 무선 설치 실패, 더블클릭 실행 확인 남음 | 83fef13, 0f4c570, ff11f41 |
| §3 얼굴 추적 (`FaceTracker`, `DebugHud`: 검은 배경, 머리 자세 3줄 + 블렌드셰이프 52개, 0.1초마다 갱신, 화면 글자는 영어) | 확인됨(2026-11-23·24): 블렌드셰이프 움직임, 회전 각도, 정면 = 단위 회전, 축 부호, 좌우 거울 기준. 남음: 위치 x 부호·z 단위, 끊기는 각도, 방송 조명 품질 | 96ff1a7 |
| §3.4 60 FPS (`AppBootstrap`, HUD에 FPS 0.5초 평균·Tracking/Lost) | 짧은 실행에서 60 유지 확인(2026-11-23). 남음: 장시간·발열 | 1d5faed |
| §4.5 설정 화면 (`ServerSettingsPanel`: 맨 위 IP·포트 입력과 Connect, 아래 상태·에러 코드, UI는 코드로 생성) | IP 입력·재시작 후 저장 유지 확인(2026-11-23). 남음: Connect로 재접속 | effb75f |
| §4.6∼4.6a, §5.7∼5.8a 송신 계층 (`Socket`) | 로컬 네트워크 권한 창, 재시작 후 `Registered` 확인(2026-11-23). 첫 접속 멈춤 버그 수정(4.6a). 남음: 수정 후 실기기 3단계 확인 | 9b14577, 0da0caa, a9e6035 |
| §5.3∼5.5 패킷 (`FacePacket`, `FacePacketSender`) | EditMode 테스트 22개 통과(프로토콜 문서만으로 작성. 2026-11-30 회전 w ≥ 0 고정 추가). 남음: 서버 경유 250바이트·seq 증가·w ≥ 0 확인 | 7bf80c9, 7fa831c, 071bd7f |
| §4.4a 화면 방향, §3.3c 방향 보정, §3.7 폰 기울기 (`ScreenOrientationSetting`: `Set`·`Current`·`Changed`, `PlayerPrefs` `Face.Orientation`, 기본 세로. `FaceTracker`: 카메라 z축 ±90° 보정, `TiltRollDeg`·`TiltPitchDeg`) | 배치 컴파일 통과(2026-11-30). 가정: AR 카메라가 화면 방향을 반영하지 않음(`CameraReflectsScreenOrientation = false`), 가로-왼쪽 Rz(+90°)·가로-오른쪽 Rz(-90°), 기울기 roll = atan2(-gx, gy)·pitch = asin(gz). 방향 선택 UI·기울기 표시는 UI-1·UI-3. 남음: 실기기 확인 | d98138a |
| §4.2∼4.2c 화면 개편 (`DebugHud` 재작성, `ServerSettingsPanel`에 토글·방향 버튼, `UiKit` 앵커 배치·가로 기준 해상도 1334×750, `FaceTracker.NoseTipLocal`) | 배치 컴파일 통과(2026-11-30). 정한 기본값: 버튼 라벨 ASCII(`Set`·`Pose`·`<`·`>`), 버튼 100×70, 수평 표시 `Roll`·`Pitch` 두 줄, 그룹 시작 Eye(저장 안 함), 코끝 = 정점 z 평균에서 가장 먼 정점, 축 5cm·2400px/m·비스듬한 투영 0.35. 알려진 점: 설정 패널과 자세 숫자를 같이 열면 자세 숫자가 가려짐(써 보며 조정). 실기기에서 UI 기능 구성 확인됨(2026-11-30). 버튼 라벨은 ASCII로 확정(사용자 2026-11-30, 기호로 바꾸지 않음) | c51437b |
