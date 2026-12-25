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
