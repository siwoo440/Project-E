using UnityEngine; // 덱 편집 조작을 제공한다.
using System.Linq; // 조건에 맞는 카드만 나열한다.
public sealed partial class Arena // 덱 편성 화면을 제공한다.
{
    int filter; string query=""; // 등급 필터와 이름 검색을 저장한다.
    static readonly string[] rarity={"","N","R","SSR"}; // 전체와 카드 데이터에 있는 세 가지 등급을 같은 순서로 사용한다.
    static readonly string[] crests={"Passion","Nebula","Tide","Legacy"}; // 진영 표시 순서에 맞춘 문장 이름을 기억한다.
    GUIStyle searchStyle; // 검색창에 쓸 글꼴과 여백을 유지한다.
    void DeckSearch() // 검색과 등급 조작을 패널 상단에 한 줄로 정리한다.
    {
        Label(new Rect(488,44,103,54),"카드 검색",18); // 왼쪽 별 장식과 검색창 사이에 제목을 둔다.
        var field=new Rect(596,47,264,48); // 입력란의 외곽을 머리글 중앙에 맞춘다.
        Art("Control/ListRow",field); // 기본 입력칸 뒤에 밝은 테두리 원화를 표시한다.
        if(searchStyle==null) // 검색창을 처음 그릴 때 글꼴과 정렬을 정한다.
        {
            searchStyle=new GUIStyle(GUIStyle.none){font=GUI.skin.font,fontSize=17,alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip}; // 긴 검색어는 입력칸 안에서만 이동한다.
            searchStyle.normal.textColor=searchStyle.hover.textColor=searchStyle.focused.textColor=searchStyle.active.textColor=navy; // 포커스에 관계없이 글씨 색을 유지한다.
        }
        var cursor=GUI.skin.settings.cursorColor;GUI.skin.settings.cursorColor=navy; // 밝은 바탕에 맞춰 입력 커서를 짙게 표시한다.
        query=GUI.TextField(new Rect(field.x+13,field.y+6,202,36),query,24,searchStyle); // 한글과 영문 검색어를 받는다.
        GUI.skin.settings.cursorColor=cursor; // 다른 입력칸의 설정을 복구한다.
        if(query.Length>0) // 검색 중에만 지우기 버튼을 제공한다.
        {
            var clear=new Rect(field.xMax-44,field.y+6,36,36);Ink(clear,"×",22); // 검색어 오른쪽에 지우기 기호를 둔다.
            if(GUI.Button(clear,"",GUIStyle.none)){query="";GUI.FocusControl(null);Cue("01");} // 등급을 유지하고 이름 조건만 해제한다.
        }
        for(int i=0;i<rarity.Length;i++) // 세 가지 등급과 전체 보기를 제공한다.
        {
            var slot=new Rect(873+81*i,49,78,44); // 선택 항목의 클릭 범위가 서로 닿지 않도록 한다.
            string title=i==0?(prefs.English?"All":"전체"):rarity[i]; // 등급 자체는 두 언어가 같은 이름을 사용한다.
            if(ChoiceButton(slot,title,filter==i,15) && filter!=i){filter=i;Cue("01");} // 선택한 등급에만 금색과 체크를 남긴다.
        }
    }
    bool Matches(Card card) // 보유량과 등급을 먼저 확인한 뒤 이름을 비교한다.
    {
        if(profile.Owned(card)==0 || filter!=0 && card.Rarity!=rarity[filter])return false; // 미보유 카드와 다른 등급을 숨긴다.
        return card.Name.Contains(query) || card.English.IndexOf(query,System.StringComparison.OrdinalIgnoreCase)>=0; // 영문 대소문자를 구분하지 않는다.
    }
    void CardBrowser() // 편성에 사용할 수 있는 소환수를 최대 네 열로 배치한다.
    {
        var cards=Card.All.Where(Matches).ToArray(); // 검색 결과 수에 맞춰 각 카드의 높이를 결정한다.
        if(cards.Length==0) // 빈 목록에는 조건을 다시 선택하는 방법을 안내한다.
        {
            Art("Icon/Deck",new Rect(813,198,64,64),ScaleMode.ScaleToFit); // 빈 목록의 중앙에 카드 아이콘을 그린다.
            Ink(new Rect(492,266,706,55),prefs.English?"No cards match your search.":"조건에 맞는 카드가 없습니다.",21); // 이름과 등급 조건이 모두 적용됨을 알린다.
            if(Button(new Rect(726,328,238,54),prefs.English?"Clear filters":"검색 조건 초기화",17)){filter=0;query="";GUI.FocusControl(null);} // 보유 카드 전체를 다시 보여 준다.
            return; // 빈 목록에는 카드 입력 영역을 만들지 않는다.
        }
        bool compact=cards.Length>8;int pitch=compact?111:166; // 세 번째 행이 필요할 때만 카드를 줄인다.
        for(int i=0;i<cards.Length;i++) // 결과 수에 상관없이 같은 네 열을 사용한다.
        {
            var box=new Rect(451+i%4*199,130+i/4*pitch,190,pitch-7); // 마지막 카드도 진영 표시 위에 놓는다.
            var face=ButtonFace(box);Art("Frame/Panel",face); // 카드에 마우스를 올리면 금테까지 함께 움직인다.
            float textY=face.yMax-(compact?32:44); // 아래쪽에 카드명 한 줄을 확보한다.
            var c=cards[i]; // 원화와 입력이 동일한 카드를 참조한다.
            Art("Units/"+c.Art,new Rect(face.x+8,face.y+7,86,textY-face.y-5),ScaleMode.ScaleToFit); // 원래 소환수 비율을 유지한다.
            Ink(new Rect(face.x+89,face.y+7,88,textY-face.y-7),c.Faction+" · "+c.Rarity+"\nMP "+c.Cost+"   +",compact || c.Rarity=="SSR"?13:14); // 세 글자 등급에도 테두리와 글자 사이에 여백을 둔다.
            Ink(new Rect(face.x+5,textY,180,compact?24:34),c.Name,compact?15:17); // 긴 명칭도 카드 아래에 한 줄로 표시한다.
            if(GUI.Button(box,"",GUIStyle.none))profile.Change(c,1); // 덱 한도 안에서 한 장 추가한다.
        }
    }
    void DeckList() // 왼쪽 장부에 덱 구성과 평균 마나를 표시한다.
    {
        Label(new Rect(50,37,326,68),"현재 덱    "+profile.Deck.Length+"/20",26); // 머리글에서 편성 수와 최대 장수를 알린다.
        var listed=Card.All.Where(c=>profile.Count(c)>0).ToArray(); // 한 장이라도 편성한 종류만 모은다.
        int height=408/Mathf.Max(8,listed.Length); // 기본 여덟 종류의 높이를 상한으로 삼아 열두 종류까지 한 화면에 담는다.
        for(int row=0;row<listed.Length;row++) // 편성한 항목만 빈줄 없이 이어서 그린다.
        {
            var c=listed[row];var button=new Rect(36,128+height*row,354,height); // 초상과 글자의 정렬 기준을 정한다.
            Art("Control/ListRow",button); // 클릭할 수 있는 카드 행을 표시한다.
            Art("Units/"+c.Art,new Rect(45,button.y+3,48,height-6),ScaleMode.ScaleToFit); // 편성한 카드의 초상을 왼쪽에 둔다.
            Ink(new Rect(93,button.y,189,height),c.Name,16); // 명칭의 길이가 달라도 오른쪽 숫자 위치를 유지한다.
            Ink(new Rect(284,button.y,59,height),"× "+profile.Count(c),16); // 덱에 들어 있는 장수를 맞춰 표시한다.
            Ink(new Rect(345,button.y,36,height),"−",19); // 한 장을 뺄 수 있는 행임을 안내한다.
            if(GUI.Button(button,"",GUIStyle.none))profile.Change(c,-1); // 한 장씩 편성에서 뺀다.
        }
        Fill(new Rect(43,550,340,2),new Color(.74f,.55f,.27f,.62f)); // 목록과 비용 사이를 구분한다.
        Art("Icon/MP",new Rect(92,563,29,33),ScaleMode.ScaleToFit); // 비용과 동일한 마나 아이콘을 사용한다.
        Ink(new Rect(123,557,209,44),"평균 비용  "+profile.Average.ToString("0.0"),19); // 현재 카드 구성의 평균 비용을 표시한다.
        if(Button(new Rect(53,610,320,57),"소환수 도감",19))screen="Collection"; // 덱 구성에서 도감으로 바로 이동한다.
    }
    void SynergyRow() // 네 진영이 얻은 효과를 단계별로 나란히 배치한다.
    {
        Fill(new Rect(462,475,762,2),new Color(.74f,.55f,.27f,.62f)); // 카드와 시너지 영역을 나눈다.
        for(int i=0;i<Profile.Factions.Length;i++) // 각 진영의 실제 편성 수로 활성 단계를 구한다.
        {
            var faction=Profile.Factions[i];int tier=profile.Tier(faction); // 같은 진영의 카드 장수를 규칙에 따라 센다.
            float x=451+199*i; // 카드 열과 문장의 간격을 맞춘다.
            Art("Control/ListRow",new Rect(x,489,190,79)); // 밝은 바탕에 진영별 정보 칸을 나눈다.
            Art("Faction/"+crests[i],new Rect(x+12,503,45,51),ScaleMode.ScaleToFit); // 진영 고유 색상의 문장을 그린다.
            Ink(new Rect(x+55,495,127,29),faction,16); // 진영 이름을 문장 오른쪽에 표시한다.
            Ink(new Rect(x+55,524,127,32),tier==2?"◆ 2장   ◆ 4장":tier==1?"◆ 2장   ◇ 4장":"◇ 2장   ◇ 4장",15); // 효과가 열린 단계의 마름모만 채운다.
        }
    }
    void Builder() // 편성 목록과 선택 가능한 카드가 같은 디자인의 두 패널을 사용한다.
    {
        Art("Campus",new Rect(0,0,1280,720)); // 덱 편성실의 배경을 그린다.
        Art("Frame/Archive",new Rect(3,0,420,720)); // 고정 폭 장부에 현재 덱을 둔다.
        Art("Frame/Archive",new Rect(415,0,860,720)); // 넓은 패널에 검색과 카드 목록을 둔다.
        DeckList();DeckSearch();CardBrowser();SynergyRow(); // 같은 프레임에 편성과 진영 효과를 함께 갱신한다.
        if(Button(new Rect(466,609,236,58),"초안 저장",19)) // 20장 미만의 덱도 초안으로 저장한다.
        {
            try{profile.Save(SavePath);saveError="저장 완료";}catch(System.Exception){saveError="저장 실패";} // 저장 결과를 표시한다.
        }
        Ink(new Rect(516,570,658,34),saveError,16); // 하단 버튼과 분리한 줄에 상태를 표시한다.
        if(Button(new Rect(727,609,236,58),"로비",19))screen="Lobby"; // 덱 편집 후 로비로 돌아간다.
        GUI.enabled=profile.ValidDeck && draft==null; // 출전할 수 있는 20장만 허용한다.
        if(Button(new Rect(988,609,236,58),"출전",19)){try{profile.Save(SavePath);OpenGame();}catch(System.Exception){saveError="저장 실패";}} // 덱을 저장한 뒤 전투로 이동한다.
        GUI.enabled=draft==null; // 설정이 열려 있으면 다른 입력을 계속 막는다.
    }
}
