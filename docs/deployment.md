# WebGL 배포

[프로젝트 README](../Readme.md)

[WebGL 배포 워크플로](../.github/workflows/workflow.yml)는 `deploy` 브랜치에 푸시하거나 Actions에서 `deploy`를 선택해 수동 실행합니다. Unity 빌드를 한 번 생성한 뒤 itch.io의 `webgl` 채널에 업로드하고, 같은 빌드 파일을 GitHub Pages에 게시합니다.

## itch.io

워크플로는 `Easy-H/unity-webgl-itch@v0.0.1`에 프로젝트 경로 `Happy Planet`, 빌드 경로 `webgl-output`, 빌드 이름 `WebGL`을 전달합니다. 빌드에 필요한 로컬 Unity 패키지는 `Happy Planet/GooglePackages/`에 포함돼 있습니다.

GitHub 저장소의 **Settings → Secrets and variables → Actions**에서 다음 값을 구성합니다.

| 종류 | 이름 | 값 |
| --- | --- | --- |
| Secret | `UNITY_LICENSE` | Unity 라이선스 파일(`.ulf`) 내용 |
| Secret | `UNITY_EMAIL` | Unity 계정 이메일 |
| Secret | `UNITY_PASSWORD` | Unity 계정 비밀번호 |
| Secret | `BUTLER_API_KEY` | itch.io Butler API 키 |
| Variable | `ITCH_USER` | itch.io 사용자명 |
| Variable | `ITCH_GAME` | itch.io 프로젝트 슬러그 |

첫 업로드 후 itch.io 프로젝트의 **Kind of project**를 **HTML**로 설정하고, **Uploads**의 `webgl` 채널 파일에서 **This file will be played in the browser**를 선택합니다. 기존에 직접 올린 ZIP은 숨김 처리할 수 있습니다. **Embed in page**를 사용하면 뷰포트 너비와 높이를 지정하거나 **Click to launch in fullscreen**을 선택합니다.

## GitHub Pages

저장소의 **Settings → Pages**에서 게시 소스로 **GitHub Actions**를 선택합니다. **Settings → Environments → github-pages**에 브랜치 제한이 설정돼 있으면 `deploy` 브랜치에 배포를 허용합니다.

itch.io 업로드가 성공하면 같은 실행의 `webgl-output/WebGL/`을 Pages 아티팩트로 올립니다. 로컬에서 확인용 빌드가 필요하면 Unity에 WebGL Build Support를 설치하고 **File → Build Profiles**에서 Web 플랫폼을 선택합니다. 출력 폴더의 `index.html`과 `Build/`를 함께 확인합니다.

## Firebase가 포함된 WebGL 빌드

[프로젝트 설정](../Happy%20Planet/ProjectSettings/ProjectSettings.asset)은 `PROJECT:Firebase` 템플릿을 사용합니다. [템플릿](../Happy%20Planet/Assets/WebGLTemplates/Firebase/index.html)이 브라우저 Firebase SDK를 불러오고, 게임은 `Assets/Resources/FirebaseConfig.json`을 읽어 WebGL 브리지에서 Firebase를 초기화합니다. 배포 환경이나 Firebase 프로젝트를 변경했다면 빌드 전에 템플릿과 설정 파일의 연결 대상을 확인합니다.

## 배포 후 검증

1. GitHub Actions에서 배포 실행이 성공했는지 확인하고 대상 페이지를 브라우저에서 엽니다.
2. 타이틀이 표시되면 비로그인 상태로 행성에 입장합니다. 유닛을 배치한 뒤 페이지를 새로고침하고 같은 행성에서 상태를 다시 불러옵니다.
3. 클라우드 기능을 배포한 경우 테스트 계정으로 로그인합니다. 유닛을 배치한 후 페이지를 다시 열어 클라우드 메타데이터와 유닛 로그가 복원되는지 확인합니다.
4. 로딩에 실패하면 브라우저의 Console과 Network에서 Unity 로더, `Build/` 파일, Firebase SDK 요청 중 어떤 요청이 실패했는지 확인합니다. Pages의 게임 버전이 오래됐으면 Actions에서 마지막으로 성공한 `Deploy WebGL to GitHub Pages` 작업과 해당 커밋을 확인합니다.
