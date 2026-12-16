# Happy Planet

Happy Planet은 행성을 돌려 시간을 앞뒤로 움직이며 행성을 키우고 꾸미는 Unity 게임입니다. 상점에서 유닛을 구매해 원하는 위치에 배치하고, 유닛이 생산하는 돈과 에너지로 행성을 발전시킵니다.

[itch.io에서 플레이](https://easy-h.itch.io/happy-planet)

## 빠른 시작

1. Unity Hub에서 Unity `6000.3.11f1`을 설치합니다. 브라우저용 빌드도 만들려면 WebGL Build Support 모듈을 추가합니다.
2. Unity Hub에서 저장소 안의 `Happy Planet/` 폴더를 프로젝트로 엽니다.
3. 패키지와 에셋 가져오기가 끝나면 `Assets/Scene/Play.unity`를 열고 Play를 누릅니다.

## 프로젝트 문서

| 문서 | 내용 |
| --- | --- |
| [개발 가이드](docs/development.md) | Unity 환경, 콘텐츠 편집, 로컬 플레이 검증 |
| [게임 및 저장 구조](docs/architecture.md) | 시간 역행, 유닛 생산, 로컬 및 Firebase 저장 |
| [WebGL 배포](docs/deployment.md) | itch.io와 GitHub Pages 배포, 배포 후 검증 |

## 주요 기능과 계획

- 행성 회전에 따른 시간 이동, 낮과 밤 변화, 재화 생산과 회수
- 상점 구매, 유닛 배치 및 업그레이드
- 로컬 JSON 저장, Firebase 인증과 클라우드 저장, 한국어 및 영어 UI
- [ ] 미션

## 라이선스 및 연락

프로젝트 라이선스는 [MIT](LICENSE)입니다. 문의는 skysea001010@gmail.com으로 보내주세요.

## 참고 자료

- [Unity Post-processing](https://docs.unity3d.com/Manual/PostProcessingOverview.html)
- [Unity Outline Shader](https://roystan.net/articles/outline-shader/)
- [Newtonsoft.Json 라이브러리 추가](https://gofogo.tistory.com/64)
- [GitHub Actions로 Unity 빌드](https://velog.io/@bnm000215/유니티-자동화-빌드-Git-Action)
- [GitHub Actions로 itch.io 배포](https://blog.erikhorton.com/2024/03/31/deploy-bevy-to-android-and-wasm.html)
