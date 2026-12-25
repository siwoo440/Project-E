# Project E

마법 학교의 소환사가 되어 20장 덱으로 7열 4행 전장에서 겨룹니다.

아군을 배치하고 자동 전투에서 살아남은 유닛 수만큼 상대 소환사의 체력을 깎습니다.

## 플레이 방법

손패에서 카드를 파란 칸으로 드래그합니다.

배치한 아군을 클릭하면 취소하고, 손패를 우클릭하거나 마우스를 올리고 Delete를 누르면 턴에 한 번 버립니다.

턴 종료 버튼 또는 Enter를 누르면 자동 전투가 진행됩니다.

Esc 또는 상단 일시정지 버튼으로 전투를 멈추고 소리와 언어, 전투 속도를 바꿉니다.

확인으로 설정을 저장하고 취소하면 이전 값으로 돌아갑니다.

## 게임 화면

Unity의 Battle 장면에서 게임 상태에 따라 아래 화면으로 전환합니다.

15일차 이후에는 해당 일차의 게임 코드를 실행한 Windows 플레이어에서 변경된 화면만 PNG로 저장합니다.

### 시작 화면

새 게임을 시작하거나 저장한 진행을 이어갑니다.

![시작 화면](Docs/Screenshots/Start.png)

### 배치와 자동 전투

여섯 장 중 두 장을 낸 상태입니다.

같은 색 진영 안에서 아군의 수와 남은 마나를 확인합니다.

![배치와 자동 전투](Docs/Screenshots/Battle.png)

### 덱 편성

왼쪽 카드로 한 장을 빼고 오른쪽 목록에서 원하는 카드를 추가합니다.

평균 비용과 진영별 2장·4장 효과를 확인한 뒤 20장을 채워 출전합니다.

![덱 편성](Docs/Screenshots/Deck.png)

### 소환수 도감

미획득 카드와 보유 카드를 구분하고, 새로 얻은 초과 카드를 골드로 바꿀지 정합니다.

![소환수 도감](Docs/Screenshots/Collection.png)

### 합체 소환

탄야 두 기를 이웃한 칸에 놓고 합체를 선택합니다.

턴을 종료한 뒤 연출을 건너뛰어도 결과는 한 기만 남습니다.

![합체 소환](Docs/Screenshots/Fusion.png)

### 열정관 실습전과 성운관 모의전

소환학 개론에서는 고정 덱을 사용하고 시너지를 끕니다.

이후의 일반전은 편집한 덱으로 교란과 밀어내기에 대응합니다.

![열정관 실습전과 성운관 모의전](Docs/Screenshots/Practice.png)

### 카이 보스전

시험 체력은 6입니다.

체력이 3 이하가 되면 다음 준비 단계부터 적 전방 유닛의 공격력이 1 증가합니다.

![카이 보스전](Docs/Screenshots/Boss.png)

### 아카데미 로비

경기 선택, 덱 편성, 도감으로 이동합니다.

![아카데미 로비](Docs/Screenshots/Lobby.png)

### 경기 선택

소환학 개론에서 시작해 일반전 두 곳과 카이 보스전까지 차례로 해금합니다.

![경기 선택](Docs/Screenshots/Stages.png)

### 입학 실습

첫 손패부터 두 번째 턴의 밀기와 진영 카드 수에 따른 효과까지 일곱 단계로 배웁니다.

학습 업적과 실습 수료를 각각 저장합니다.

![입학 실습](Docs/Screenshots/Lesson.png)

### 첫 손패

첫 손패 다섯 장을 받은 뒤 기본 드로우 한 장으로 배치를 시작합니다.

![첫 손패](Docs/Screenshots/Hand.png)

### 경기 결과

전장의 생존 수를 정산해 경기가 끝나면 결과와 획득 골드를 확인하고 다음 경기나 로비로 이동합니다.

![경기 결과](Docs/Screenshots/Result.png)

### 일시정지와 설정

전체 음량, 배경 음악, 효과음과 1배·1.5배·2배를 지원합니다.

메뉴와 카드명은 영어로 바꿀 수 있으며 입학 실습 대사는 한국어입니다.

![일시정지와 설정](Docs/Screenshots/Settings.png)

### 탄야의 밀어내기 실습

탄야를 세 번째 열과 세 번째 행에 놓으면 같은 줄에서 두 칸 앞에 있던 플레임폭스가 여섯 번째 열로 밀려납니다.

![탄야의 밀어내기 실습](Docs/Screenshots/Push.png)

### 자동 전투 진행

아군은 오른쪽을 향하고 적군은 왼쪽을 향합니다.

이동과 공격 중에는 소환수 원화의 방향만 바꾸고 능력치와 카드는 그대로 표시합니다.

![자동 전투 진행](Docs/Screenshots/Auto.png)

### 첫 손패 교환

소환학 개론을 제외한 경기에서는 카드 다섯 장 중 원하는 카드를 선택해 한 번 교체하거나 그대로 진행합니다.

이후 기본 드로우 한 장을 받습니다.

![첫 손패 교환](Docs/Screenshots/Exchange.png)

### 영어 전투 화면

1920×1080에서 여섯 장의 이름과 비용, 턴 종료 버튼 및 조작 안내를 확인했습니다.

![영어 전투 화면](Docs/Screenshots/HandEN.png)

### 카이전 최초 승리

기본 덱으로 네 경기를 순서대로 마쳤습니다.

카이 최초 승리 시 225골드와 인장 1개를 받고 재승 시 150골드와 인장 1개를 받습니다.

![카이전 최초 승리](Docs/Screenshots/BossWin.png)

## 일차별 변경 사항

| 일차 | 작업 내용 | 화면 기록 |
| --- | --- | --- |
| 15일차 | 새 게임과 기존 진행 보존, 반복 승리·패배·재도전 검증 | 시작 화면 · 배치와 자동 전투 |
| 16일차 | 카드 검색·등급 필터·덱 편성과 초안 저장 | 덱 편성 |
| 17일차 | 진영별 효과 문턱과 평균 비용, 첫 14일의 화면 기록 추가 | 덱 편성 |
| 18일차 | 소환수 보유량과 중복 카드 보관·환산 | 덱 편성 · 소환수 도감 |
| 19일차 | 선행 진영, 배치 취소 순서와 사망 반영, 은신과 도발 처리 | 기존 화면 유지 |
| 20일차 | 탄야 두 장의 합체와 건너뛰기 처리 | 합체 소환 |
| 21일차 | 교육용 고정 편성, 일반전 두 곳과 해금·인장 지급 | 배치와 자동 전투 · 열정관 실습전과 성운관 모의전 |
| 22일차 | 카이의 4턴 편성과 체력 절반 전환 | 카이 보스전 |
| 23일차 | 새 프로필에서 네 경기 클리어 경로와 덱 수정 후 재도전 검사, 보스 체력 조정 | 덱 편성 · 카이 보스전 |
| 24일차 | 타이틀과 로비 연결 및 스테이지 잠금 검사 | 시작 화면 · 아카데미 로비 · 경기 선택 · 덱 편성 |
| 25일차 | 입학 안내부터 실습 수료까지 7단계와 로비 복습 추가 | 입학 실습 · 아카데미 로비 |
| 26일차 | 전투·덱·도감 원화와 이동 및 합체 연출, 첫 손패와 정산 장면 추가 | 첫 손패 · 배치와 자동 전투 · 덱 편성 · 소환수 도감 · 합체 소환 · 열정관 실습전과 성운관 모의전 · 카이 보스전 · 경기 결과 |
| 27일차 | 게임 설정과 일시정지, 네 가지 배경 음악 및 일곱 가지 효과음 연동 | 시작 화면 · 첫 손패 · 배치와 자동 전투 · 열정관 실습전과 성운관 모의전 · 합체 소환 · 경기 결과 · 카이 보스전 · 일시정지와 설정 |
| 28일차 | 전장 진영별 시선 보정, 교환과 720p·1080p 마우스 및 키 입력 검증 | 첫 손패 · 배치와 자동 전투 · 합체 소환 · 열정관 실습전과 성운관 모의전 · 카이 보스전 · 경기 결과 · 탄야의 밀어내기 실습 · 자동 전투 진행 · 일시정지와 설정 · 첫 손패 교환 · 영어 전투 화면 |
| 29일차 | 기본 덱 네 경기, 보스 보상·교란·소멸, 백업과 지급 예외, 편성 우선순위 확인 | 아카데미 로비 · 배치와 자동 전투 · 자동 전투 진행 · 경기 결과 · 카이전 최초 승리 · 합체 소환 |

## 실행과 검증

Unity 6000.3.21f1에서 프로젝트를 열고 `Assets/Battle.unity`를 재생합니다.

에디터의 Project E → Build Windows 메뉴를 선택하면 `Builds/Windows/ProjectE.exe`가 생성됩니다.

게임 실행 시 `-projectEScreens Start,Battle`을 전달하면 지정한 화면만 실행 파일 옆 Captures 폴더에 저장한 후 종료합니다.

게임 규칙은 `Assets/Core`와 `Tests`의 C# 소스를 함께 콘솔 실행 파일로 컴파일해 검사합니다.

## 1~14일차 게임 화면

Unity 6000.3.21f1 Windows 플레이어에서 각 일차의 전투 화면을 1280×720으로 촬영했습니다.

같은 전투 장면을 사용하는 커밋별 코드를 별도 검수 빌드에서 실행하고, 게임에 입력을 보내 배치와 전투 결과를 재현했습니다.

화면 구성이 바뀌지 않은 날에는 직전 화면을 연결했습니다.

| 일차 | 구현 내용 | 실행 화면 |
| --- | --- | --- |
| [1일차](https://github.com/siwoo440/Project-E/commit/b4b4cac8faade18b65655722672e4696d983027b) | 전투 장면과 PC 빌드 기반 | <img src="Docs/History/day01-empty.png" width="400" alt="카메라 배경만 있는 첫 장면"><br>카메라 배경만 있는 첫 장면 |
| [2일차](https://github.com/siwoo440/Project-E/commit/bea302572f45235ac0b96d6f10b5cffc26fba098) | 7열 × 4행 전장 | <img src="Docs/History/day02-board.png" width="400" alt="아군 12칸과 중립 4칸, 적군 12칸"><br>아군 12칸과 중립 4칸, 적군 12칸 |
| [3일차](https://github.com/siwoo440/Project-E/commit/c25f830d054df566c4406bebee0ec376dc42e291) | 시험 카드 8종의 정의와 검사 | [2일차 화면 유지](Docs/History/day02-board.png) |
| [4일차](https://github.com/siwoo440/Project-E/commit/92dad04a4307b3e0f7709a87284c5168488a37a6) | 20장 덱과 첫 손패 교환 | [2일차 화면 유지](Docs/History/day02-board.png) |
| [5일차](https://github.com/siwoo440/Project-E/commit/702a36651070caefc307df0dd7fa9b86e85b8aec) | 손패 6장 제한과 묘지 재구성 | [2일차 화면 유지](Docs/History/day02-board.png) |
| [6일차](https://github.com/siwoo440/Project-E/commit/a109c8466fae3c8b25ecb0d7f8fc37c91b2fdb97) | 카드 배치와 취소 | <img src="Docs/History/day06-placement.png" width="400" alt="플레임폭스 배치 후 MP 3과 손패 5장"><br>플레임폭스 배치 후 MP 3과 손패 5장 |
| [7일차](https://github.com/siwoo440/Project-E/commit/620a679b07bf86c324f63f4936f0b3237a07f8d7) | 소환사 정보와 편성 슬롯 | <img src="Docs/History/day07-hud.png" width="400" alt="첫 손패 6장과 가로 편성 4칸"><br>첫 손패 6장과 가로 편성 4칸 |
| [8일차](https://github.com/siwoo440/Project-E/commit/7f1680a634f92c8eb5eb0d1c26996ef6982e6743) | 교대 행동 순서와 최단 경로 이동 | [7일차 화면 유지](Docs/History/day07-hud.png) |
| [9일차](https://github.com/siwoo440/Project-E/commit/4c64b6687e74553528021554e55b246e7e07eb0d) | 공격 대상 탐색과 전투 종료 판정 | [7일차 화면 유지](Docs/History/day07-hud.png) |
| [10일차](https://github.com/siwoo440/Project-E/commit/2e622776d94232262f83699b33b95695455515dd) | 배치 효과 미리보기 | <img src="Docs/History/day10-preview.png" width="400" alt="탄야를 놓기 전 3열 3행의 미리보기"><br>탄야를 놓기 전 3열 3행의 미리보기 |
| [11일차](https://github.com/siwoo440/Project-E/commit/6b4935f2a4d875948b21808359f6a45780cb2c41) | 인접 강화와 체력 증가 | <img src="Docs/History/day11-buffs.png" width="400" alt="아쿠아슬라임의 공격력 3과 체력 6"><br>아쿠아슬라임의 공격력 3과 체력 6 |
| [12일차](https://github.com/siwoo440/Project-E/commit/3af764801aeef498792559713ed716a5e11e7b18) | 소환학 개론과 자동 전투 | <img src="Docs/History/day12-enemy.png" width="400" alt="상대 아쿠아슬라임의 공개 배치"><br>상대 아쿠아슬라임의 공개 배치<br><br><img src="Docs/History/day12-combat.png" width="400" alt="아군이 중립 4열로 전진한 전투 장면"><br>아군이 중립 4열로 전진한 전투 장면 |
| [13일차](https://github.com/siwoo440/Project-E/commit/62f3cbf4ed6d62ae472e963580911c7cc6404c43) | 턴 피해와 경기 승패 | <img src="Docs/History/day13-turn.png" width="400" alt="첫 턴의 상대 소환사 HP 2 감소"><br>첫 턴의 상대 소환사 HP 2 감소<br><br><img src="Docs/History/day13-push.png" width="400" alt="2턴 탄야로 적을 6열까지 밀어낸 배치 예측"><br>2턴 탄야로 적을 6열까지 밀어낸 배치 예측<br><br><img src="Docs/History/day13-result.png" width="400" alt="상대 소환사 HP 0과 승리 표시"><br>상대 소환사 HP 0과 승리 표시 |
| [14일차](https://github.com/siwoo440/Project-E/commit/6b6dcc13ac891b09062835b3a91240feba7aed65) | 보상과 저장 | <img src="Docs/History/day14-reward.png" width="400" alt="첫 승리로 획득한 골드 50"><br>첫 승리로 획득한 골드 50<br><br><img src="Docs/History/day14-loss.png" width="400" alt="별도 경기에서 10턴 패배 후 골드 10"><br>별도 경기에서 10턴 패배 후 골드 10 |
