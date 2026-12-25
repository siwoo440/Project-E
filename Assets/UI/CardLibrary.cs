using UnityEngine; // 덱과 도감의 카드 상세 및 페이지 이동을 처리한다.
public sealed partial class Arena // 현재 편성한 덱과 보유 카드를 구분한다.
{
    int deckPage,bookPage,listPage;Card focused,opened,lastCard;float lastClick; // 화면별 페이지와 마지막으로 선택한 카드를 보관한다.
    string lastQuery="";int lastFilter; // 조건이 변경되면 첫 페이지부터 표시한다.
    void Browse(ref int number,int total,float x,float y,float width) // 모든 페이지를 처음부터 끝까지 열람할 수 있게 한다.
    {
        number=Mathf.Clamp(number,0,total-1);if(total<=1)return; // 목록이 줄었을 때 마지막 페이지를 넘지 않는다.
        if(Button(new Rect(x,y,54,37),"<",16))number=(number+total-1)%total; // 이전 페이지로 이동한다.
        Ink(new Rect(x+55,y,width-110,37),(number+1)+" / "+total,16); // 현재와 전체 페이지 수를 안내한다.
        if(Button(new Rect(x+width-54,y,54,37),">",16))number=(number+1)%total; // 다음 페이지로 이동한다.
    }
    void PickCard(Card c) // 두 번째 클릭은 기존 덱 규칙 안에서 한 장만 더한다.
    {
        focused=c;float now=Time.unscaledTime; // 실시간 간격으로 두 번 누름을 구분한다.
        if(c==lastCard && now-lastClick<=.36f){AddFocused();lastCard=null;return;} // 같은 카드만 연속 선택으로 인정한다.
        lastCard=c;lastClick=now;saveError="";Cue("01"); // 한 번 누르면 카드 정보를 바꾼다.
    }
    void AddFocused() // 보유 수량과 편성 상한을 넘는 경우 원인을 알려 준다.
    {
        bool en=prefs.English; // 선택 언어로 편성 결과를 표시한다.
        if(profile.Change(focused,1)){saveError=en?"Card added":"한 장을 추가했습니다.";Cue("02");return;} // 정상 추가 시 한 번만 안내한다.
        saveError=profile.Deck.Length>=20?(en?"Remove a card from your deck first.":"20장 덱입니다. 왼쪽에서 한 장을 먼저 빼세요."):(en?"Owned copies or card limit reached.":"보유 수량 또는 카드별 편성 한도에 도달했습니다.");Cue("04"); // 실패한 조건을 안내한다.
    }
    static void InfoText(Rect r,Card c,int size) // 가로폭을 넘는 효과 설명에 자동 줄바꿈을 적용한다.
    {
        var style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true}; // 여러 줄도 중앙에 맞춘다.
        var content=new GUIContent(CardInfo.Skill(c,prefs.English)); // 상세 정보의 원본을 공통으로 쓴다.
        while(style.fontSize>12 && style.CalcHeight(content,r.width)>r.height)style.fontSize--; // 긴 영문 설명을 영역 안에 넣는다.
        style.normal.textColor=navy;style.hover.textColor=navy;GUI.Label(r,content,style); // 밝은 바탕에 어두운 색으로 표시한다.
    }
    void DetailPanel(Card c) // 선택한 카드의 원화와 사용 조건을 한눈에 보인다.
    {
        bool en=prefs.English; // 한글과 영어를 전환한다.
        Art("Frame/Panel"+c.Rarity,new Rect(949,126,294,346)); // 검색 결과 오른쪽에 전용 상세판을 배치한다.
        Art("Control/Tab",new Rect(964,141,259,42));Label(new Rect(967,141,237,42),c.Name,17); // 카드 이름을 강조한다.
        Art("Units/"+c.Art,new Rect(974,194,106,85),ScaleMode.ScaleToFit); // 카드 그림의 비율을 보존한다.
        Ink(new Rect(1076,189,77,33),TraitName(c.Trait),15); // 특징명과 등급을 한 줄로 정렬한다.
        Grade(new Rect(1155,190,59,29),c.Rarity); // 선택한 소환수의 등급을 표시한다.
        ElementIcon(new Rect(1095,220,28,28),c.ElementEn); // 특징 아래에 소환수의 속성 보석을 표시한다.
        Ink(new Rect(1126,219,88,30),(en?"Cost ":"코스트 ")+c.Cost,15); // 속성과 소환 마나를 분리한다.
        Mark(1084,253,"Attack",c.Attack.ToString());Mark(1150,253,"HP",c.Hp.ToString()); // 기본 전투 수치를 나란히 배치한다.
        Fill(new Rect(975,289,243,2),new Color(.74f,.55f,.27f,.62f)); // 고유 효과를 구분한다.
        InfoText(new Rect(970,295,252,69),c,15); // 영문명과 효과가 긴 카드도 읽을 수 있게 한다.
        Ink(new Rect(966,361,260,37),(en?"Owned ":"보유 ")+profile.Owned(c)+(en?"   Deck ":"    편성 ")+profile.Count(c)+"/"+Profile.Limit(c),15); // 보유량과 덱 안의 수량을 함께 안내한다.
        if(Button(new Rect(983,405,225,47),en?"+ Add card":"+ 덱에 추가",17))AddFocused(); // 현재 선택한 카드를 한 장 편성한다.
    }
    static void NamedStats(Rect line,Card c,int size) // 상세 카드에서는 아이콘의 뜻을 알 수 있도록 각 수치와 이름을 나란히 표시한다.
    {
        bool en=prefs.English;float w=line.width/3; // 세 능력치를 같은 폭으로 정렬한다.
        for(int i=0;i<3;i++) // 코스트와 공격력, 체력 순서를 모든 창에서 유지한다.
        {
            string icon=i==0?"MP":i==1?"Attack":"HP"; // 실제 아이콘 파일을 선택한다.
            string name=i==0?(en?"Cost":"코스트"):i==1?(en?"Attack":"공격력"):(en?"Health":"체력"); // 언어에 맞춘 전체 이름을 쓴다.
            int value=i==0?c.Cost:i==1?c.Attack:c.Hp; // 전투 보정 전의 카드값을 표시한다.
            float x=line.x+w*i;Art("Icon/"+icon,new Rect(x+5,line.center.y-13,26,26),ScaleMode.ScaleToFit); // 각 항목 앞에 해당 아이콘을 둔다.
            Ink(new Rect(x+31,line.y,w-34,line.height),name+" "+value,size); // 하트와 숫자가 떨어져 보이지 않게 한다.
        }
    }
    void InspectBook() // 도감에 등록된 카드를 크게 살펴본다.
    {
        bool en=prefs.English;var c=opened; // 등록된 카드만 이 화면으로 연결한다.
        Fill(new Rect(0,0,1280,720),new Color(.02f,.04f,.12f,.57f)); // 아래 카드 목록을 흐리게 한다.
        Art("Frame/Lesson",new Rect(344,39,592,643));Label(new Rect(420,77,440,54),c.Name,25); // 이름을 크게 나타낸다.
        ArtPair(new Rect(436,155,184,184),new Rect(661,155,184,184),c.Art,c.Rarity); // 카드 그림 옆에 같은 소환수의 전장 모습을 보여 준다.
        Ink(new Rect(432,344,255,44),c.Faction+"   ·   "+TraitName(c.Trait),20); // 소속과 특징은 글자로 표시한다.
        ElementIcon(new Rect(710,346,39,39),c.ElementEn); // 속성을 등급 옆에 같은 크기로 배치한다.
        Grade(new Rect(791,347,77,37),c.Rarity); // 도감 상세 화면에 크게 표시한다.
        NamedStats(new Rect(405,394,470,43),c,18); // 상점과 도감에서 같은 체력 아이콘과 이름을 쓴다.
        InfoText(new Rect(404,444,472,80),c,19); // 실제 전투 규칙을 설명한다.
        if(Button(new Rect(474,558,332,64),en?"Back to collection":"도감으로",19))opened=null; // 같은 페이지로 돌아간다.
    }
}
