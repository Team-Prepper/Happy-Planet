# 개발 가이드

[프로젝트 README](../Readme.md)

## 개발 환경

- Unity Hub에서 프로젝트 폴더 `Happy Planet/`를 열고, [ProjectVersion.txt](../Happy%20Planet/ProjectSettings/ProjectVersion.txt)에 기록된 `6000.3.11f1`을 사용합니다.
- [패키지 매니페스트](../Happy%20Planet/Packages/manifest.json)는 저장소에 포함된 `Happy Planet/GooglePackages/*.tgz`를 참조합니다. Firebase App·Auth·Realtime Database·Firestore는 `13.6.0`, External Dependency Manager는 `1.2.186`입니다. 패키지 해석 오류가 나면 먼저 tarball 파일과 매니페스트의 경로가 일치하는지 확인합니다.
- [Play.unity](../Happy%20Planet/Assets/Scene/Play.unity)를 열어 실행합니다. 이 씬이 [빌드 설정](../Happy%20Planet/ProjectSettings/EditorBuildSettings.asset)의 유일한 활성 씬입니다. `Legacy.unity`와 `FirestoreTest.unity`는 프로젝트에 포함돼 있습니다.
- Unity 에셋을 추가하거나 이동할 때 연결된 `.meta` 파일도 함께 반영합니다. Unity 안에서 이동하면 씬과 프리팹의 참조에 쓰이는 GUID를 유지할 수 있습니다.

## 콘텐츠 편집

아래 경로는 `Happy Planet/Assets/` 기준입니다.

| 변경할 내용 | 편집 위치 |
| --- | --- |
| 행성 프리팹과 카메라 설정 | `Resources/Data/Field/`, 행성 키 매핑은 `Resources/Json/FieldInfor.json` |
| 유닛 설정, 레벨별 생산량과 비용 | `Resources/Data/Unit/`, 유닛 코드 매핑은 `Resources/Json/UnitInfor.json` |
| 행성별 상점 목록 | `Resources/Json/ShopInfor.json` |
| UI 프리팹과 등록 키 | `Resources/Prefabs/GUI/`, `Resources/Json/GUIInfor.json` |
| 한국어·영어 문구 | `Resources/Json/String/Kor.json`, `Resources/Json/String/Eng.json` |
| 사운드 | `Resources/Sound/`, `Resources/Json/SoundInfor.json` |

새 유닛을 추가할 때 데이터 에셋을 만들고 `UnitInfor.json`에 유닛 코드를 등록한 뒤, 해당 행성의 `ShopInfor.json` 목록에 같은 코드를 추가합니다. 저장된 생성·삭제 이벤트도 유닛 코드를 참조하므로 기존 코드를 변경할 때는 해당 저장 데이터를 함께 확인합니다.

## 변경 후 플레이 검증

| 시나리오 | 확인할 동작 |
| --- | --- |
| 비로그인 상태에서 시작 | 타이틀에서 행성으로 진입하고 상점과 배치 UI를 열 수 있습니다. |
| 시간 이동 | 행성을 앞뒤로 돌렸을 때 낮과 밤이 바뀌고, 생산 경계를 앞뒤로 통과하면 재화가 지급되고 회수됩니다. |
| 유닛 변경과 역행 | 배치·업그레이드·삭제 각각에서 조작 직전으로 되돌린 뒤 다시 진행합니다. 유닛 상태와 돈·에너지를 기록해 비교합니다. |
| 저장 후 재실행 | 같은 행성에서 시간·재화·유닛 배치를 다시 불러오는지 확인합니다. 에디터에서 비로그인 테스트를 하면 `Assets/Resources/` 아래에 JSON이 쓰이므로 변경 내역에서 테스트 데이터를 확인합니다. |
| 언어 변경 | 한국어와 영어로 바꿔 타이틀, 상점, 유닛 상세 문구가 갱신되는지 확인합니다. |

시간 역행 검증은 [게임 및 저장 구조](architecture.md#시간-역행-검증)를 참고하세요. 인증과 클라우드 저장은 [배포 후 검증](deployment.md#배포-후-검증) 절차로 브라우저에서도 확인합니다.
