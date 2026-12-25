using UnityEngine; // 게임의 공통 금장 패널과 버튼을 이용한다.
using System.Linq; // 진열된 상품과 현재 선택을 연결한다.

public sealed partial class Arena // 아카데미 상점의 선택과 확인 상태를 화면에 유지한다.
{
    ShopOffer[] shopStock;ShopOffer shopSelected;ShopReceipt shopReceipt; // 진열 상품과 방금 구매한 결과를 기억한다.
    bool shopConfirm,shopFailed;int shopTeam; // 결제 검토와 오류 및 현재 진영을 분리한다.
    static readonly string[] shopKo={"일반 카드","레어 카드","일반 팩","진영 팩","진영 교환","슈퍼 레어 카드","전설 교환"}; // 상품별 한국어 명칭을 정한다.
    static readonly string[] shopEn={"Normal","Rare","Standard pack","Faction pack","Faction trade","Super Rare","Legendary trade"}; // 짧은 영문 명칭을 함께 둔다.
    static string ShopTitle(ShopOffer item) => (prefs.English?shopEn:shopKo)[(int)item.Goods]; // 설정의 표시 언어를 즉시 따른다.
    static void ShopCost(float x,float y,ShopOffer offer,bool light) // 진영 상품도 실제 결제 수단에 따라 금화와 인장을 구분한다.
    {
        bool coin=offer.Gold>0; // 가격은 상품 데이터에서 읽는다.
        Art(coin?"Icon/Gold":"Icon/Seal",new Rect(x,y-16,32,32),ScaleMode.ScaleToFit); // 목록과 구매 버튼에서 같은 아이콘을 사용한다.
        var amount=new Rect(x+32,y-20,57,40); // 수량이 아이콘을 덮지 않게 한다.
        string text=(coin?offer.Gold:offer.Seals).ToString(); // 금액을 다시 계산하지 않는다.
        if(light)Label(amount,text,18);else Ink(amount,text,18); // 선택 색상에 맞춰 명도를 바꾼다.
    }
    void OpenShop(ShopGoods item=ShopGoods.Rare,int faction=0) // 로비 진입과 구매 후 상품 갱신에 같은 경로를 사용한다.
    {
        shopTeam=faction;screen="Shop";shopConfirm=shopFailed=false;shopReceipt=null; // 이전 주문 화면의 입력 상태를 초기화한다.
        shopStock=ShopOffer.Stock().Select(g=>new ShopOffer(profile,g,faction)).ToArray(); // 상품을 바꿀 때만 화면용 자료를 만든다.
        shopSelected=shopStock.First(s=>s.Goods==item); // 진영 변경 뒤에도 살펴보던 상품을 유지한다.
    }
    void ShopCard(Card card,Rect box) // 소환수 한 장의 그림과 보유 현황을 보여 준다.
    {
        Art("Frame/Panel"+card.Rarity,box); // 원화 주위에 밝은 금장 테두리를 둔다.
        Art("Units/"+card.Art,new Rect(box.x+14,box.y+14,box.width-28,box.height-65),ScaleMode.ScaleToFit); // 잘리지 않도록 소환수의 비율을 유지한다.
        ElementIcon(new Rect(box.x+13,box.y+12,37,37),card.ElementEn); // 상점 미리보기와 구매 결과에서 속성 보석을 함께 표시한다.
        CornerGrade(new Rect(box.x+9,box.y+10,box.width-20,box.height-20),card.Rarity,35); // 단품과 구매 결과 카드에 등급을 표시한다.
        Ink(new Rect(box.x+8,box.yMax-49,box.width-16,37),card.Name,box.width<200?15:19); // 화면 폭에 맞게 이름의 크기를 조정한다.
    }
    void ShopItem() // 단품과 팩의 지급 방식 및 현재 환산 설정을 표시한다.
    {
        var selected=shopSelected;bool en=prefs.English; // 선택 상태를 이번 프레임 동안 일관되게 읽는다.
        if(selected.Team) // 선택한 진영만 지급하는 상품에 네 진영을 표시한다.
        {
            for(int index=0;index<Profile.Factions.Length;index++) // 실제 진영 표의 순서를 유지한다.
            {
                if(ChoiceButton(new Rect(516+175*index,135,167,50),Profile.Factions[index],index==shopTeam,16)){OpenShop(selected.Goods,index);Cue("01");return;} // 진영을 바꾸면 확률표도 다시 표시한다.
            }
        }
        else // 단품과 일반 팩에는 상품 분류를 표시한다.
        {
            Art("Control/Tab",new Rect(644,132,436,58));Label(new Rect(641,132,410,58),ShopTitle(selected),22); // 도감과 같은 제목 띠를 사용한다.
        }
        var c=selected.Single; // 단품과 무작위 팩을 구분한다.
        if(c!=null) // 실제 구매 대상을 결제하기 전에 확인한다.
        {
            ShopCard(c,new Rect(535,207,275,277)); // 확정 지급 카드를 크게 보여 준다.
            Ink(new Rect(827,227,359,47),TraitName(c.Trait)+"  ·  "+c.Faction,19); // 특징과 소속을 알린다.
            Ink(new Rect(827,281,359,45),"MP "+c.Cost+"     ATK "+c.Attack+"     HP "+c.Hp,20); // 전투 수치를 비교할 수 있게 한다.
            Ink(new Rect(827,334,359,45),(en?"Owned ":"보유 ")+profile.Owned(c)+(en?"   /   Deck limit ":"   /   편성 한도 ")+Profile.Limit(c),18); // 보유량과 편성 한도를 분리해 표시한다.
            bool excess=profile.ConvertExtras && profile.Owned(c)>=Profile.Limit(c); // 현재 구매가 바로 골드로 전환되는지 미리 계산한다.
            Ink(new Rect(827,388,359,65),excess?(en?"Extra copy converts to gold.":"초과 카드는 골드로 환산됩니다."):(en?"Adds one card to collection.":"보유 카드에 1장이 추가됩니다."),17); // 환산 여부를 구매 전에 알린다.
        }
        else // 팩 개봉 전에는 특정 카드 지급을 약속하지 않는다.
        {
            string pack=selected.Team?crests[shopTeam]:"Standard"; // 선택한 진영의 문장과 포장을 연결한다.
            Art("Icon/Pack"+pack,new Rect(764,193,188,184),ScaleMode.ScaleToFit); // 일반 팩과 진영 팩의 미개봉 이미지를 표시한다.
            Ink(new Rect(503,376,701,41),en?"3 random cards   ·   Repeats possible":"무작위 카드 3장   ·   같은 카드가 나올 수 있습니다",19); // 중복 가능성을 안내한다.
            GradeOdds(selected); // 실제 편성된 등급 확률을 두 자리까지 표시한다.
        }
        Ink(new Rect(505,502,714,38),(en?"Convert extras   ":"초과 카드 자동 환산   ")+(profile.ConvertExtras?"ON":"OFF"),17); // 도감에서 변경할 수 있는 처리 상태를 확인한다.
    }
    void ShopResult() // 저장이 완료된 주문의 영수증을 그린다.
    {
        var cards=shopReceipt.Cards;bool en=prefs.English; // 방금 지급한 장수와 언어를 가져온다.
        Ink(new Rect(502,148,713,58),en?"Purchase saved":"구매 및 저장 완료",26); // 완료된 결제만 성공으로 안내한다.
        for(int i=0;i<cards.Length;i++) // 각 카드의 환산 여부를 따로 보여 준다.
        {
            float x=858-cards.Length*114+i*228; // 단품과 세 장 팩을 가운데 정렬한다.
            ShopCard(cards[i],new Rect(x+8,221,212,224)); // 실물 지급과 환산 대상을 함께 보여 준다.
            int refund=shopReceipt.Refund[i]; // 해당 카드의 처리 결과만 불러온다.
            RewardEntry(x+29,new Rect(0,450,0,64),174,refund>0?"Gold":"RewardCard",refund>0?(en?"Converted +":"환산 +")+refund:(en?"Added ×1":"보유 +1"),17); // 중복 환산과 카드 획득을 각각 다른 아이콘으로 표시한다.
        }
    }
    void Shop() // 상품 탐색과 결제 재확인을 순서대로 처리한다.
    {
        if(shopStock==null)OpenShop(); // 직접 화면을 열어도 기본 진열을 준비한다.
        bool en=prefs.English;var selected=shopSelected; // 현재 주문과 설정을 읽는다.
        Art("Campus",new Rect(0,0,1280,720));Art("Frame/Archive",new Rect(17,0,1246,720)); // 덱과 도감에 쓰는 공통 패널로 이어진다.
        CampusWallet(true); // 로비와 같은 골드 및 인장 아이콘으로 주문 전후의 잔액을 표시한다.
        bool browsing=!shopConfirm && shopReceipt==null; // 주문 검토 중에는 상품을 바꾸지 않는다.
        GUI.enabled=browsing && draft==null; // 설정창이나 구매 확인이 열리면 진열대 입력을 막는다.
        for(int i=0;i<shopStock.Length;i++) // 잠금 여부와 상관없이 가격을 공개한다.
        {
            var offer=shopStock[i];float y=133+59*i;bool active=selected==offer; // 각 줄의 상품과 선택 상태를 가져온다.
            bool clicked=ChoiceButton(new Rect(76,y,385,54),"",active,17); // 선택 표시와 기존 클릭 영역을 유지한다.
            var title=new Rect(145,y,174,54); // 체크 표시와 가격 사이에 상품명을 놓는다.
            if(active)Ink(title,ShopTitle(offer),17);else Label(title,ShopTitle(offer),17); // 선택한 줄은 남색 글자로 표시한다.
            ShopCost(325,y+27,offer,!active); // 가격을 같은 열에 정렬한다.
            if(clicked){shopSelected=offer;shopFailed=false;Cue("01");} // 기존 주문 상태와 선택음을 유지한다.
        }
        int remain=3-profile.Settled.Length%3; // 다음 상품 교체까지 남은 경기 수를 구한다.
        Ink(new Rect(69,548,398,43),en?"Refresh after "+remain+" results":"정산 "+remain+"회 후 단품 교체",16); // 무승부와 포기는 제외한 주기를 표시한다.
        Fill(new Rect(487,139,2,411),new Color(.74f,.55f,.27f,.5f)); // 진열대와 상세 정보를 가른다.
        if(shopReceipt==null)ShopItem();else ShopResult(); // 상세 설명이나 완료 내역 중 하나를 그린다.
        GUI.enabled=draft==null; // 설정 메뉴가 열리지 않았을 때만 하단 동작을 받는다.
        if(shopReceipt!=null) // 구매가 끝난 뒤 확인 버튼 외에는 결제를 허용하지 않는다.
        {
            if(Button(new Rect(680,598,361,64),en?"Continue shopping":"계속 둘러보기"))OpenShop(selected.Goods,shopTeam); // 새 주문 순번으로 진열을 갱신한다.
            return; // 뒤쪽 결제 버튼을 그리지 않는다.
        }
        if(shopConfirm) // 다른 위치의 확인 버튼을 눌러야 결제가 이뤄진다.
        {
            if(shopFailed)Ink(new Rect(489,543,722,44),en?"Save failed. No charge.":"저장 실패 · 결제 금액은 차감되지 않았습니다.",18); // 결제 실패 시 금액을 차감하지 않는다.
            else // 확인 단계에서도 선택한 상품의 실제 재화를 표시한다.
            {
                Ink(new Rect(640,543,117,44),en?"Total":"결제 금액",18); // 결제 금액 안내를 가격 왼쪽에 놓는다.
                ShopCost(767,565,selected,false); // 골드 단위 문자 자리에 금화 또는 인장과 수량을 표시한다.
                Ink(new Rect(871,543,220,44),en?"Confirm order?":"주문을 확정할까요?",18); // 가격과 확인 문구가 겹치지 않도록 분리한다.
            }
            if(Button(new Rect(97,601,330,62),en?"Cancel":"취소")){shopConfirm=false;shopFailed=false;} // 취소는 결제와 저장을 수행하지 않는다.
            if(Button(new Rect(552,601,292,62),en?"Confirm order":"구매 확정"))shopFailed=capturing || !profile.Buy(selected,SavePath,out shopReceipt); // 실제 플레이의 확인 동작에서만 결제한다.
            return; // 일반 구매 버튼과 중복 클릭되지 않게 한다.
        }
        if(Button(new Rect(91,604,353,60),en?"Lobby":"로비"))screen="Lobby"; // 로비로 복귀한다.
        if(Button(new Rect(534,604,268,60),en?"Collection":"소환수 도감",19))screen="Collection"; // 구매 카드와 환산 설정을 확인한다.
        if(selected.CanBuy(profile)) // 구매 가능한 경우에만 확인 창을 연다.
        {
            if(Button(new Rect(850,604,342,60),"",19))shopConfirm=true; // 구매 확정 전 금액을 확인할 수 있게 한다.
            Label(new Rect(901,604,131,60),en?"Review":"구매하기",19); // 버튼 안에서 금액과 제목을 나눠 배치한다.
            ShopCost(1041,634,selected,true); // 클릭할 상품과 같은 가격을 표시한다.
        }
        else // 부족한 재화 또는 해금 조건을 밝은 상태판에 표시한다.
        {
            bool boss=selected.Goods==ShopGoods.Legendary; // 진영과 전설 상품의 해금 스테이지를 구별한다.
            string locked=boss?(en?"Defeat Kai to unlock":"카이전 승리 후 해금"):(en?"Clear Training to unlock":"열정관 실습전 승리 후 해금"); // 먼저 마칠 스테이지를 안내한다.
            string low=selected.Seals>0?(en?"Not enough seals":"인장이 부족합니다"):(en?"Not enough gold":"골드가 부족합니다"); // 부족한 결제 재화를 구별한다.
            var area=new Rect(850,604,342,60);Art("Control/ListRow",area);Ink(area,selected.Locked(profile)?locked:low,17); // 클릭할 수 없는 상태를 설명으로 대체한다.
        }
    }
}
