# RebornBoss · 프롬프트와 Unity MCP 사용 기록

**과제 3 / 문성윤 / 2026년 12월 30일**

C++ 기말 과제를 Unity 프로젝트 `과제3mcp`에 이식했습니다. 아래에는 실제로 입력한 요청과 선택한 답변을 시간순으로 정리했습니다.

## 입력한 요청

1. “"C++ 로 만든 기말 과제를 유니티로 변경" 이 과제를 하려고 해. [https://github.com/munsy0227/26311027_MoonSeongyoon_GameCraft.git](https://github.com/munsy0227/26311027_MoonSeongyoon_GameCraft.git) 이게 기말 과제야. 프로젝트 이름은 과제3mcp로 프로젝트는 내가 만들었어. MCP 연결도 확인해줘. 유니티 AI 기능 활성화도 하긴 했는데 필요한 지는 확인해줘.”
2. 이식 범위 선택 — “원작 그대로 전부 이식 (추천) · 3스테이지, 대사, 저장, 치트, 화면 구성 유지”
3. 제출물 선택 — “Unity 프로젝트와 실행 안내, 스크린샷, 실제 프롬프트·MCP 사용 기록 (추천)”
4. “이식 하는데 필요한 건 이식도 해줘.”
5. “개선”
6. 개선 범위 선택 — “원작 디자인과 난이도 유지, 해상도 대응·가독성·조작감·성능 개선 (추천)”
7. “전체화면도 되게 해줘”
8. “해상도도 여러 개 지원하고”
9. “Please implement the plan.”
10. “우선 정지해줘 다시 대화 실행할래. 지금 패스트 모드도 켰는데 됐는지 보려고”
11. “계속 해줘.”
12. “예상 작업시간은?”
13. “언제쯤 끝날 까?”

## Unity MCP로 진행한 작업

| 순서 | 도구 | 에디터에서 수행한 작업과 확인 결과 |
| --- | --- | --- |
| 1 | `Unity_RunCommand`, `Unity_GetConsoleLogs` | 에디터에서 C# 조회 명령을 실행해 과제3mcp, Unity 6000.0.85f2, SampleScene, Linux 64비트 빌드 대상과 초기 콘솔 상태를 확인했습니다. |
| 2 | `Unity_RunCommand` | AssetDatabase를 새로 고쳐 C# 소스와 원본 자료를 인식시켰습니다. PNG 39개의 불필요한 크기 변경과 압축을 막고, 동작 시트·작은 아이콘은 점 필터, 배경·일러스트는 선형 필터로 설정했습니다. BGM 8곡은 스트리밍, 효과음 8개는 메모리에서 재생하도록 설정했습니다. |
| 3 | `Unity_RunCommand` | 원래 SampleScene을 보존하고 RebornBoss 씬을 만들었습니다. 카메라 배경을 검정으로 지정하고 Canvas와 CanvasScaler, 960×600 표시 영역, RectMask2D를 구성했습니다. |
| 4 | `Unity_RunCommand` | Game 컴포넌트에 그림 39개, 음원 16개, 글꼴 2개를 연결해 프리팹으로 저장했습니다. 시작 씬을 RebornBoss로 지정하고 960×600 창 모드를 기본값으로 설정했습니다. |
| 5 | `Unity_RunCommand` | Unity Test Runner에서 전투·저장·해상도 EditMode 테스트 53건을 실행했습니다. 첫 임포트 때 2D Pixel Perfect 5.0.3의 변환기에서 컴파일 오류가 발생해 패키지를 5.1.1로 고정하고 패키지 해석을 다시 요청했습니다. |
| 6 | `Unity_RunCommand`, `Unity_GetConsoleLogs` | 플레이 모드에서 화면과 음악을 확인했습니다. 직접 그리는 레이어에 CanvasRenderer가 누락된 문제를 수정하고 게임 화면을 다시 캡처했습니다. |
| 7 | `Unity_RunCommand` | 리소스 연결·렌더러·대사 검사를 추가했습니다. 대사 데이터 로딩 오류를 수정한 다음 총 56건을 다시 실행해 통과를 확인했습니다. |
| 8 | `Unity_RunCommand`, `Unity_GetConsoleLogs` | 최종 화면 수정을 반영한 프로젝트에서 56건을 다시 통과했습니다. 시작 씬이 RebornBoss이고 저장되지 않은 변경 사항이 없음을 확인했습니다. 콘솔에는 오류 0건과 Unity 계정 API 연결 시간 초과 경고 1건이 있었습니다. |

## 실제 응답 발췌

마지막으로 `Unity_RunCommand`에서 활성 씬과 에디터 상태를 조회했습니다. 아래는 실행 로그에서 로컬 절대 경로를 제외한 부분입니다.

```text
Version=[6000.0.85f2] Scene=[Assets/Scenes/RebornBoss.unity] Roots=[3] Dirty=[False] Playing=[False] Compiling=[False] Target=[StandaloneLinux64]
```

이어서 `Unity_GetConsoleLogs`로 읽은 메시지는 정보 4건과 경고 1건입니다. 경고의 첫 문장은 `Account API did not become accessible within 30 seconds.`였습니다. 해당 상태에서도 씬 조회와 테스트 명령이 완료됐습니다.

## 도구별 역할

원작 코드와 자료는 GitHub에서 확인했습니다. C# 파일 작성과 원본 리소스 복사, 대사 인코딩 변환은 로컬에서 수행했습니다. 씬과 프리팹 구성에는 Unity MCP를 사용했습니다. 캐시를 제외한 프로젝트 임포트와 독립 실행 검증은 별도 복사본에서 Unity 명령줄과 테스트용 입력으로 수행했습니다.

Unity AI Assistant는 에디터에서 MCP 도구를 제공했습니다. 게임 캐릭터와 배경, 음악은 원작 자료를 사용했습니다. 적 이동과 탄막은 원작의 수치와 규칙을 C#으로 옮겨 구현했습니다.

[프로젝트 실행 안내](README.md) · [검증 결과](검증.md)
