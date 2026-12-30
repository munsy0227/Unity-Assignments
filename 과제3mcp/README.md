# 이세계에 전생했더니 요정과 요괴들의 최종 보스가 되었습니다

**RebornBoss · 과제 3**

문성윤의 [C++ 기말 과제](https://github.com/munsy0227/26311027_MoonSeongyoon_GameCraft/tree/5e24c05880a9cc2f2a006636d5e1d8c46a3a0e79)를 Unity 6와 C#으로 옮긴 1인용 세로 스크롤 탄막 슈팅 게임입니다. 레온 애쉬포드가 숲, 호수, 신전의 수호자들을 차례로 상대합니다.

[실행 화면](Screenshots/) · [프롬프트와 MCP 사용 기록](프롬프트-문성윤-RebornBoss.md) · [검증 기록](검증.md)

| 타이틀 | 스테이지 선택 |
| --- | --- |
| ![타이틀의 게임 시작 메뉴](Screenshots/01-title.png) | ![숲과 잠긴 호수 및 신전](Screenshots/02-lobby.png) |
| **도입 대사** | **꽃빛 요정의 숲** |
| ![레온의 첫 대사](Screenshots/03-dialogue.png) | ![일반 적 구간과 오른쪽 상태창](Screenshots/04-forest.png) |
| **안개 요괴의 호수** | **월광의 결계 신전** |
| ![비비안의 탄막](Screenshots/06-vivian.png) | ![엘레노어의 탄막](Screenshots/07-eleanor.png) |

## 실행

1. Unity Hub에 **6000.0.85f2** 에디터를 설치합니다. 처음 열 때 패키지를 내려받을 네트워크 연결이 필요할 수 있습니다.
2. Unity Hub에서 이 README가 있는 **과제3mcp** 폴더를 프로젝트로 추가합니다.
3. Project 창에서 [Assets/Scenes/RebornBoss.unity](Assets/Scenes/RebornBoss.unity)를 열고 Play를 누릅니다. 빈 템플릿 씬인 SampleScene을 열었다면 RebornBoss로 바꿉니다.
4. Game 탭에 키보드 포커스를 둡니다. 타이틀의 **게임 시작**에서 Z를 누르고 스테이지를 선택한 뒤 다시 Z를 누릅니다. Enter로 도입 대사를 넘기고 Z를 길게 눌러 사격합니다.

Windows 또는 Linux에서 독립 실행하려면 해당 플랫폼의 Build Support 모듈을 설치하고 File → Build Profiles에서 PC 플랫폼과 RebornBoss 씬을 확인한 뒤 Build를 선택합니다. 실행 파일과 함께 생성된 데이터 폴더와 라이브러리를 같은 위치에 보관합니다. 제출용 프로젝트에는 실행 빌드, Library와 임시 캐시를 포함하지 않습니다.

## 조작

타이틀의 **조작법**에서 좌우 방향키로 조작법을 바꿉니다. 조작법 2는 기존 키도 모두 지원합니다.

| 동작 | 기본 조작법 1 | 조작법 2 추가 키 |
| --- | --- | --- |
| 이동 및 메뉴 선택 | 방향키, 숫자패드 | WASD |
| 사격 | Z 길게 누르기 | J |
| 저속 이동과 피격 중심점 표시 | Shift | Space, L |
| 폭탄 | X | K |
| 결정 | Z | J, Enter |
| 취소 | X, Esc | K |
| 대사 진행 | Enter | Ctrl 또는 세미콜론을 누르고 있으면 빠르게 넘기기 |
| 일시정지 및 재개 | Esc | 정지 중 R 재도전, Q 타이틀 |
| 전체화면 전환 | F11 | 동일 |

일반 적 구간은 스테이지당 90초입니다. 적 처치 후 초록 아이콘은 100점, P 아이콘은 10개마다 파워 1단계를 올립니다. 생명과 폭탄은 각각 3개로 시작하며 최대 5개까지 채울 수 있습니다. 보스 체력이 절반이 되면 적탄이 사라지고 다음 패턴이 시작됩니다.

## 화면과 진행 저장

- 처음에는 960×600 창 모드로 실행합니다. 타이틀이나 일시정지 화면에서 **환경설정**을 선택하세요.
- 상하로 항목을 고르고 좌우로 해상도와 화면 모드를 바꿉니다. **적용** 후 15초 안에 Z 또는 Enter로 확정합니다. X·Esc를 누르거나 제한 시간이 지나면 이전 설정으로 돌아갑니다. F11은 확정된 해상도에서 즉시 모드를 전환하고 저장합니다.
- 16:10은 960×600, 1280×800, 1440×900, 1680×1050, 1920×1200, 2560×1600을 지원합니다. 16:9는 1280×720, 1600×900, 1920×1080, 2560×1440, 3840×2160을 지원합니다. 현재 모니터 크기에 맞는 항목과 모니터 기본 크기가 표시됩니다.
- 960×600 기준 화면을 비율대로 확대합니다. 좌측 전투 영역은 480×600이고 우측은 정보 패널입니다. 다른 비율에서는 양옆 또는 위아래에 검은 여백이 생깁니다. Unity 에디터에서는 Game 탭의 크기를 따르며 실제 창 전환과 설정 저장은 독립 실행 빌드에서 동작합니다.
- 스테이지 해금은 Unity의 `Application.persistentDataPath` 아래 `progress.txt`에 1~3 중 가장 높은 해금 단계 하나를 기록합니다. 기존 C++ 저장 파일을 이어 쓰려면 게임을 종료한 상태에서 대상 파일을 백업한 뒤 이 위치에 복사합니다. 저장 실패 시 현재 실행의 해금은 유지하며 다음 정상 클리어에서 재시도합니다.

| 운영체제 | 기본 저장 폴더 |
| --- | --- |
| Windows | `%USERPROFILE%\AppData\LocalLow\DefaultCompany\과제3mcp` |
| Linux | `~/.config/unity3d/DefaultCompany/과제3mcp` 또는 `$XDG_CONFIG_HOME/unity3d/DefaultCompany/과제3mcp` |

[전체화면 설정 예시](Screenshots/09-fullscreen.png) · [변경 확인 화면](Screenshots/10-confirmation.png) · [일시정지 메뉴](Screenshots/08-pause.png)

## 시연용 치트

왼쪽 Ctrl + 왼쪽 Shift + C로 콘솔을 열고 키를 놓은 다음 영문 명령을 입력합니다. Enter로 실행하고 Esc 또는 같은 조합으로 닫습니다. 콘솔이 열린 동안 전투는 멈춥니다.

| 명령 | 동작 |
| --- | --- |
| `full` | 현재 도전에서 최대 파워와 무적을 적용합니다. 재도전하면 해제됩니다. |
| `boss` | 현재 스테이지의 보스 등장 대사로 이동합니다. |
| `killboss` | 등장 또는 전투 중인 보스를 처치하고 정상 클리어 흐름을 따릅니다. |
| `unlockall` | 이번 실행에서만 모든 스테이지를 엽니다. 치트로만 열린 단계는 저장 진행을 건너뛰지 않습니다. |

정상적으로 열린 스테이지에서 `full`이나 `killboss`를 사용해 클리어하면 원작처럼 다음 스테이지가 저장됩니다.

## C++에서 Unity로 옮긴 부분

| 원작 | Unity판 |
| --- | --- |
| Visual Studio 2022, C++20, glc2d | Unity 6000.0.85f2, URP 2D, C# |
| App 및 타이틀·로비·전투·결과 씬 | 시작 씬 1개, Game 프리팹과 화면 상태 전환 |
| GameInput 및 Windows 키 상태 | Unity Input System의 키 누름·유지·해제 구분 |
| ScenePlay, GameStage, GamePlayer, GameMob, GameBossMob, BulletManager | [Gameplay](Assets/Scripts/Gameplay/)에서 원작 좌표와 원형 충돌, 최대 1/120초 단위 전투 계산, 적 9종과 보스 3종의 두 페이즈 구현 |
| GameResources의 텍스처 그리기 | [UI](Assets/Scripts/UI/)에서 장면 비율 고정, 한글 글꼴 렌더링, 같은 그림의 탄환을 한 메시로 묶어 표시 |
| GameResources의 배경 음악과 효과음 | 음악 스트리밍, 효과음별 AudioSource 재사용, 중복 재생 제한 |
| CP949 대사 및 실행 폴더의 진행 파일 | UTF-8 대사 92줄과 원본 형식의 진행 파일, 별도 화면 설정 저장 |
| C++ 디버그 검사 | [Unity Test Framework EditMode 테스트](Assets/Tests/EditMode/) |

개발 중 Unity MCP를 통해 프로젝트 상태 확인, 임포트 설정, 씬과 프리팹 생성, 테스트 및 플레이 화면 확인을 수행했습니다. 에디터의 MCP 연결을 위해 Unity AI Assistant를 유지했습니다. 게임의 탄막과 적 이동은 C#으로 계산하며 플레이에 AI 서비스나 모델 파일은 필요하지 않습니다.

## 자료 출처

- [원본 코드와 리소스 목록](https://github.com/munsy0227/26311027_MoonSeongyoon_GameCraft/blob/5e24c05880a9cc2f2a006636d5e1d8c46a3a0e79/src/RebornBoss/GameResources.cpp)의 실행용 PNG 39개, BGM 8곡, 효과음 8개, 글꼴 2개를 사용했습니다. 원본 파일은 [Art](Assets/Art/), [Audio](Assets/Audio/), [Fonts](Assets/Fonts/)에 있습니다.
- [캐릭터 제작 기록](Licenses/character_assets_v1.txt)과 [그림·음향 제작 기록](Licenses/week2_assets.txt)은 원작의 기록입니다. 문서 안의 기존 경로는 C++ 저장소를 기준으로 합니다.
- 게임용으로 제작된 WAV를 사용합니다. [음원 제작 기록](https://github.com/munsy0227/26311027_MoonSeongyoon_GameCraft/blob/5e24c05880a9cc2f2a006636d5e1d8c46a3a0e79/art_sources/audio/README.md)과 [MS Basic 고지](Licenses/audio/)를 참고하세요.
- 제목과 소제목은 Cafe24 ClassicType, 본문과 보조 정보는 Mona12 Text KR입니다. [원본 글꼴 정보와 이용 조건](Licenses/fonts/)을 함께 보관합니다.
- 직접 작성한 코드와 문서는 상위 저장소의 [MIT-0](../LICENSE)을 따릅니다. 그림·음원·글꼴의 제작 기록 및 이용 조건과 Unity 패키지별 라이선스는 별도로 적용됩니다.
