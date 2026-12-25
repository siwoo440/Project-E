# Project E

마법 학교의 소환사가 되어 20장 덱으로 7열 4행 전장에서 겨룹니다.

아군을 배치하고 자동 전투에서 살아남은 유닛 수만큼 상대 소환사의 체력을 깎습니다.

Windows 데모 0.1.0은 입학 실습 일곱 단계와 일반전 세 곳, 카이 보스전을 담고 있습니다.

처음에는 15종 32장을 보유합니다.

덱 편성에서 20장을 골라 일반전에 출전하고, 경기 보상과 상점으로 컬렉션을 늘려 보세요.

[게임 화면](#게임-화면) · [덱 편성](#덱-편성) · [등급과 속성](#카드-테두리와-속성-아이콘) · [원화 도감](#소환수-원화-도감과-전장-이미지) · [상점](#골드-상점과-인장-교환) · [전투 예측](#첫-행동-이동-경로와-공격-대상-예고) · [일차별 기록](#일차별-변경-사항) · [실행과 검증](#실행과-검증)

![배치된 소환수와 손패](Docs/Screenshots/Battle.png)

## 플레이 방법

다음 표는 기본 조작입니다.

| 키 | 기능 |
|:---:|---|
| <img src="Assets/StreamingAssets/Control/KeyDrag.png" width="56" alt="왼쪽 버튼 드래그"> | 파란 칸에 카드 배치 |
| <img src="Assets/StreamingAssets/Control/KeyRight.png" width="56" alt="우클릭"> | 손패 한 장 버리기 · 턴당 1회 |
| <img src="Assets/StreamingAssets/Control/KeyEnter.png" width="56" alt="Enter"> | 현재 배치 확정 후 자동 전투 진행 |

손패에서 카드를 파란 칸으로 드래그합니다.

배치한 아군을 클릭하면 취소하고, 손패를 우클릭하거나 마우스를 올리고 Delete를 누르면 턴에 한 번 버립니다.

턴 종료 버튼 또는 Enter를 누르면 자동 전투가 진행됩니다.

Esc 또는 상단 일시정지 버튼으로 전투를 멈추고 소리, 언어, 전투 속도와 화면 설정을 바꿉니다.

확인으로 설정을 저장하고 취소하면 이전 값으로 돌아갑니다.

### 덱 편성 카드에 손패 디자인 적용

덱 편성 목록에는 한 쪽에 네 열 두 줄로 여덟 장이 표시됩니다.

카드 왼쪽 위의 숫자는 소환 코스트입니다.

아래쪽 검 옆은 공격력, 빨간 하트 옆은 체력입니다.

한 번 선택하면 오른쪽에서 등급과 효과를 확인하고, 두 번 누르면 덱에 한 장을 추가합니다.

### 전투 카드 더미와 소환수 특징 시너지

첫 손패는 왼쪽 뽑을 더미에서 한 장씩 뒤집혀 들어옵니다.

다음 턴에는 빈자리가 있을 때만 한 장을 보충합니다.

손패를 우클릭하거나 카드 위에서 Delete를 누르면 그 카드가 뒤집히며 오른쪽 무덤 더미 위에 놓입니다.

이동 중에 턴을 종료하면 카드가 착지한 뒤 한 번만 확정됩니다.

![첫 손패 배분과 우클릭 버리기, 다음 턴의 보충 드로우](Docs/Previews/CardFlights.gif)

미리보기에서는 카드 이동을 이어서 볼 수 있도록 중간 자동 전투를 생략했습니다.

<details>
<summary>실제 전장 화면에서 카드 이동 보기</summary>

![여섯 장을 나누는 첫 손패](Docs/Screenshots/DealMotion.png)

![앞면에서 뒷면으로 돌아 무덤에 들어가는 카드](Docs/Screenshots/DiscardMotion.png)

![다음 턴 손패 오른쪽에 들어오는 새 카드](Docs/Screenshots/DrawMotion.png)

</details>

아군 소환수가 쓰러지면 그 자리에서 잠시 푸른빛의 구체가 됩니다.

빛에서 나온 카드가 앞면을 보인 다음, 뒷면으로 뒤집히며 오른쪽 무덤 더미에 쌓입니다.

카드가 닿을 때 무덤 장수가 늘어나고, 마지막 카드가 도착한 뒤 턴 결과가 표시됩니다.

![플레임폭스가 빛으로 변한 뒤 카드로 돌아가 무덤에 쌓이는 모습](Docs/Previews/GraveReturn.gif)

<details>
<summary>소환수가 쓰러진 순간부터 카드가 도착할 때까지</summary>

![결정타를 맞은 칸에 남은 빛의 구체](Docs/Screenshots/SoulOrb.png)

![플레임폭스의 카드 앞면](Docs/Screenshots/SoulFront.png)

![무덤 더미 쪽으로 뒤집혀 이동하는 카드](Docs/Screenshots/SoulBack.png)

![카드가 도착하고 무덤이 한 장으로 바뀐 장면](Docs/Screenshots/SoulLand.png)

</details>

부활해 전장에 남은 소환수는 무덤 장수에 포함되지 않습니다.

강화 탄야가 쓰러지면 합체에 사용한 탄야 두 장이 차례로 돌아옵니다.

상대 소환수는 주황빛으로 흩어지며 내 무덤에는 들어오지 않습니다.

<details>
<summary>상대 소환수의 퇴장 보기</summary>

![상대 소환수의 주황빛과 그대로 유지된 아군 무덤](Docs/Screenshots/EnemySoul.png)

</details>

턴 정산 때는 배치했던 원본 카드를 한 번씩만 무덤에 넣습니다.

뽑을 카드가 없을 때 다음 카드를 뽑으면 무덤을 다시 섞습니다.

왼쪽 아래의 특징 아이콘에 마우스를 올리면 현재 단계와 효과를 확인할 수 있습니다.

편성 화면에서 특징 이름으로 카드를 검색할 수 있습니다.

![카드 더미](Docs/Screenshots/Piles.png)

전투 왼쪽 아래에서 특징 이름 밑의 **2장**과 **4장**을 확인하세요.

조건을 채우면 해당 글자가 금색으로 바뀌고, 마우스를 올리면 상세창에서 발동한 효과의 기준이 파란색으로 표시됩니다.

![전투 시너지](Docs/Screenshots/TraitTip.png)

![특징 검색](Docs/Screenshots/TraitSearch.png)

### 소환수 원화 도감과 전장 이미지

**소환수 도감 → 원화 보기**에서 92종의 카드 원화와 전장 모습을 나란히 볼 수 있습니다.

위쪽에서 N, R, SR, SSR 또는 EX를 선택하고, 왼쪽의 작은 그림을 누르거나 아래의 이전·다음 버튼으로 이동합니다.

EX에는 탄야와 웨이브 가디언을 포함한 추가 소환수와 강화형이 모여 있습니다.

편성 카드 24종, 합체 전용 1종, 원화 전용 후보 67종을 구분해 표시합니다.

그림을 열람해도 보유 카드 수와 상점 확률은 바뀌지 않습니다.

![블레이즈퍼피의 카드 원화와 전장 모습](Docs/Screenshots/Gallery.png)

![탄야의 합체 전용 원화](Docs/Screenshots/GalleryEX.png)

![인페르노 제네시스의 카드와 소환 모습](Docs/Screenshots/GallerySSR.png)

![영문 원화 도감과 편성 전 후보 보기](Docs/Screenshots/GalleryEN.png)

![전장에 소환한 비네스 드래곤](Docs/Screenshots/Vines.png)

### 카드 테두리와 속성 아이콘

카드의 왼쪽 위 숫자는 소환 비용, 오른쪽 위 글자는 등급, 원화 왼쪽 아래의 보석은 속성입니다.

덱 필터와 도감, 상점의 카드 팩 확률에서도 같은 등급 로고를 사용합니다.

마나가 부족하면 왼쪽 위 비용 표시가 빨간색으로 바뀝니다.

| 등급 또는 분류 | 테두리 | 적용 위치 |
|:---:|:---:|:---:|
| <img src="Assets/StreamingAssets/Icon/GradeN.png" height="30" alt="N"> | 은색 금속 | 일반 카드 |
| <img src="Assets/StreamingAssets/Icon/GradeR.png" height="30" alt="R"> | 파란 사파이어 | 레어 카드 |
| <img src="Assets/StreamingAssets/Icon/GradeSR.png" height="30" alt="SR"> | 보라색 자수정 | 슈퍼 레어 카드 |
| <img src="Assets/StreamingAssets/Icon/GradeSSR.png" height="30" alt="SSR"> | 월계 장식과 황금 | 전설 카드 |
| <img src="Assets/StreamingAssets/Icon/GradeEX.png" height="30" alt="EX"> | 청록색 오팔 | 추가형 원화 도감 |

| 불 | 물 | 풀 | 바람 | 빛 | 어둠 | 번개 |
|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| <img src="Assets/StreamingAssets/Icon/ElementFire.png" height="42" alt="불꽃"> | <img src="Assets/StreamingAssets/Icon/ElementWater.png" height="42" alt="물방울"> | <img src="Assets/StreamingAssets/Icon/ElementGrass.png" height="42" alt="잎사귀"> | <img src="Assets/StreamingAssets/Icon/ElementWind.png" height="42" alt="회오리"> | <img src="Assets/StreamingAssets/Icon/ElementLight.png" height="42" alt="별빛"> | <img src="Assets/StreamingAssets/Icon/ElementDark.png" height="42" alt="초승달"> | <img src="Assets/StreamingAssets/Icon/ElementLightning.png" height="42" alt="번개"> |

덱 편성 검색창에 **바람**이나 **Wind**를 입력하면 바람 속성을 가진 탄야를 찾을 수 있습니다.

원화 도감에서 EX는 추가 소환수와 합체형을 모은 분류입니다.

예를 들어 탄야는 원화 도감의 EX 탭에서 청록색 테두리로 보이고 덱과 손패에서는 실제 등급인 N의 은색 테두리로 보입니다.

원화 도감 92종 모두에 속성 보석이 표시됩니다.

![덱 편성에 표시된 네 등급의 테두리와 속성 보석](Docs/Screenshots/DeckPageTwo.png)

![금빛 SSR 테두리와 어둠 속성의 다크니스 제네시스](Docs/Screenshots/GalleryDark.png)

![바람 속성으로 검색한 탄야](Docs/Screenshots/ElementSearch.png)

### EX 소환수 5종 속성 확정과 번개 보석 추가

코치 벤은 별 문양과 응원 효과를 살려 빛으로 정했습니다.

블레이즈 서포터와 링크업 블레이즈 에이스는 불, 웨이브 로드는 물, 스파크 위스프는 번개로 표시합니다.

다섯 소환수의 카드 원화와 전장 원화는 도감에서 확인할 수 있습니다.

![스파크 위스프의 번개 속성](Docs/Screenshots/GalleryLightning.png)

### 재화와 보상 아이콘 및 카드 팩 5종 추가

금화와 인장 옆의 숫자로 상점 가격과 전투 보상을 확인합니다.

100골드 이상을 받으면 금화 주머니가 표시됩니다.

진영 팩을 고르면 선택한 진영의 문장이 새겨진 포장이 나타납니다.

![해류관 전용 카드 팩](Docs/Screenshots/TeamPack.png)

![인장으로 교환하는 진영 상품](Docs/Screenshots/SealShop.png)

### 전장 오른쪽에 키 이미지와 조작 안내 배치

무덤 더미 오른쪽에는 배치, 버리기, 턴 확정에 사용하는 키 그림이 표시됩니다.

한 장을 버리면 다음 턴까지 버리기 안내가 흐려집니다.

합체를 예약하면 조작 안내와 턴 종료 버튼 사이에서 합체를 취소할 수 있습니다.

![탄야 합체를 예약한 배치 화면](Docs/Screenshots/FusionReady.png)

### 합체 소환 팝업 삭제와 골드 표기 통일

탄야 합체를 확정하면 전장을 가리지 않고 곧바로 강화형을 확인할 수 있습니다.

로비, 도감, 상점과 구매 확인창에서는 금화 그림 옆에 금액을 표시합니다.

## 게임 화면

Unity의 Battle 장면에서 게임 상태에 따라 아래 화면으로 전환합니다.

15일차 이후에는 해당 일차의 게임 코드를 실행한 Windows 플레이어에서 변경된 화면만 PNG로 저장합니다.

### 시작 화면

새 게임을 시작하거나 저장한 진행을 이어갑니다.

![시작 화면](Docs/Screenshots/Start.png)

### 캠페인 저장 슬롯 세 칸과 백업 복구

시작 화면 아래에서 저장 슬롯을 선택합니다.

기존 진행은 1번에 유지하고 각 슬롯은 재화, 경기 기록, 덱 세 개와 마지막 저장 시각을 따로 관리합니다.

이어하기는 원본이 없거나 손상된 경우 해당 슬롯의 백업을 불러옵니다.

![저장 슬롯 선택](Docs/Screenshots/Saves.png)

### 입학 실습

첫 손패부터 두 번째 턴의 밀기와 소환수 특징에 따른 효과까지 일곱 단계로 배웁니다.

학습 업적과 실습 수료를 각각 저장합니다.

![입학 실습](Docs/Screenshots/Lesson.png)

### 탄야의 밀어내기 실습

탄야를 세 번째 열과 세 번째 행에 놓으면 같은 줄에서 두 칸 앞에 있던 플레임폭스가 여섯 번째 열로 밀려납니다.

![탄야의 밀어내기 실습](Docs/Screenshots/Push.png)

### 아카데미 로비

왼쪽 위의 검 버튼은 경기 선택, 카드 버튼은 덱 편성으로 연결됩니다.

덱이 미완성이면 첫 버튼의 그림이 카드로 바뀌고 편집 화면으로 이동합니다.

아래 두 줄에서 소환수 도감, 상점, 실습 안내 또는 복습, 시작 화면을 선택할 수 있습니다.

오른쪽 위에서 보유 골드와 인장을 확인합니다.

그 아래에는 루미와 실습 업적, 1막 승리 기록이 표시됩니다.

네 경기를 모두 이기면 루미의 대사 자리에 1막 완료 안내가 나타납니다.

![아카데미 로비](Docs/Screenshots/Lobby.png)

### 덱 편성

왼쪽 목록에서 한 장을 뺀 뒤 가운데 카드를 두 번 누르거나 상세 영역에서 추가합니다.

보유한 카드는 한글이나 영어 이름으로 검색하고 전체·N·R·SR·SSR 중에서 등급을 고를 수 있습니다.

검색창의 ×를 누르면 검색어만 지웁니다.

결과가 없을 때 **검색 조건 초기화**를 누르면 검색어와 등급, 속성, 특징 조건이 모두 해제됩니다.

평균 코스트와 특징별 2장·4장 효과를 확인한 뒤 20장을 채워 출전합니다.

![덱 편성](Docs/Screenshots/Deck.png)

#### 속성과 특징으로 카드 찾기

등급 버튼과 정렬 버튼 사이의 **필터**를 누르면 속성과 특징을 여러 개 선택할 수 있습니다.

예를 들어 속성에서 **불**과 **물**, 특징에서 **지원**을 선택하면 불 또는 물 속성을 지닌 지원 카드만 표시됩니다.

검색어와 등급을 반영한 결과 수를 확인한 뒤 **적용**을 누릅니다.

![불과 물 속성의 지원 카드를 찾는 필터 창](Docs/Screenshots/FilterMenu.png)

결과는 이전에 고른 정렬 순서를 유지합니다.

![모든 카드를 보유한 상태에서 불과 물 속성의 지원 카드 6종을 체력순으로 정렬한 결과](Docs/Screenshots/FilterDeck.png)

- 각 줄의 **전체**를 누르면 그 줄의 선택만 해제합니다.
- **초기화** 후 **적용**을 누르거나 목록의 **필터 해제**를 누르면 속성과 특징만 해제됩니다.
- **취소**, **Esc** 또는 창 바깥을 누르면 기존 조건으로 돌아갑니다.

#### 카드 정렬

등급 버튼 오른쪽의 **정렬**을 누르고 등록순·이름순·코스트순·공격력순·체력순·등급순 중 한 가지를 고릅니다.

오름차순 또는 내림차순을 고른 뒤 **적용**을 누르면 검색어와 등급 필터를 유지한 채 첫 페이지부터 결과를 볼 수 있습니다.

![체력순과 내림차순을 선택한 정렬 창](Docs/Screenshots/OrderMenu.png)

예를 들어 **체력순 → 내림차순**을 적용하면 기본 체력이 높은 카드부터 표시됩니다.

![체력이 높은 소환수부터 비교하는 편성 목록](Docs/Screenshots/OrderHealth.png)

**초기화**는 등록순으로 복원하며, **취소** 또는 **Esc**는 변경을 적용하지 않고 창을 닫습니다.

정렬은 화면에 표시되는 순서만 바꾸고 덱 구성과 뽑는 순서는 그대로 유지합니다.

### 소환수 도감

미획득 카드와 보유 카드를 구분하고, 새로 얻은 초과 카드를 골드로 바꿀지 정합니다.

도감의 등급, 속성, 특징과 정렬은 덱 편성과 별도로 선택할 수 있습니다.

덱 편성에서는 보유한 소환수만 검색하고, 도감에서는 미획득 소환수도 결과에 포함합니다.

이름이나 능력치, 등급으로 정렬하면 미획득 소환수는 목록 뒤에 표시됩니다.

![소환수 도감](Docs/Screenshots/Collection.png)

![물 속성과 수호 특징을 모두 갖춘 소환수 3종](Docs/Screenshots/FilterBook.png)

### 골드 상점과 인장 교환

로비의 상점에서 단품과 세 장짜리 팩을 구매하거나 인장을 교환합니다.

| 골드 | 100골드 이상 보상 | 인장 | 카드 보상 | 실습 업적 |
|:---:|:---:|:---:|:---:|:---:|
| <img src="Assets/StreamingAssets/Icon/Gold.png" height="42" alt="골드"> | <img src="Assets/StreamingAssets/Icon/GoldBag.png" height="42" alt="100골드 이상 보상"> | <img src="Assets/StreamingAssets/Icon/Seal.png" height="42" alt="인장"> | <img src="Assets/StreamingAssets/Icon/RewardCard.png" height="42" alt="카드 보상"> | <img src="Assets/StreamingAssets/Icon/Achievement.png" height="42" alt="실습 업적"> |

| 일반 팩 | 열정관 | 성운관 | 해류관 | 유산관 |
|:---:|:---:|:---:|:---:|:---:|
| <img src="Assets/StreamingAssets/Icon/PackStandard.png" height="66" alt="일반 팩"> | <img src="Assets/StreamingAssets/Icon/PackPassion.png" height="66" alt="열정관"> | <img src="Assets/StreamingAssets/Icon/PackNebula.png" height="66" alt="성운관"> | <img src="Assets/StreamingAssets/Icon/PackTide.png" height="66" alt="해류관"> | <img src="Assets/StreamingAssets/Icon/PackLegacy.png" height="66" alt="유산관"> |

팩은 현재 뽑을 수 있는 등급별 확률을 보여 주며 단품은 세 경기 정산마다 교체됩니다.

![단품 상점](Docs/Screenshots/Shop.png)

![일반 팩](Docs/Screenshots/Pack.png)

![결제 확인](Docs/Screenshots/ShopConfirm.png)

![영문 상점](Docs/Screenshots/ShopEN.png)

### 경기 선택

소환학 개론에서 시작해 일반전 두 곳과 카이 보스전까지 차례로 해금합니다.

![경기 선택](Docs/Screenshots/Stages.png)

### 첫 손패 교환

소환학 개론을 제외한 경기에서는 카드 다섯 장 중 원하는 카드를 선택해 한 번 교체하거나 그대로 진행합니다.

이후 기본 드로우 한 장을 받습니다.

![첫 손패 교환](Docs/Screenshots/Exchange.png)

### 첫 손패

첫 손패 다섯 장을 받은 뒤 기본 드로우 한 장으로 배치를 시작합니다.

![첫 손패](Docs/Screenshots/Hand.png)

### 배치와 자동 전투

첫 화면 예시에서는 손패 여섯 장 중 두 장을 배치했습니다.

상단에서 루미와 상대의 이름표, 현재 턴과 남은 마나를 확인합니다.

소환수 아래에서 검 오른쪽 숫자는 공격력, 하트 오른쪽 숫자는 남은 체력을 뜻합니다.

### 자동 전투 진행

아군은 오른쪽을 향하고 적군은 왼쪽을 향합니다.

이동과 공격 중에는 소환수 원화의 방향만 바꾸고 능력치와 카드는 그대로 표시합니다.

![자동 전투에서 서로를 향한 양쪽 아쿠아슬라임](Docs/Screenshots/Auto.png)

### 합체 소환

탄야 두 기를 이웃한 칸에 놓고 합체를 선택합니다.

턴을 확정하면 첫 번째 탄야가 있던 칸에 공격력 3, 체력 2인 강화형 한 기가 남습니다.

별도 팝업 없이 일반 턴과 같은 속도로 자동 전투가 이어집니다.

![합체 직후 바로 이어지는 전투](Docs/Screenshots/Fusion.png)

### 열정관 실습전과 성운관 모의전

소환학 개론에서는 고정 덱을 사용하고 시너지를 끕니다.

이후의 일반전은 편집한 덱으로 교란과 밀어내기에 대응합니다.

![열정관 실습전과 성운관 모의전](Docs/Screenshots/Practice.png)

### 카이 보스전

시험 체력은 6입니다.

체력이 3 이하가 되면 다음 준비 단계부터 적 전방 유닛의 공격력이 1 증가합니다.

![카이 보스전](Docs/Screenshots/Boss.png)

### 경기 결과

전장의 생존 수를 정산해 경기가 끝나면 결과와 획득 골드를 확인하고 다음 경기나 로비로 이동합니다.

![경기 결과](Docs/Screenshots/Result.png)

### 카이전 최초 승리

기본 덱으로 네 경기를 순서대로 마쳤습니다.

카이 최초 승리 시 225골드와 인장 1개를 받고 재승 시 150골드와 인장 1개를 받습니다.

![카이전 최초 승리](Docs/Screenshots/BossWin.png)

### 1막 완료와 이어하기

실습 수료와 네 경기의 첫 승리를 저장한 뒤 다시 불러오면 로비에서 완료 배너와 누적 골드, 인장을 확인할 수 있습니다.

![1막 완료와 이어하기](Docs/Screenshots/Complete.png)

### 일시정지와 설정

전체 음량, 배경 음악, 효과음을 조절하고 전투 속도를 1배·1.5배·2배 중에서 고릅니다.

아래 화면은 1.5배를 선택한 상태입니다.

메뉴와 카드명은 영어로 바꿀 수 있으며 입학 실습 대사는 한국어입니다.

![일시정지와 설정](Docs/Screenshots/Settings.png)

### 조작 키 변경

**설정 → 조작 키 → 키 변경**에서 원하는 키를 누르거나 마우스 오른쪽 버튼을 클릭합니다.

**선택 완료 → 확인**을 누르면 저장되고, **취소**를 누르면 바꾸기 전 설정으로 돌아갑니다.

왼쪽 마우스 드래그로 카드를 배치하는 조작은 고정입니다.

![키 변경과 기본값 복원](Docs/Screenshots/KeySettings.png)

| 기능 | 기본 키 | 사용 위치 |
|---|---|---|
| 카드 버리기 | 우클릭 또는 Delete | 손패 위에서 턴당 한 번 |
| 턴 확정 | Enter 또는 숫자패드 Enter | 전투 배치 단계 |
| 일시정지 및 설정 | Esc | 전투 중 또는 메뉴 화면 |
| 전투 검수 | F8 | 로비와 검수 화면 |

기본 키를 교체하면 해당 기능의 보조키도 해제됩니다.

다른 기능에 지정된 키를 누르면 충돌을 알려 줍니다.

입력 대기는 Esc로 취소할 수 있으며, Esc 자체를 배정할 때는 **Esc 지정** 버튼을 사용합니다.

![다른 기능과 겹치는 키를 지정한 경우](Docs/Screenshots/KeyConflict.png)

아래 예시에서는 카드 버리기를 Q, 턴 확정을 Space로 바꿨습니다.

![전투 오른쪽에 반영된 단축키](Docs/Screenshots/KeyBattle.png)

<details>
<summary>키캡 전체 목록과 영어 화면</summary>

[키보드 PNG 152종](Assets/StreamingAssets/Control/Keyboard)은 표준 배열과 확장 키, 운영체제별 키 이름을 포함합니다.

한/영, 한자, Fn은 기기나 운영체제가 게임에 별도 키 입력을 보내지 않을 수 있습니다.

![키보드 전체 목록](Docs/Previews/KeyboardIndex.png)

![영어 키 배정 화면](Docs/Screenshots/KeySettingsEN.png)

![영어 전투 화면의 키 안내](Docs/Screenshots/KeyBattleEN.png)

</details>

### 해상도와 화면 모드 설정

화면 설정에서 1280×720, 1600×900, 1920×1080과 창 모드·전체화면, 30·60 FPS, 이미지 필터를 선택합니다.

선택 완료 후 상위 설정에서 확인을 누르면 적용됩니다.

취소하거나 Esc를 누르면 해당 창의 변경을 버립니다.

![화면 설정과 오른쪽에 표시되는 배치 조작 안내](Docs/Screenshots/Video.png)

### 영어 전투 화면

1920×1080에서 여섯 장의 이름과 비용, 턴 종료 버튼 및 조작 안내를 확인했습니다.

![영어 전투 화면](Docs/Screenshots/HandEN.png)

## 추가 조작과 기능

### 직접 조작하는 소환 실습

첫 턴에는 플레임폭스와 아쿠아슬라임 두 기를 드래그하고 턴을 종료합니다.

두 번째 턴에는 탄야로 적을 밀어냅니다.

이후 마나 초과와 클릭 취소를 연습하고, 플레임폭스와 오션 가디언으로 지원 카드 4장을 편성합니다.

![첫 배치](Docs/Screenshots/Lesson1.png)

![두 번째 소환](Docs/Screenshots/LearnPair.png)

![배치 취소 실습](Docs/Screenshots/LearnRefund.png)

![시너지 실습](Docs/Screenshots/LearnSynergy.png)

### 로비 업적과 상대별 초상 및 대사

루미 옆에서 실습 업적 두 개와 1막 승리 수, 다음 상대를 확인할 수 있습니다.

인물의 이름은 대화창 왼쪽 위에 표시됩니다.

이름표의 색은 대화창 테두리와 오른쪽 아래 장식에도 이어집니다.

| 인물 | 이름표 색상 | 대화 장면 |
|:---|:---|:---|
| 루미 | 아이리스 블루 | [로비](Docs/Screenshots/LobbyTrack.png) |
| 유이 | 분홍 | [소환 실습](Docs/Screenshots/Push.png) · [소환학 개론](Docs/Screenshots/StageIntro.png) |
| 학원장 | 금갈색 | [첫 파트너와의 만남](Docs/Screenshots/Lesson.png) |
| 레이든 교수 | 보라 | [마나와 배치 취소](Docs/Screenshots/LearnRefund.png) |
| 열정관 학생 | 주황 | [열정관 실습전](Docs/Screenshots/StageTrial.png) |
| 성운관 에이스 | 청록 | [성운관 모의전](Docs/Screenshots/StageNebula.png) |
| 카이 | 루비 레드 | [카이 보스전](Docs/Screenshots/Stages.png) |

유이와 열정관 학생, 성운관 에이스, 카이는 첫 만남과 재대결에서 다른 인사를 건넵니다.

재대결을 하거나 언어 설정을 바꿔도 같은 인물의 이름표 색은 유지됩니다.

![실습 수료와 진행 상황](Docs/Screenshots/LobbyTrack.png)

![열정관 상대](Docs/Screenshots/StageTrial.png)

소환수 목록이 있던 자리까지 상대의 모습과 대화창을 넓혔습니다.

![성운관 에이스의 인사와 체력 및 소환 주기](Docs/Screenshots/StageNebula.png)

![영문 보스 안내](Docs/Screenshots/StageBossEN.png)

### 경기별 상대 덱과 보상 미리보기

경기를 고르면 상대 소환사의 초상과 대사, 시작 체력, 소환 주기, 첫 승리와 재승 보상이 표시됩니다.

하단의 카드 뒷면이 있는 **상대 덱 보기**를 누르면 선택한 상대의 카드를 볼 수 있습니다.

![열정관 학생의 상대 덱과 세 턴의 소환 순서](Docs/Screenshots/Opponent2.png)

상대는 경기마다 정해진 순서로 소환수를 내보내며, 마지막 턴이 지나면 첫 순서로 돌아갑니다.

카드 아래의 숫자는 한 주기 동안 그 소환수가 나오는 횟수입니다.

왼쪽에서 큰 카드를 누르거나 오른쪽에서 턴별 소환수 그림을 누르면 같은 소환수가 등장하는 턴이 강조됩니다.

아래에서는 선택한 카드의 기본 능력치와 효과, 경기별 공략을 확인할 수 있습니다.

![성운관 에이스의 세 번째 턴에 등장하는 비네스 드래곤 선택](Docs/Screenshots/Opponent3Last.png)

![카이의 네 번째 턴에 등장하는 블레이즈 에이스](Docs/Screenshots/Opponent4Last.png)

잠긴 경기에서도 상대 덱을 볼 수 있습니다.

**경기 선택으로** 또는 **Esc**로 돌아오면 직전에 선택했던 경기가 그대로 표시됩니다.

내 덱을 변경하려면 **내 덱 편성**을 누릅니다.

덱 편성에서 출전을 선택해도 먼저 경기 목록이 열립니다.

![해금 조건](Docs/Screenshots/StageLocked.png)

![고정 덱 안내](Docs/Screenshots/StageIntro.png)

### 덱 세 칸 저장과 카드 상세 편집

카드를 한 번 누르면 상세 정보를 보고 두 번 누르면 덱에 추가합니다.

덱 1~3은 처음 열 때 현재 편성을 복사합니다.

초안 저장으로 전체 편성을 보관하며 도감에서 보유 카드를 누르면 원화와 효과를 크게 봅니다.

![두 번째 덱 초안](Docs/Screenshots/DeckSlot.png)

![도감 상세](Docs/Screenshots/BookDetail.png)

![영어 덱 편성](Docs/Screenshots/DeckEN.png)

### 소환수 특징별 시너지와 발동 조건

편성 화면 하단에서 특징 문장을 누르면 현재 장수와 2장·4장 효과를 함께 봅니다.

소환수의 고유 능력에 따라 카드마다 특징이 하나씩 지정됩니다.

중복 카드를 포함해 입장할 때의 덱으로 계산하며 서로 다른 진영의 소환수도 같은 특징이면 합산됩니다.

| 특징 | 대표 소환수 | 2장 이상 | 4장 이상 추가 효과 |
| --- | --- | --- | --- |
| 교란 | 탄야, 페인트폭스 | 무작위 적 1기 위치 교란 | 배치 시 인접 적 1기 뒤로 한 칸 밀기 |
| 지원 | 플레임폭스, 오션 가디언 | 매 턴 MP 1 추가 | 지원 소환수가 피격 시 10% 확률로 회피 |
| 수호 | 아쿠아슬라임, 웨이브 가디언 | 아군 전체 재생 1 추가 | 아군 사망 시 가장 앞선 생존 아군 체력 2 회복 |
| 강습 | 블레이즈퍼피, 블레이즈 워리어 | 정산 직전 공격력이 가장 높은 생존 적에게 피해 1 | 강습 소환수 공격력 1 증가 |

진영은 도감의 소속 표시와 상점의 진영 팩·교환에 사용합니다.

두 효과는 누적되며 소환학 개론은 고정 덱으로 진행합니다.

![지원 시너지 2단계](Docs/Screenshots/Synergy.png)

![강습 시너지 1단계](Docs/Screenshots/SynergyOff.png)

### 소환수 12종과 고유 효과 추가

네 진영에 각각 여섯 종씩 총 24종이 등장합니다.

입학 카드로 기본 덱을 바꾸거나 상점에서 SR 카드를 구할 수 있습니다.

광역 공격은 주 대상의 피해를 전투 기록에 남깁니다.

![새 소환수 편성](Docs/Screenshots/NewSummons.png)

![SR 필터](Docs/Screenshots/DeckSR.png)

### 일반전 첫 손패와 재도전 섞기

소환학 개론의 첫 손패는 고정됩니다.

나머지 경기는 재도전할 때마다 덱을 다시 섞고, 첫 손패에서 원하는 카드를 한 번 교환할 수 있습니다.

### 소환수 능력과 손패 상세 보기

배치 단계에서 손패나 전장 유닛에 잠시 마우스를 올리면 효과와 기본·현재 능력치를 비교할 수 있습니다.

마나가 부족한 손패는 그림이 어두워지고 비용이 붉게 바뀝니다.

![손패 상세](Docs/Screenshots/CardTip.png)

![전장 상세](Docs/Screenshots/UnitTip.png)

### 교란 후 배치 취소와 방향 표시

교란으로 위치가 바뀐 아군을 클릭하면 배치 비용과 손패가 복구됩니다.

금색 화살표는 원래 자리에서 이동한 방향을 가리킵니다.

![교란된 아군](Docs/Screenshots/Disrupt.png)

### 첫 행동 이동 경로와 공격 대상 예고

유닛에 마우스를 올리면 선행 행동까지 반영한 첫 이동은 청록색, 공격은 주황색으로 표시됩니다.

배치 전 카드를 끄는 동안에는 예상 칸만 표시하고 마나는 쓰지 않습니다.

![이동 예상 경로](Docs/Screenshots/StepHint.png)

![공격 대상](Docs/Screenshots/AttackHint.png)

![배치 예상](Docs/Screenshots/DragHint.png)

### 아군과 적군 체력 게이지 및 피해·회복 표시

파란 막대는 아군, 붉은 막대는 적군의 남은 체력입니다.

피격과 회복 수치는 해당 행동에서 실제로 바뀐 체력만 표시합니다.

![피해 표시](Docs/Screenshots/Health.png)

![회복과 반격](Docs/Screenshots/Healing.png)

### 전투 기록과 스킬 상태 아이콘

전장 왼쪽에서 최근 행동 세 건을 확인합니다.

소환수의 상태 아이콘에 마우스를 올리면 도발이나 재생 등 적용된 효과가 표시됩니다.

![스킬과 전투 기록](Docs/Screenshots/Skills.png)

![영어 스킬 기록](Docs/Screenshots/SkillsEN.png)

### 경기 재시작과 무보상 포기

Esc로 일시정지한 뒤 같은 경기 재시작 또는 로비 복귀를 고릅니다.

두 동작 모두 확인창에서 취소할 수 있으며 중단한 경기는 정산하지 않습니다.

![재시작 확인](Docs/Screenshots/PauseRetry.png)

![경기 포기 확인](Docs/Screenshots/PauseLeave.png)

### 승패에 따른 결과와 실제 지급 보상 표시

결과창에서 양쪽 잔여 HP와 획득한 카드·골드·인장, 해금 경기를 확인합니다.

저장에 실패하면 같은 보상을 중복 지급하지 않고 다시 저장할 수 있습니다.

![일반전 패배](Docs/Screenshots/ResultLoss.png)

![카드 첫 보상](Docs/Screenshots/ResultRare.png)

![영문 결과](Docs/Screenshots/ResultEN.png)

### 입학 카드와 경기 난이도 조정 및 모의전 비교

처음에는 15종 32장을 소유하며 기본 덱 20장과 별도로 입학 선물 7종 12장을 편성할 수 있습니다.

로비에서 전투 검수 키를 누르면 두 덱의 자동 경기 216판을 비교합니다.

다음 표본을 눌러 다른 시드에서 같은 조건으로 확인할 수 있습니다.

![전투 검수](Docs/Screenshots/Balance.png)

### 카드 데이터와 능력 설명 통합

카드 ID와 등급, 능력치 및 한·영 설명을 카드 목록에서 함께 관리합니다.

목록을 읽을 때 중복 ID와 잘못된 비용·진영을 검사합니다.

## 일차별 변경 사항

| 일차 | 작업 내용 | 화면 기록 |
| --- | --- | --- |
| [15일차](https://github.com/siwoo440/Project-E/blob/eecaf0b46f1a94a8caa56a81d7c3cbe156fb7c48/README.md) | 새 게임과 기존 진행 보존, 반복 승리·패배·재도전 검증 | 시작 화면 · 배치와 자동 전투 |
| [16일차](https://github.com/siwoo440/Project-E/blob/a6b590f259db1eb859de1d20f760dd281a2c4d0b/README.md) | 카드 검색·등급 필터·덱 편성과 초안 저장 | 덱 편성 |
| [17일차](https://github.com/siwoo440/Project-E/blob/00e10c3c7d557ce8c6b63ce5566b60615016e7ae/README.md) | 진영별 효과 문턱과 평균 비용, 첫 14일의 화면 기록 추가 | 덱 편성 |
| [18일차](https://github.com/siwoo440/Project-E/blob/bc15dacd890be2bff143175399096924a275aa74/README.md) | 소환수 보유량과 중복 카드 보관·환산 | 덱 편성 · 소환수 도감 |
| [19일차](https://github.com/siwoo440/Project-E/blob/421b5f124f61027a60deaea98611a15902e465a3/README.md) | 선행 진영, 배치 취소 순서와 사망 반영, 은신과 도발 처리 | 기존 화면 유지 |
| [20일차](https://github.com/siwoo440/Project-E/blob/a991481e1afc22652fee3544afefbf61fa07f14e/README.md) | 탄야 두 장의 합체와 건너뛰기 처리 | 합체 소환 |
| [21일차](https://github.com/siwoo440/Project-E/blob/b0a4d0bc3f73837c3a80afb609e031ec6ceca0ed/README.md) | 교육용 고정 편성, 일반전 두 곳과 해금·인장 지급 | 배치와 자동 전투 · 열정관 실습전과 성운관 모의전 |
| [22일차](https://github.com/siwoo440/Project-E/blob/24d45666e990befa0f47e9cb270a9d18e373efed/README.md) | 카이의 4턴 편성과 체력 절반 전환 | 카이 보스전 |
| [23일차](https://github.com/siwoo440/Project-E/blob/7b7996ce2fc44b99e2e99d554910368431a090a5/README.md) | 새 프로필에서 네 경기 클리어 경로와 덱 수정 후 재도전 검사, 보스 체력 조정 | 덱 편성 · 카이 보스전 |
| [24일차](https://github.com/siwoo440/Project-E/blob/95597d24e6a2d9ba46ec1bf80b347e83666227ae/README.md) | 타이틀과 로비 연결 및 스테이지 잠금 검사 | 시작 화면 · 아카데미 로비 · 경기 선택 · 덱 편성 |
| [25일차](https://github.com/siwoo440/Project-E/blob/efec21ebbd110e230870932e3ea989af3417f02c/README.md) | 입학 안내부터 실습 수료까지 7단계와 로비 복습 추가 | 입학 실습 · 아카데미 로비 |
| [26일차](https://github.com/siwoo440/Project-E/blob/8f80bc985ed85d94de9fcdf036ab90f0d02e2265/README.md) | 전투·덱·도감 원화와 이동 및 합체 연출, 첫 손패와 정산 장면 추가 | 첫 손패 · 배치와 자동 전투 · 덱 편성 · 소환수 도감 · 합체 소환 · 열정관 실습전과 성운관 모의전 · 카이 보스전 · 경기 결과 |
| [27일차](https://github.com/siwoo440/Project-E/blob/26835ed597877a033ba43b78f8c2a42a8554a3c4/README.md) | 게임 설정과 일시정지, 네 가지 배경 음악 및 일곱 가지 효과음 연동 | 시작 화면 · 첫 손패 · 배치와 자동 전투 · 열정관 실습전과 성운관 모의전 · 합체 소환 · 경기 결과 · 카이 보스전 · 일시정지와 설정 |
| [28일차](https://github.com/siwoo440/Project-E/blob/4bb31e5a4eb22522ec0ae327e5a35722e676943d/README.md) | 전장 진영별 시선 보정, 교환과 720p·1080p 마우스 및 키 입력 검증 | 첫 손패 · 배치와 자동 전투 · 합체 소환 · 열정관 실습전과 성운관 모의전 · 카이 보스전 · 경기 결과 · 탄야의 밀어내기 실습 · 자동 전투 진행 · 일시정지와 설정 · 첫 손패 교환 · 영어 전투 화면 |
| [29일차](https://github.com/siwoo440/Project-E/blob/0bbdab45b3609f6a9a3bee9a01a84df2a8342dd5/README.md) | 기본 덱 네 경기, 보스 보상·교란·소멸, 백업과 지급 예외, 편성 우선순위 확인 | 아카데미 로비 · 배치와 자동 전투 · 자동 전투 진행 · 경기 결과 · 카이전 최초 승리 · 합체 소환 |
| [30일차](https://github.com/siwoo440/Project-E/blob/111769b34dc6e128a4baafb63f93f087ef530055/README.md) | Windows 64비트 0.1.0 빌드와 새 저장·수료·네 경기·재접속 검증 | 시작 화면 · 1막 완료와 이어하기 |
| [31일차](https://github.com/siwoo440/Project-E/blob/fb5bdca371abcb1436996cd6563f35bcf6c748ac/README.md) | 상단 이름표와 턴 표시 정렬, 소환수 수치의 색상 띠 제거와 검·하트 간격 확대(720p 기준 32→64px) | 첫 손패 · 배치와 자동 전투 · 자동 전투 진행 · 합체 소환 · 열정관 실습전과 성운관 모의전 · 카이 보스전 · 경기 결과 · 카이전 최초 승리 · 일시정지와 설정 · 영어 전투 화면 |
| [32일차](https://github.com/siwoo440/Project-E/blob/51d5c7e21d8cb40285023d8fd69bc293aa7671df/README.md) | 게임 화면의 숫자에 Lilita One 적용, 해상도별 수치 정렬과 가독성 검증 | 시작 화면 · 입학 실습 · 탄야의 밀어내기 실습 · 아카데미 로비 · 덱 편성 · 소환수 도감 · 경기 선택 · 첫 손패 교환 · 첫 손패 · 배치와 자동 전투 · 자동 전투 진행 · 합체 소환 · 열정관 실습전과 성운관 모의전 · 카이 보스전 · 경기 결과 · 카이전 최초 승리 · 1막 완료와 이어하기 · 일시정지와 설정 · 영어 전투 화면 |
| [33일차](https://github.com/siwoo440/Project-E/blob/2b1c24bf39594b25f7cfa2f38ac98c39d84fabc8/README.md) | 학습 안내와 실습 전장 개선, 배속 선택 강조와 720p·1080p의 체크 표시 및 화살표 위치 수정 | 입학 실습 · 탄야의 밀어내기 실습 · 일시정지와 설정 |
| [34일차](https://github.com/siwoo440/Project-E/blob/f87261a81250efcb93e3d6df1d1c5cbde0623de0/README.md) | 시작 화면과 로비·경기 선택 패널 개선, 덱 검색과 등급 필터 정리, 검색 조건 초기화 추가, 도감 카드명과 수량 정렬 | 시작 화면 · 아카데미 로비 · 덱 편성 · 소환수 도감 · 경기 선택 · 1막 완료와 이어하기 |
| [35일차](https://github.com/siwoo440/Project-E/blob/2247fd595a98898931f06393cc5bb2a676630566/README.md) | 교란 후 배치 취소와 방향 표시 | 교란된 아군 |
| [36일차](https://github.com/siwoo440/Project-E/blob/d6ee16eb5dc29ed31fef4e3e1841056c7b4aaf0f/README.md) | 일반전 첫 손패와 재도전 섞기 | 첫 손패 교환 |
| [37일차](https://github.com/siwoo440/Project-E/blob/cdc53898ad176052f086414b4e42833389a46b2b/README.md) | 경기 재시작과 무보상 포기 | 일시정지와 설정 · 재시작 확인 · 경기 포기 확인 |
| [38일차](https://github.com/siwoo440/Project-E/blob/f5fce4a5cd5399a54dd60dc690de28346aa85691/README.md) | 소환수 능력과 손패 상세 보기 | 손패 상세 · 전장 상세 |
| [39일차](https://github.com/siwoo440/Project-E/blob/4d4134f217b59c9f61f70a359ee2a3a90949eee2/README.md) | 아군과 적군 체력 게이지 및 피해·회복 표시 | 피해 표시 · 회복과 반격 · 첫 손패 · 배치 · 자동 전투 · 카이 각성 · 보스 승리 · 경기 결과 · 열정관 실습전 · 탄야 합체 · 교란 예고 · 일시정지와 설정 · 경기 포기 · 재시작 · 손패 상세 · 전장 상세 · 영어 전투 |
| [40일차](https://github.com/siwoo440/Project-E/blob/86cf1bd9d39ceab8fbb9b00395020f833b121d35/README.md) | 전투 기록과 스킬 상태 아이콘 | 스킬과 전투 기록 · 영어 스킬 기록 · 피해 표시 · 회복과 반격 · 첫 손패 · 배치 · 자동 전투 · 카이 각성 · 보스 승리 · 경기 결과 · 열정관 실습전 · 탄야 합체 · 교란 예고 · 손패 상세 · 전장 상세 · 영어 전투 |
| [41일차](https://github.com/siwoo440/Project-E/blob/e73145b40612911c687a041048baf72e6bebf426/README.md) | 첫 행동 이동 경로와 공격 대상 예고 | 이동 예상 경로 · 공격 대상 · 배치 예상 · 스킬과 전투 기록 · 영어 스킬 기록 · 회복과 반격 |
| [42일차](https://github.com/siwoo440/Project-E/blob/b7547acfe1c5a2fdb990b6d4b12b3fdeffdc7106/README.md) | 덱 세 칸 저장과 카드 상세 편집 | 덱 편성 · 두 번째 덱 초안 · 도감 상세 · 영어 덱 편성 |
| [43일차](https://github.com/siwoo440/Project-E/blob/9eed661b94275fc06ae47e95af28a25259aaee11/README.md) | 진영별 시너지 조건과 활성 효과 | 진영별 효과 · 조건 미달 · 덱 편성 · 보조 덱 · 영어 덱 편성 · 이동 예상 경로 · 공격 대상 · 전장 상세 |
| [44일차](https://github.com/siwoo440/Project-E/blob/a3f880a7aeead5bbd71523c428fcc9a9a2bddbbd/README.md) | 직접 조작하는 소환 실습 | 첫 배치 · 두 번째 소환 · 밀어내기 · 배치 취소 실습 · 시너지 실습 |
| [45일차](https://github.com/siwoo440/Project-E/blob/3f54e38b23334132e5570c073f81b7bb7d5ddb1e/README.md) | 경기별 상대 편성과 보상 미리보기 | 경기 선택 · 해금 조건 · 고정 덱 안내 |
| [46일차](https://github.com/siwoo440/Project-E/blob/4d79de3a125aaf7b4a1f660972826a180e31a216/README.md) | 승패에 따른 결과와 실제 지급 보상 표시 | 경기 결과 · 보스전 승리 · 일반전 패배 · 카드 첫 보상 · 영문 결과 |
| [47일차](https://github.com/siwoo440/Project-E/blob/5f531ff554bc7a9541e5abffe2a90542bd5bff2e/README.md) | 골드 상점과 인장 교환 | 로비 · 1막 완료 · 단품 상점 · 일반 팩 · 결제 확인 · 영문 상점 |
| [48일차](https://github.com/siwoo440/Project-E/blob/9a4a7d7a0d8e1014d7936e39fddc873a90b1175b/README.md) | 카드 데이터와 능력 설명 통합 | 화면 변경 없음 |
| [49일차](https://github.com/siwoo440/Project-E/blob/e852711489c8ced8013f7c9a26ccade591acf28e/README.md) | 소환수 12종과 고유 효과 추가 | 새 소환수 편성 · SR 필터 · 덱 편성 · 보조 덱 · 소환수 도감 · 단품 상점 · 일반 팩 · 결제 확인 · 영어 상점 · 영어 덱 편성 |
| [50일차](https://github.com/siwoo440/Project-E/blob/ac5df21d4a4f5cc1848d01479b06650820556a9f/README.md) | 입학 카드와 경기 난이도 조정 및 모의전 비교 | 전투 검수 · 덱 편성 · 보조 덱 · 열정관 실습전 · 카이 각성 · 보스 승리 · 교란 예고 · 입학 카드 편성 · 영문 결과 |
| [51일차](https://github.com/siwoo440/Project-E/blob/5cd7f8e699d5c3e601a85ecd80ec202f881343cc/README.md) | 해상도와 화면 모드 설정 | 일시정지와 설정 · 화면 설정 |
| [52일차](https://github.com/siwoo440/Project-E/blob/34b4b32f0ccd5e7411ddd18769b2c8e1e2145252/README.md) | 캠페인 저장 슬롯 세 칸과 백업 복구 | 시작 화면 · 저장 슬롯 선택 |
| [53일차](https://github.com/siwoo440/Project-E/blob/450c5c57e2e42e04d53cc890cb8c7a6cfcedc231/README.md) | 로비 업적과 상대별 초상 및 대사 | 로비와 실습 업적 · 상대별 경기 안내 · 전투와 결과의 초상 · 상점의 재화 아이콘 등 40개 화면 |
| [54일차](https://github.com/siwoo440/Project-E/blob/aea8f1d64725280ef42edadef659d4cae0aeabed/README.md) | 덱 편성 카드에 손패 디자인 적용 | 덱 편성 · 영어 덱 편성 · SR 필터 · 두 번째 덱 |
| [55일차](https://github.com/siwoo440/Project-E/blob/a90ce4b8f4e0e76da148baa85d22dfd3355118c3/README.md) | 전투 카드 더미와 소환수 특징 시너지 | 더미와 특징 설명 · 덱과 도감 · 실습 · 전투 및 결과 · 상점 · 자동 모의전 |
| [56일차](https://github.com/siwoo440/Project-E/blob/640dc6dc1b11ac9112e937f242378829690ed9f5/README.md) | 등급 글자 이미지와 카드 배지 | 덱 편성 · 소환수 도감 · 상점 · 전투 |
| [57일차](https://github.com/siwoo440/Project-E/blob/9707101286326f219190a38aab2059b91c52025a/README.md) | 소환수 원화 도감과 전장 이미지 | 원화 도감 · 소환수 상세 · 덱 편성 · 손패 · 비네스 드래곤 소환 |
| [58일차](https://github.com/siwoo440/Project-E/blob/fcbf4f09a35e9fb9e1574bc0b6cc10abade6c692/README.md) | 성운관 상대 편성과 자동 전투 화면 갱신 | 성운관 모의전 · 자동 전투 |
| [59일차](https://github.com/siwoo440/Project-E/blob/8a30401e8b8fdcaa4e0b5cd13d41c0f7c3f93eb3/README.md) | 카드 테두리와 속성 아이콘 | EX 원화 도감 · N/R/SR/SSR 테두리 · 속성 검색 · 손패와 상점 |
| [60일차](https://github.com/siwoo440/Project-E/blob/d52a465b258105c61a111628180e150544c905ec/README.md) | EX 소환수 5종 속성 확정과 번개 보석 추가 | 원화 도감 · 스파크 위스프 |
| [61일차](https://github.com/siwoo440/Project-E/blob/98461cc0de7d6b2d2e9f7b31e5a152f1c7c48f1e/README.md) | 재화와 보상 아이콘 및 카드 팩 5종 추가 | 로비 · 상점 · 도감 · 경기 상세와 정산 |
| [62일차](https://github.com/siwoo440/Project-E/blob/94060f6c693da1b648778f6433bc69463d212ace/README.md) | 전장 오른쪽에 키 이미지와 조작 안내 배치 | 배치 · 손패 · 합체 예약 |
| [63일차](https://github.com/siwoo440/Project-E/blob/9fa990f22db5ca888800262dbb6a447251e9d103/README.md) | 합체 소환 팝업 삭제와 골드 표기 통일 | 탄야 합체 전후 · 로비 · 상점 · 도감 |
| [64일차](https://github.com/siwoo440/Project-E/blob/2e1f06a08b7e88cc2d00514229eda75407e889da/README.md) | 화면 설정 뒤 전장의 조작 안내 스크린샷 갱신 | 화면 설정 · 실행 파일 변경 없음 |
| [65일차](https://github.com/siwoo440/Project-E/blob/0576cf795df8abea436314714cda4f97644693f7/README.md) | 로비 오른쪽에 재화 패널과 루미의 실습 기록 정렬 | 첫 로비 · 실습 수료 후 · 1막 완료 |
| [66일차](https://github.com/siwoo440/Project-E/blob/b4d4be7ef5b3d6078a69ea1ccf4f3dedbebafbf9/README.md) | 카드 뽑기와 버리기에 이동 및 뒤집기 연출 추가 | 첫 손패 · 턴 보충 · 무덤 더미 |
| [67일차](https://github.com/siwoo440/Project-E/blob/d627eaf410501774057fb7b42b652544268f9b05/README.md) | 조작 키 배정 설정과 키보드 이미지 152종 추가 | 설정 · 키 변경 · 전투 안내 · 전투 검수 |
| [68일차](https://github.com/siwoo440/Project-E/blob/2d64491e8697f0b843c3edce513891cf63010866/README.md) | 로비 메뉴 아이콘 6종 추가와 버튼 배치 개선 | 첫 로비 · 실습 수료 후 · 1막 완료 |
| [69일차](https://github.com/siwoo440/Project-E/blob/b52bf58ef6e1a07719f474d43e7caf391f93b248/README.md) | 소환수가 쓰러질 때 빛에서 카드로 바뀌어 무덤에 쌓이는 연출 추가 | 자동 전투 · 사망과 부활 · 무덤 더미 |
| [70일차](https://github.com/siwoo440/Project-E/blob/a06da23621cc2482e559838d546f03f59447657b/README.md) | 일곱 캐릭터의 대화창에 전용 색상과 이름표 적용 | 아카데미 로비 · 입학 실습 · 경기 선택 |
| [71일차](https://github.com/siwoo440/Project-E/blob/28fce68702ada2a7d9f2f03139d223e802785827/README.md) | 경기 선택의 상대 초상 확대와 카드 뒷면으로 여는 상대 덱 보기 추가 | 경기 선택 · 상대 덱 · 턴별 소환 순서 |
| [72일차](https://github.com/siwoo440/Project-E/blob/2c167a45a407fdc4775699861e5502567d846e14/README.md) | 덱과 도감의 정렬 기능 추가, 체력 하트로 통일 및 시너지 글자 정렬 | 덱 편성 · 소환수 도감 · 상점 · 실습 · 전투 · 상대 덱 |
| 73일차 | 덱 편성과 소환수 도감에 속성·특징 복수 선택 필터 추가 | 덱 편성 · 소환수 도감 · 카드 필터 |

## Windows 데모 0.1.0 검증

다음은 기본 덱으로 첫 교환을 건너뛴 뒤 고정된 배치 순서로 진행한 한 차례의 결과입니다.

| 경기 | 승리 턴 | 남은 체력 | 누적 골드 | 누적 인장 |
| --- | --- | --- | --- | --- |
| 소환학 개론 | 1 | 10 | 50 | 0 |
| 열정관 실습전 | 7 | 4 | 150 | 1 |
| 성운관 모의전 | 4 | 10 | 150 | 1 |
| 카이 보스전 | 7 | 4 | 375 | 2 |

### 소환수 특징 시너지 적용 전후의 자동 승률

같은 시드 100개(42~141)와 비용·공격력·비용 대비 능력치를 우선하는 세 가지 배치 방식으로 덱과 경기마다 300판씩 진행했습니다.

| 경기 | 기본 덱 진영 | 기본 덱 특징 | 혼합 덱 진영 | 혼합 덱 특징 |
| --- | --- | --- | --- | --- |
| 열정관 실습전 | 206승 (68.7%) | 215승 (71.7%) | 299승 (99.7%) | 287승 (95.7%) |
| 성운관 모의전 | 135승 (45.0%) | 146승 (48.7%) | 296승 (98.7%) | 268승 (89.3%) |
| 카이 보스전 | 56승 (18.7%) | 71승 (23.7%) | 257승 (85.7%) | 208승 (69.3%) |

혼합 덱은 규정 덱 여덟 종을 한 장씩 남기고 입학 선물 12장을 넣었습니다.

자동 배치에서 혼합 덱의 승률이 높아 실제 플레이에서 편성별 난이도를 추가로 확인해야 합니다.

### 진행과 저장 재현

Windows 플레이어를 `-projectEScreens Complete` 옵션으로 실행하면 고유한 임시 저장을 만들고 입학 실습, 19장 초안과 20장 복원, 네 경기의 첫 승리, 저장 후 재접속을 자동으로 검사합니다.

검사가 끝나면 임시 저장을 정리하고 완료된 로비 화면을 남깁니다.

### 시연 범위와 남은 검수

- 덱에 편성할 수 있는 카드 24종과 전투 중 합체하는 강화형 1종이 있습니다.
- 원화 도감에서는 미채택 후보 67종을 포함해 총 92종의 카드 그림과 전장 모습을 볼 수 있습니다.
- 입학 실습에서는 직접 소환·취소·밀어내기·덱 편성을 연습합니다.
- 소환학 개론과 자동 검수에는 고정된 순서를 사용하고 다른 경기의 손패는 입장할 때마다 새로 섞습니다.
- 메뉴와 카드명 일부를 영어로 제공합니다. 입학 실습 대사는 한국어입니다.
- 녹음 대사는 포함하지 않았습니다. 배경 음악 네 곡과 효과음 일곱 종류는 파일을 읽고 음량을 적용하는 경로를 확인했습니다.
- 1280×720과 1920×1080에서 화면과 입력 처리기를 검사했습니다. 실제 마우스와 키보드로 모든 경기를 처음부터 끝까지 플레이하는 검수는 남아 있습니다.

## 숫자 글꼴

게임 화면의 숫자에는 Juan Montoreano의 [Lilita One](https://github.com/google/fonts/tree/main/ofl/lilitaone)을 사용합니다.

[글꼴 파일](Assets/Resources/Fonts/LilitaOne-Regular.ttf)과 [SIL Open Font License 1.1 전문](Assets/StreamingAssets/Licenses/LilitaOne-OFL.txt)을 프로젝트에 포함했습니다.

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
