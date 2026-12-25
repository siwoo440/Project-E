using UnityEngine; // 게임의 공통 버튼과 등급 원화를 사용한다.
using System.Linq; // 현재 검색 결과와 도감 목록만 정렬한다.

public sealed partial class Arena // 편성 데이터와 별개로 화면에 적용한 정렬 조건을 보관한다.
{
    struct ListingOrder // 두 화면의 정렬 상태가 서로 덮어쓰지 않게 분리한다.
    {
        public CardOrder.Mode Mode; // 카드의 기본 속성 중 비교할 항목이다.
        public bool Descending; // 큰 값부터 표시할지 구분한다.
    }
    ListingOrder deckOrder,bookOrder,pendingOrder; // 확인 전에는 임시 선택만 바꾼다.
    int bookFilter;bool orderOpen; // 도감 등급과 정렬 창의 상태를 구분한다.
    static readonly string[] orderKo={"등록순","이름순","코스트순","공격력순","체력순","등급순"}; // 카드의 수치와 같은 명칭을 사용한다.
    static readonly string[] orderEn={"Default","Name","Cost","Attack","Health","Rarity"}; // 영문 화면에서 한글이 섞이지 않게 한다.
    static readonly string[] orderArt={"Deck","MenuAlbum","MP","Attack","HP","GradeSSR"}; // 정렬 기준을 마나와 검, 빨간 하트로 구분한다.
    static string OrderName(CardOrder.Mode mode)=>(prefs.English?orderEn:orderKo)[(int)mode]; // 메뉴와 적용된 상태의 이름을 공유한다.
    Card[] VisibleDeckCards()=>CardOrder.Sort(Card.All.Where(Matches),deckOrder.Mode,deckOrder.Descending,prefs.English); // 보유 카드에만 검색과 등급 조건을 적용한 뒤 정렬한다.
    Card[] VisibleBookCards() // 도감의 등급 필터는 덱 검색 조건과 별도로 유지한다.
    {
        var items=Card.All.Where(c=>MatchesBook(c,bookFilters)); // 미획득 카드의 등급 표시를 유지한다.
        var sorted=CardOrder.Sort(items,bookOrder.Mode,bookOrder.Descending,prefs.English); // 이름은 표시 언어로 비교한다.
        return bookOrder.Mode==CardOrder.Mode.Registration?sorted:sorted.OrderBy(c=>profile.Owned(c)==0).ToArray(); // 정보가 가려진 항목은 정렬한 카드 뒤에서 보여 준다.
    }
    void GradeFilters(float x,ref int grade) // 덱 편성과 도감에서 같은 등급 로고를 사용한다.
    {
        for(int i=0;i<rarity.Length;i++) // 실제로 보유할 수 있는 등급만 나열한다.
        {
            var slot=new Rect(x+62*i,49,60,44); // 검색창과 정렬 버튼 사이에 다섯 칸을 둔다.
            bool chosen=grade==i; // 현재 등급을 색과 체크 표시로 알린다.
            string title=i==0?(prefs.English?"All":"전체"):""; // 전체 버튼만 문자로 표시한다.
            if(ChoiceButton(slot,title,chosen,15) && !chosen) // 다른 등급을 고르면 첫 페이지부터 보여 준다.
            {
                grade=i;Cue("01"); // 선택한 필터만 바꾼다.
                if(screen=="Collection")bookPage=0;else{focused=lastCard=null;deckPage=0;synergyTab=-1;} // 이전 목록의 두 번 누르기를 이어받지 않는다.
            }
            if(i>0)Grade(new Rect(slot.x+(chosen?20:5),ButtonFace(slot).y+8,chosen?35:50,27),rarity[i]); // 등급 로고와 체크가 겹치지 않게 한다.
        }
    }
    void ResetListingOrder() // 다른 저장 슬롯에서 이전 플레이어의 정렬 조건이 남지 않게 한다.
    {
        deckFilters=bookFilters=pendingFilter=default;filterOpen=false; // 다른 프로필에 필터 설정을 넘기지 않는다.
        deckOrder=bookOrder=pendingOrder=default;bookFilter=0;orderOpen=false; // 기본 등록순과 전체 등급을 복원한다.
    }
    void OpenOrder() // 변경 전의 상태를 임시로 복사한다.
    {
        pendingOrder=screen=="Deck"?deckOrder:bookOrder;orderOpen=true;lastCard=null; // 열람 중에는 카드를 덱에 추가하지 않는다.
    }
    void ApplyOrder() // 목록의 화면 순서만 조정한다.
    {
        if(screen=="Deck"){deckOrder=pendingOrder;deckPage=0;focused=lastCard=null;synergyTab=-1;} // 첫 번째 결과의 상세 보기를 함께 갱신한다.
        else{bookOrder=pendingOrder;bookPage=0;} // 도감에서는 처음 페이지로 돌아간다.
        orderOpen=false; // 확인한 조건을 다음 프레임에 표시한다.
    }
    static void OrderGlyph(Rect area,bool descending,Color tone) // 정렬된 가로줄과 화살표로 방향을 함께 표시한다.
    {
        var saved=GUI.matrix; // 해상도에 따른 화면 변환을 보존한다.
        GUI.matrix=saved*Matrix4x4.TRS(area.position,Quaternion.identity,new Vector3(area.width/28,area.height/24,1)); // 작은 아이콘을 그릴 기준 좌표를 잡는다.
        for(int i=0;i<3;i++)Fill(new Rect(0,3+i*8,descending?15-i*4:7+i*4,3),tone); // 수치의 변화 방향에 맞춰 길이를 조절한다.
        Fill(new Rect(21,3,3,19),tone); // 화살표 기둥을 그린다.
        float tip=descending?21:3; // 방향에 맞춰 꼭짓점을 선택한다.
        GUI.matrix=Diagonal(new Vector2(22.5f,tip)); // 직각의 두 선을 기울여 화살촉을 만든다.
        Fill(new Rect(descending?-9:-1.5f,-1.5f,10.5f,3),tone); // 한쪽 날개를 그린다.
        Fill(new Rect(-1.5f,descending?-9:-1.5f,3,10.5f),tone); // 양쪽 선을 이어 준다.
        GUI.matrix=saved; // 다음 버튼의 위치를 복원한다.
    }
    void OrderButton(Rect box,ListingOrder order) // 목록 머리글에 정렬 상태를 표시한다.
    {
        bool active=order.Mode!=CardOrder.Mode.Registration || order.Descending; // 기본값과 변경한 값을 구분한다.
        var face=ButtonFace(box);Art(active?"Control/Selected":"Blue",face); // 설정이 적용된 동안 금색으로 유지한다.
        OrderGlyph(new Rect(face.x+19,face.center.y-10,24,20),order.Descending,active?navy:Color.white); // 목록을 보는 동안에도 방향을 확인할 수 있다.
        var label=new Rect(face.x+46,face.y,face.width-61,face.height); // 기호 오른쪽에 기준을 배치한다.
        string title=active?OrderName(order.Mode):(prefs.English?"Sort":"정렬"); // 처음 들어올 때 버튼의 용도를 쉽게 찾게 한다.
        if(active)Ink(label,title,16);else Label(label,title,17); // 선택 색상에 맞춰 명암을 조절한다.
        if(GUI.Button(box,"",GUIStyle.none)){GUI.FocusControl(null);OpenOrder();Cue("01");} // 검색어를 유지한 채 키보드 초점만 해제한다.
    }
    void OrderDialog() // 카드 편집 없이 기준과 방향을 함께 선택하는 창을 띄운다.
    {
        bool en=prefs.English;var panel=new Rect(309,90,662,540); // 화면 가운데에 정렬 창을 배치한다.
        var e=Event.current; // 창 밖을 누르면 기존 상태로 돌아간다.
        if(e.type==EventType.MouseDown && !panel.Contains(e.mousePosition)){orderOpen=false;e.Use();return;} // 아래의 카드에 입력을 전달하지 않는다.
        Fill(new Rect(0,0,1280,720),new Color(.018f,.045f,.13f,.63f)); // 뒤에 있는 덱 목록을 어둡게 한다.
        Art("Frame/Lesson",panel); // 도감과 실습의 금장 패널을 재사용한다.
        Label(new Rect(430,114,420,60),en?"Sort cards":"카드 정렬",26); // 제목을 남색 띠에 맞춘다.
        for(int i=0;i<orderKo.Length;i++) // 세 열에 두 줄로 정렬 기준을 배치한다.
        {
            var mode=(CardOrder.Mode)i;bool selected=pendingOrder.Mode==mode; // 확인 전까지 임시 기준에만 강조색을 적용한다.
            var box=new Rect(354+i%3*194,205+i/3*75,184,63);var face=ButtonFace(box); // 선택 영역과 떠오르는 버튼 그림을 구분한다.
            Art(selected?"Control/Selected":"Blue",face); // 현재 선택한 기준은 금색으로 표시한다.
            Art("Icon/"+orderArt[i],new Rect(face.x+24,face.y+13,38,37),ScaleMode.ScaleToFit); // 각 카드의 실제 능력치 아이콘을 재사용한다.
            var text=new Rect(face.x+63,face.y,102,face.height); // 이름과 그림의 간격을 일정하게 둔다.
            if(selected)Ink(text,OrderName(mode),18);else Label(text,OrderName(mode),18); // 선택해도 이름은 같은 위치에 유지한다.
            if(GUI.Button(box,"",GUIStyle.none)){pendingOrder.Mode=mode;Cue("01");} // 정렬 방향은 항목을 바꿔도 보존한다.
        }
        Fill(new Rect(357,365,566,2),new Color(.73f,.52f,.26f,.64f)); // 목록의 기준과 방향을 구분한다.
        for(int i=0;i<2;i++) // 오름차순과 내림차순을 따로 선택한다.
        {
            bool desc=i==1;bool selected=desc==pendingOrder.Descending; // 방향은 한 번에 하나만 활성화한다.
            var box=new Rect(363+i*283,388,271,60); // 같은 크기의 방향 버튼을 만든다.
            string label=desc?(en?"Descending":"내림차순"):(en?"Ascending":"오름차순"); // 수치와 이름 모두에 맞는 문구를 쓴다.
            if(ChoiceButton(box,label,selected,18)){pendingOrder.Descending=desc;Cue("01");} // 목록 적용 전에 방향을 정한다.
            OrderGlyph(new Rect(box.x+210,ButtonFace(box).y+19,25,22),desc,selected?navy:Color.white); // 방향 화살표를 제목 오른쪽에 둔다.
        }
        string hint=en?"Sorting only changes the list you see.":"목록에 보이는 순서만 바뀌며 덱 구성은 유지됩니다."; // 실제 카드 순서가 달라지지 않음을 안내한다.
        Ink(new Rect(366,457,548,42),hint,16); // 설명과 확인 버튼 사이에 여백을 둔다.
        if(Button(new Rect(354,518,179,62),en?"Reset":"초기화",18)){pendingOrder=default;ApplyOrder();return;} // 검색어와 등급을 그대로 둔 채 정렬만 복원한다.
        if(Button(new Rect(544,518,178,62),en?"Cancel":"취소",18)){orderOpen=false;return;} // 변경 전의 목록으로 돌아간다.
        if(Button(new Rect(733,518,192,62),en?"Apply":"적용",19))ApplyOrder(); // 선택한 목록에서만 정렬을 수행한다.
    }
}
