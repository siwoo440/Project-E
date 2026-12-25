using UnityEngine; // 덱 편성과 소환수 도감에서 공통으로 사용할 필터 창을 그린다.

public sealed partial class Arena // 적용 전의 카드 필터를 화면에서 편집한다.
{
    static Rect FilterSlot(bool elements,int index) // 속성과 특징의 전체 버튼을 같은 열에 맞춘다.
    {
        float y=elements?258:382; // 두 줄에 같은 높이의 선택 영역을 마련한다.
        if(index<0)return new Rect(216,y,108,64); // 첫 칸은 해당 줄의 필터만 해제한다.
        float stride=740f/(elements?CardFilter.Elements.Length:traitKo.Length); // 속성 다섯 개와 특징 네 개를 같은 폭 안에 나눈다.
        return new Rect(332+stride*index,y,stride-8,64); // 아이콘과 이름을 하나의 클릭 영역으로 묶는다.
    }
    static Rect FilterAction(int index)=>new Rect(300+232*index,539,216,64); // 초기화와 취소 및 적용 버튼을 가운데 정렬한다.

    void DrawFilterRow(bool elements) // 한 줄의 선택은 다른 줄의 표시와 선택 상태를 유지한다.
    {
        bool en=prefs.English; // 아이콘은 공통으로 쓰고 이름만 표시 언어에 맞춘다.
        var names=elements?(en?CardFilter.Elements:CardFilter.ElementNamesKo):(en?traitEn:traitKo); // 필터 판정과 같은 순서로 각 항목의 이름을 읽는다.
        var all=FilterSlot(elements,-1); // 전체 버튼과 그 위에 놓일 소제목의 위치를 정한다.
        Ink(new Rect(all.x,all.y-41,all.width,36),elements?(en?"Elements":"속성"):(en?"Traits":"특징"),19); // 현재 줄의 분류를 표시한다.
        Fill(new Rect(336,all.y-24,724,2),new Color(.73f,.52f,.26f,.64f)); // 같은 분류의 선택지를 금빛 가로선으로 묶는다.
        bool any=false; // 개별 선택이 없으면 전체 항목이 포함된다.
        for(int i=0;i<names.Length;i++) // 이미 선택한 항목도 다시 눌러 해제할 수 있다.
        {
            bool selected=elements?pendingFilter.HasElement(i):pendingFilter.HasTrait(i); // 적용 대기 중인 조건만 읽는다.
            any|=selected; // 전체 버튼의 강조 여부를 현재 줄에 한해 판단한다.
            var slot=FilterSlot(elements,i);var face=ButtonFace(slot); // 선택 그림과 글자를 같은 높이로 움직인다.
            if(ChoiceButton(slot,"",selected)) // 선택된 버튼에는 금색 바탕과 체크 표시를 함께 표시한다.
            {
                if(elements)pendingFilter.ToggleElement(i);else pendingFilter.ToggleTrait(i); // 같은 줄에서 이미 고른 다른 항목은 유지한다.
                Cue("01"); // 클릭을 처리한 항목에서만 소리를 재생한다.
            }
            float size=elements?32:40; // 문장의 금테와 속성 보석의 비율을 구분한다.
            var icon=new Rect(face.x+(selected?39:22),face.center.y-size/2,size,size); // 체크를 표시할 때에는 그 오른쪽에 아이콘을 놓는다.
            if(elements)ElementIcon(icon,CardFilter.Elements[i]);else Art(traitArt[i],icon,ScaleMode.ScaleToFit); // 카드와 전투 화면에서 보던 원화를 사용한다.
            var label=new Rect(icon.xMax+2,face.y,face.xMax-icon.xMax-18,face.height); // 글자가 버튼 끝의 금테에 닿지 않도록 여백을 둔다.
            if(selected)Ink(label,names[i],17);else Label(label,names[i],17); // 밝은 선택 버튼과 파란 일반 버튼의 글자색을 구분한다.
        }
        if(ChoiceButton(all,en?"All":"전체",!any,17)) // 한 줄의 개별 선택을 모두 해제한다.
        {
            if(elements)pendingFilter.ClearElements();else pendingFilter.ClearTraits(); // 나머지 분류와 검색 및 등급은 그대로 둔다.
            Cue("01"); // 전체 버튼의 선택을 알린다.
        }
    }

    void FilterDialog() // 확인하기 전까지 원래 목록의 필터는 바꾸지 않는다.
    {
        var panel=new Rect(157,55,966,610);var e=Event.current; // 다섯 속성의 영문 이름까지 들어가도록 가운데에 넓은 창을 둔다.
        if(e.type==EventType.MouseDown && !panel.Contains(e.mousePosition)) // 창 밖을 누르면 아래 카드에 입력을 전달하지 않는다.
        {
            filterOpen=false;e.Use();return; // 선택을 적용하지 않고 이전 화면으로 돌아간다.
        }
        bool en=prefs.English; // 한 창 안의 안내와 조작 버튼에 같은 언어를 적용한다.
        Fill(new Rect(0,0,1280,720),new Color(.018f,.045f,.13f,.63f)); // 정렬 창과 같은 밝기로 목록을 어둡게 한다.
        Art("Frame/Lesson",panel); // 금장 테두리와 남색 제목 띠를 공유한다.
        Label(new Rect(390,86,500,60),en?"Filter cards":"카드 필터",26); // 장식 사이에 필터 창의 제목을 표시한다.
        if(e.type==EventType.Repaint) // 입력 이벤트에서는 목록을 다시 세지 않는다.
        {
            int matches=FilterResultCount(pendingFilter); // 해당 화면의 검색어와 등급까지 반영한 카드 종류 수를 구한다.
            string scope=screen=="Deck"?(en?"Search and rarity included":"검색어와 등급 반영"):(en?"Rarity included":"등급 반영"); // 도감에는 덱 검색어가 적용되지 않음을 구분한다.
            string chosen=en?pendingFilter.Count+" selected":pendingFilter.Count+"개 선택"; // 속성과 특징의 선택 수를 카드 종류 수와 구분한다.
            string result=en?matches+(matches==1?" match":" matches"):"결과 "+matches+"종"; // 결과가 비어도 현재 조건과 일치하는 수를 보여 준다.
            Ink(new Rect(216,175,848,40),chosen+"     ·     "+scope+"     ·     "+result,18); // 필터를 바꿀 때마다 제목 아래의 결과를 갱신한다.
        }
        DrawFilterRow(true); // 첫 줄에서 복수의 속성을 고른다.
        DrawFilterRow(false); // 둘째 줄에서 복수의 특징을 고른다.
        string hint=en?"Select any number of options in each row. Cards must match both rows.":"각 줄에서 여러 개를 선택할 수 있습니다. 두 줄의 조건을 모두 만족하는 카드만 표시됩니다."; // 같은 분류 안의 선택과 분류 간 조건을 설명한다.
        Ink(new Rect(216,466,848,48),hint,16); // 긴 안내문도 두 언어 모두 한 줄로 표시한다.
        if(Button(FilterAction(0),en?"Reset":"초기화",18)){pendingFilter=default;return;} // 창을 열어 둔 채 두 줄의 임시 선택만 지운다.
        if(Button(FilterAction(1),en?"Cancel":"취소",18)){filterOpen=false;return;} // 임시 선택을 버리고 기존 조건을 유지한다.
        if(Button(FilterAction(2),en?"Apply":"적용",19))ApplyFilters(); // 일치하는 카드가 없어도 선택한 조건을 적용할 수 있다.
    }
}
