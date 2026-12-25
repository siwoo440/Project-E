using UnityEngine; // 목록 상단의 필터 버튼과 결과 안내를 그린다.

public sealed partial class Arena // 덱 편성과 소환수 도감의 필터 상태를 분리한다.
{
    CardFilter deckFilters,bookFilters,pendingFilter; // 임시 조건을 적용하기 전까지 두 화면의 목록은 그대로 둔다.
    bool filterOpen; // 설정이나 정렬 창과 필터 입력이 겹치지 않도록 한다.
    bool MatchesBook(Card card,CardFilter choices) // 도감에서는 보유 여부와 상관없이 해당하는 카드 종류를 센다.
    {
        return (bookFilter==0 || card.Rarity==rarity[bookFilter]) && choices.Matches(card); // 등급과 속성 및 특징을 모두 만족해야 한다.
    }
    int FilterResultCount(CardFilter candidate) // 확인 버튼을 누르기 전에도 실제 목록과 같은 결과 수를 보여 준다.
    {
        int count=0;bool deck=screen=="Deck"; // 현재 보고 있는 목록을 기준으로 계산한다.
        foreach(var c in Card.All)if(deck?MatchesDeck(c,candidate):MatchesBook(c,candidate))count++; // 같은 종류를 여러 장 보유해도 한 번만 센다.
        return count; // 빈 조합도 그대로 알려 준다.
    }
    void OpenFilters() // 마지막으로 확정한 조건에서 편집을 이어 간다.
    {
        pendingFilter=screen=="Deck"?deckFilters:bookFilters; // 다른 목록의 조건을 가져오지 않는다.
        lastCard=null;filterOpen=true; // 이전 클릭을 새 카드의 두 번 누르기로 처리하지 않는다.
    }
    void ApplyFilters() // 사용자가 확정한 화면에서만 결과를 갱신한다.
    {
        if(screen=="Deck") // 보유 목록의 상세 카드를 첫 결과에 맞춘다.
        {
            deckFilters=pendingFilter;deckPage=0;focused=lastCard=null;synergyTab=-1;saveError=""; // 검색어와 등급, 정렬은 유지한다.
        }
        else // 도감에서 조건을 바꿔도 편성 중인 덱은 유지한다.
        {
            bookFilters=pendingFilter;bookPage=0;opened=null; // 필터 밖의 카드 설명이 남지 않게 한다.
        }
        filterOpen=false; // 조회 조건은 플레이어 저장 파일에 기록하지 않는다.
    }
    void ClearCardCriteria() // 일치하는 카드가 없을 때 모든 검색 조건을 한 번에 해제한다.
    {
        if(screen=="Deck"){query="";filter=0;}else bookFilter=0; // 현재 화면의 검색어와 등급을 비운다.
        pendingFilter=default;ApplyFilters(); // 속성·특징 선택을 비우고 기존 정렬 순서로 복귀한다.
    }
    static void FilterGlyph(Rect area,Color tone) // 깔때기 모양으로 정렬 버튼과 필터 버튼을 구별한다.
    {
        for(int i=0;i<6;i++)Fill(new Rect(area.x+i*1.6f,area.y+i*2,22-i*3.2f,2.2f),tone); // 입구에서 아래로 갈수록 폭을 좁힌다.
        Fill(new Rect(area.x+8,area.y+11,6,7),tone); // 좁은 부분을 이어 작은 해상도에서도 형태를 알아보기 쉽게 한다.
    }
    void FilterButton(Rect slot,CardFilter criteria) // 기존 등급 버튼과 정렬 버튼 사이에 필터를 둔다.
    {
        bool active=criteria.Active;var face=ButtonFace(slot); // 선택 중인 조건이 있으면 금색으로 표시한다.
        Art(active?"Control/Selected":"Blue",face); // 메뉴 공통 실루엣과 같은 상태를 사용한다.
        FilterGlyph(new Rect(face.x+17,face.center.y-9,22,18),active?navy:Color.white); // 텍스트 왼쪽에 필터 아이콘을 고정한다.
        var label=new Rect(face.x+40,face.y,slot.width-54,face.height); // 선택 개수가 두 자리여도 텍스트가 잘리지 않게 한다.
        string name=prefs.English?"Filter":"필터"; // 영문으로 바꿔도 같은 동작을 제공한다.
        if(active)Ink(label,name+" "+criteria.Count,15);else Label(label,name,17); // 활성화한 세부 조건의 개수를 표시한다.
        if(GUI.Button(slot,"",GUIStyle.none)){GUI.FocusControl(null);OpenFilters();Cue("01");} // 검색어 입력을 마치고 현재 조건을 연다.
    }
    void FilterSummary(Rect box,CardFilter criteria,int count) // 선택한 속성·특징을 목록에서도 확인하고 바로 해제할 수 있다.
    {
        bool en=prefs.English;float step=Mathf.Min(30,(box.width-168)/criteria.Count); // 전체 선택 시에도 페이지 이동 및 하단 버튼과 분리한다.
        float x=box.center.x-(criteria.Count*step+166)/2; // 짧은 목록은 가운데에 맞춘다.
        for(int i=0;i<CardFilter.Elements.Length;i++) // 속성은 필터 창과 같은 순서로 표시한다.
        {
            if(!criteria.HasElement(i))continue; // 선택한 속성만 한 칸씩 배치한다.
            ElementIcon(new Rect(x,box.center.y-13,26,26),CardFilter.Elements[i]);x+=step; // 카드의 속성 보석을 공유한다.
        }
        for(int i=0;i<traitArt.Length;i++) // 특징은 속성 오른쪽에 이어서 배치한다.
        {
            if(!criteria.HasTrait(i))continue; // 선택한 특징만 표시한다.
            Art(traitArt[i],new Rect(x,box.center.y-14,27,28),ScaleMode.ScaleToFit);x+=step; // 시너지 문장을 그대로 사용한다.
        }
        Ink(new Rect(x+3,box.y,72,box.height),en?count+(count==1?" card":" cards"):count+"종",15); // 필터 적용 결과의 종류 수를 표시한다.
        if(Button(new Rect(x+77,box.center.y-17,91,34),en?"Clear":"필터 해제",14)){pendingFilter=default;ApplyFilters();} // 등급과 검색어는 보존한 채 속성 및 특징만 비운다.
    }
}
