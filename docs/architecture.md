# 게임 및 저장 구조

[프로젝트 README](../Readme.md)

## 플레이 진입과 시간 처리

1. `GameManager`는 시작 시 `DefaultField`를 활성 필드로 지정합니다.
2. 타이틀에서 플레이를 시작하면 `GUITitle`이 `PlaygroundField`를 만들고 `GUIFieldLoader`가 행성 메타데이터와 이벤트 로그를 순서대로 로드합니다.
3. `GUIPlanetRotate`가 카메라 회전각의 변화량을 필드 시간으로 전달합니다. `FieldData`는 시간을 `1/144` 단위로 양자화합니다.
4. `PlaygroundField.AddTime`은 역행할 때 도착 시각보다 뒤에 있는 이벤트를 최신순으로 취소하고, 앞으로 갈 때 도달한 이벤트를 과거순으로 다시 실행합니다. 각 유닛은 `LateUpdate`에서 현재 시각까지의 생산과 회수, 생존 상태를 처리합니다.

| 역할 | 코드 위치 (`Happy Planet/Assets/Scripts/` 기준) |
| --- | --- |
| 현재 필드와 주기 작업 | `HappyPlanet/GameManager.cs` |
| 행성 로딩과 회전 입력 | `HappyPlanet/Field/UI/GUIFieldLoader.cs`, `HappyPlanet/Field/GUIPlanetRotate.cs` |
| 시간과 재화, 이벤트 재생 | `HappyPlanet/Field/FieldState.cs`, `PlaygroundField.cs`, `Log/` |
| 유닛의 생산, 회수, 수명 | `HappyPlanet/Unit/Unit.cs` |
| UI, JSON 로딩, 다국어 공통 코드 | `EasyH/` |

역행 후 새 유닛 배치처럼 새 이벤트를 기록하면 `LogFile`은 현재 커서부터 유효 로그를 갱신합니다. 그 지점 뒤의 기존 이벤트는 재진행 때 실행 대상에서 제외됩니다.

## 저장 데이터

`PlaygroundField`는 시간·돈·에너지와 유닛 변경 이벤트를 별도로 저장합니다. 로드할 때는 메타데이터로 현재 상태를 만들고, 해당 시각까지의 이벤트를 적용해 유닛을 복원합니다.

| 로그인 상태 | 메타데이터 | 유닛 변경 이벤트 |
| --- | --- | --- |
| 비로그인 | `metadata/{사용자키}.json`의 행성 키별 레코드 | `users/{사용자키}/log/{행성키}.json`의 순번별 레코드 |
| 로그인 | Firebase Realtime Database의 `metadata/{사용자키}/{행성키}` | Cloud Firestore의 `users/{사용자키}/log/{행성키}` 문서에 저장된 순번별 로그 |

기본 행성의 저장 키는 `earth`이고, 비로그인 사용자 키는 `Test`입니다. 로컬 JSON의 기준 경로는 에디터의 경우 `Assets/Resources/`, 빌드에서는 `Application.persistentDataPath`입니다. 클라우드 저장 연결은 `FieldManager`에서 선택합니다. 에디터에서는 Firebase Unity SDK를 사용하고, WebGL 플레이어에서는 `.jslib` 브리지를 통해 브라우저 Firebase SDK를 호출합니다.

## 시간 역행 검증

기존 .NET 10 재현 도구에서 유닛을 삭제한 뒤 이전 시각으로 이동하면 삭제 전 생산분이 회수되지 않고, 다시 앞으로 이동하면 생산분이 중복 지급되는 사례가 확인됐습니다. `verification/time-boundaries/`의 검증 보고서에 재현 절차와 실제 값이 있습니다. 해당 검증은 원본 게임 코드를 Unity·DB 대체 구현과 함께 실행했으며, Unity 플레이 모드와 Firebase에서의 재현 여부는 별도로 확인해야 합니다.
