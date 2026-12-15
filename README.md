# 연구실 탈출 (VR 방탈출)

Unity 6 와 XR Interaction Toolkit 3.7 로 만든 3단계 VR 방탈출 컨텐츠입니다.
정전된 연구실에서 전원을 복구하고, 색 잠금장치를 풀고, 어두운 방에서 손전등으로 숨겨진 비밀번호를 찾아 제한 시간(10분) 안에 탈출합니다.

- 엔진: Unity 6000.3.9f1 (URP)
- XR: XR Plug-in Management, OpenXR 1.16.1 (Oculus Touch / Meta Quest Touch Plus 컨트롤러 프로필), XR Interaction Toolkit 3.7.0 + Starter Assets
- 기기: Meta Quest 3S + 메타 호라이즌 링크
- 씬: `Assets/LabEscape/Scenes/LabEscape.unity`

## 진행

| 단계 | 플레이어가 하는 일 | 상호작용 | 이벤트 → 반응 |
|---|---|---|---|
| 시작 | 시작 패널에서 이동 방식을 고르고 **시작** 누르기 | 레이로 UI 조작 | 버튼 onClick → `GameManager.StartGame` |
| 1. 전원 복구 | 배터리 2개를 찾아 배전함 소켓에 꽂기 (회색 방전 배터리는 함정) | 잡기 + 소켓 | 소켓 `selectEntered/Exited` → `BatterySocketPuzzle` (맞으면 초록, 틀리면 노랑 램프 + 실수) |
| 2. 색 잠금장치 | 벽 보드의 색 순서를 **오른쪽부터** 읽어 버튼 4개 누르기 (매번 무작위) | 누르기 (XRPokeFilter) | `selectEntered` → `PokeButton` → `ButtonSequencePuzzle` (틀리면 처음부터 + 실수) |
| 3. 어두운 방 | 손전등을 잡고 트리거로 켜서 왼쪽 벽의 숨겨진 4자리 비밀번호(매번 무작위)를 찾아 키패드에 입력 | 잡기 + 사용(Activate), 레이 UI | `activated` → `Flashlight` → `HiddenMessage`, 키패드 → `KeypadPuzzle` |
| 결과 | 걸린 시간, 힌트, 실수, 점수, 등급 확인 후 **다시 하기** | 레이 UI | `GameManager.Restart` |

- 단계를 풀 때마다 `ZoneUnlocker` 가 문을 열고, 다음 구역의 **순간이동 바닥(TeleportationArea)을 켜고**, 조명을 켭니다. 잠긴 구역으로는 순간이동할 수 없습니다.
- 하이라이트(Hover): 잡을 수 있는 물건과 버튼은 `HoverHighlighter` 로 빛나고 컨트롤러가 약하게 진동합니다.
- 점수: 1000 + 단계당 300 − 걸린 초 − 힌트 100 − 실수 30. 시간이 다 되면 실패합니다.
- 등급: 1600 이상 최우수, 1350 이상 우수, 1000 이상 보통, 그 아래는 노력 필요.

## 조작

- 그립: 잡기 / 트리거: 손전등 켜기, UI 누르기
- 왼쪽 스틱: 순간이동 (시작 패널에서 연속 이동으로 바꿀 수 있음)
- 오른쪽 스틱: 스냅 회전 (부드러운 회전으로 바꿀 수 있음), 앞으로 밀면 순간이동
- 왼손 손목 HUD: 현재 단계, 목표, 남은 시간, 점수, 힌트 버튼

## 헤드셋 없이 테스트하기 (키보드 시뮬레이터)

1. `Edit > Project Settings > XR Interaction Toolkit` 에서 **Use XR Interaction Simulator in scenes** 를 켭니다.
2. 마우스 오른쪽 버튼을 누른 채 마우스로 조준, WASD 로 이동합니다.
3. **G** 그립(잡기), **T** 트리거(UI 누르기, 손전등), **시프트를 누른 채** 누르면 왼손입니다.
4. 헤드셋으로 테스트하기 전에는 이 설정을 **반드시 다시 끕니다.** 켜 두면 가짜 컨트롤러가 실제 컨트롤러 입력을 가로챕니다.

## 스크립트 구조 (`Assets/LabEscape/Scripts`)

```
Core/        GameManager (진행 상태, 단계 순서), ScoreTimer (시간, 점수, 등급), GameState
Puzzles/     PuzzleBase (공통: 시작 / 해결 / 실수 이벤트)
             BatterySocketPuzzle, ButtonSequencePuzzle, KeypadPuzzle
Interaction/ PokeButton, Flashlight, HiddenMessage, HoverHighlighter, KeyItem, ItemRespawner, XRHaptics
Environment/ DoorController, ZoneUnlocker
Locomotion/  LocomotionSettings (순간이동 ↔ 연속 이동, 스냅 ↔ 부드러운 회전, 설정 저장)
UI/          UIPanelSwitcher, StartPanel, HudPanel, ResultPanel, KeypadPanel, XRStatusNotice
Feedback/    SfxPlayer (코드로 만든 효과음), RendererTint
```

- 퍼즐은 GameManager 를 모르고 이벤트만 보냅니다. GameManager 는 `stages` 목록 순서대로 퍼즐을 엽니다.
- 오브젝트 사이의 참조는 모두 `[SerializeField]` 로 인스펙터에서 연결했고, `Find` 로 찾지 않습니다. 비어 있으면 `Awake` 에서 오류를 남깁니다.
- 프리팹: `Battery`, `DeadBattery` (Battery 의 프리팹 변형), `ColorButton`, `Flashlight`

## 한글 폰트

게임 안의 모든 글자는 한글입니다. `Assets/LabEscape/Fonts/MalgunGothic SDF.asset` 은 Windows 의 맑은 고딕을 **운영체제 폰트로 참조**(TextMesh Pro `DynamicOS` 모드)하는 폰트 에셋입니다. 폰트 파일(.ttf)은 프로젝트에 넣지 않았고, Windows PC(메타 호라이즌 링크)에서 실행하면 필요한 글자를 그때그때 만들어 씁니다.

## 외부 에셋

외부 에셋은 사용하지 않았습니다. 사용할 경우 `Assets/ThirdParty/` 에 두며, 이 폴더는 `.gitignore` 로 저장소에서 제외됩니다.
`Assets/Samples` (XRI Starter Assets) 와 `Assets/TextMesh Pro` (Unity 기본 리소스) 는 포함합니다.
