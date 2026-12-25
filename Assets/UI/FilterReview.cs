using System.Linq; // 화면의 표시 순서와 실제 편성 데이터가 서로 영향을 주지 않는지 비교한다.
using UnityEngine; // 플레이어의 입력 이벤트와 검수 기록을 사용한다.

public sealed partial class Arena // 개인 프로필을 열지 않고 속성과 특징의 조합을 검증한다.
{
    static void RequireFilter(bool ok,string detail) // 잘못된 상태가 발견되면 해당 촬영을 중단한다.
    {
        if(!ok)throw new System.InvalidOperationException("카드 필터 검증 실패 "+detail); // 실패한 조건의 이름을 검수 로그에 남긴다.
    }
    static CardFilter ReviewCriteria(SummonTrait trait,params string[] elements) // 카드 데이터의 영문 속성 키로 실제 선택 동작을 재현한다.
    {
        CardFilter choice=default; // 이전 장면의 비트가 섞이지 않은 새 선택을 만든다.
        foreach(var element in elements) // 속성 그룹에서 여러 항목을 차례로 누른다.
        {
            int index=System.Array.IndexOf(CardFilter.Elements,element); // 표시 순서가 바뀌어도 같은 속성을 고른다.
            RequireFilter(index>=0,"속성 누락 "+element); // 잘못된 이름으로 비어 있는 조건을 만들지 않는다.
            choice.ToggleElement(index); // 해당 속성을 활성화한다.
            RequireFilter(choice.HasElement(index),"속성 선택 "+element); // 선택된 속성이 실제 상태에 반영됐는지 확인한다.
        }
        choice.ToggleTrait((int)trait); // 특징은 속성 그룹과 함께 만족해야 한다.
        RequireFilter(choice.Active && choice.HasTrait((int)trait) && choice.Count==elements.Length+1,"선택 개수"); // 선택 항목의 합과 적용 표시를 대조한다.
        return choice; // 편성 및 도감에서 같은 선택 방식을 사용한다.
    }
    void ReviewFilterOrder() // 검색과 상세 필터를 적용하기 전에 정렬을 지정한다.
    {
        OpenOrder();pendingOrder.Mode=CardOrder.Mode.Hp;pendingOrder.Descending=true;ApplyOrder(); // 기본 체력이 큰 순서로 정렬한다.
    }
    void VerifyFilterLogic(CardFilter support,CardFilter guard,CardFilter empty) // 촬영 키마다 같은 회귀 검사를 실행한다.
    {
        var deck=profile.Deck.ToArray();var copies=profile.Cards.ToArray(); // 덱의 순서와 중복 보유량을 따로 복사한다.
        var trial=support;trial.ToggleTrait((int)SummonTrait.Guard); // 선택한 두 특징 중 하나만 일치해도 해당 그룹을 통과한다.
        RequireFilter(trial.Count==4 && trial.Matches(Card.Get("N-01")) && trial.Matches(Card.Get("N-05")) && !trial.Matches(Card.Get("N-09")) && !trial.Matches(Card.Get("N-02")),"그룹 내부 합집합과 그룹 간 교집합"); // 속성만 맞거나 특징만 맞는 반례를 함께 검사한다.
        trial.ClearElements();RequireFilter(trial.Count==2 && trial.Matches(Card.Get("N-09")),"속성만 초기화"); // 선택한 특징은 그대로 남아야 한다.
        trial.ClearTraits();RequireFilter(!trial.Active && trial.Count==0 && Card.All.All(trial.Matches),"특징 초기화"); // 두 그룹을 비운 조건은 전체 카드를 허용한다.
        ReviewFilterOrder();deckPage=2;synergyTab=1;focused=lastCard=Card.Get("EX-01"); // 기존 페이지와 카드 선택을 남긴 채 다른 조건을 적용한다.
        OpenFilters();pendingFilter=support; // 불 또는 물 속성이면서 지원인 카드만 고른다.
        RequireFilter(filterOpen && !deckFilters.Active && FilterResultCount(pendingFilter)==6 && VisibleDeckCards().Length==Card.All.Length,"덱 적용 전 미리보기"); // 확인 전에는 원래 목록을 유지한다.
        ApplyFilters();var sorted=VisibleDeckCards(); // 실제 덱 목록이 사용하는 결과를 얻는다.
        RequireFilter(!filterOpen && deckPage==0 && synergyTab==-1 && lastCard==null && (focused==null || focused==sorted.FirstOrDefault()),"덱 페이지와 상세 갱신"); // 다음 그리기에서 오래된 상세 카드가 남지 않아야 한다.
        RequireFilter(sorted.Length==6 && sorted[0].Art=="SSR-01" && sorted.All(c=>(c.ElementEn=="Fire" || c.ElementEn=="Water") && c.Trait==SummonTrait.Support) && sorted.SequenceEqual(sorted.OrderByDescending(c=>c.Hp)),"덱 체력 정렬"); // 실제 원본의 속성 및 체력으로 표시 순서를 대조한다.
        OpenFilters();RequireFilter(pendingFilter.Count==3,"적용값 다시 열기");pendingFilter=empty; // 다른 조합으로 변경해도 확인 전에는 취소할 수 있다.
        ReviewBindingInput(KeyCode.Escape); // 실제 키 입력 경로로 취소한다.
        RequireFilter(!filterOpen && draft==null && screen=="Deck" && VisibleDeckCards().SequenceEqual(sorted),"취소 후 덱 복원"); // 설정창을 열거나 기존 필터를 변경하지 않는다.
        query="GuArDiAn";filter=2;OpenFilters();pendingFilter=guard; // 영문 대소문자와 희귀 등급 및 물 속성 수호를 함께 지정한다.
        RequireFilter(FilterResultCount(pendingFilter)==1,"조건 결합 미리보기");ApplyFilters(); // 실제 적용 결과와 비교할 건수를 확인한다.
        RequireFilter(VisibleDeckCards().SequenceEqual(new[]{Card.Get("EX-03")}),"검색·등급·속성·특징 결합"); // 두 가디언 중 수호 카드 한 종만 보여야 한다.
        screen="Collection";bookPage=1;opened=Card.Get("EX-01");OpenFilters(); // 독립된 도감의 이전 상세 카드와 페이지를 지정한다.
        RequireFilter(!pendingFilter.Active && FilterResultCount(guard)==3,"도감의 덱 검색 독립성"); // 덱의 등급 및 검색어가 도감에 적용되지 않아야 한다.
        pendingFilter=guard;ApplyFilters();var book=VisibleBookCards(); // 물 속성 수호 세 종의 표시를 확인한다.
        RequireFilter(bookPage==0 && opened==null && book.Length==3 && book.All(c=>c.ElementEn=="Water" && c.Trait==SummonTrait.Guard),"도감 상세와 첫 페이지 갱신"); // 도감은 새 조합의 첫 페이지로 돌아가야 한다.
        bookFilter=2;RequireFilter(FilterResultCount(guard)==2 && VisibleBookCards().Length==2,"도감 등급 결합"); // 도감의 등급 조건은 실시간 결과 수에도 반영한다.
        OpenFilters();pendingFilter=empty;RequireFilter(FilterResultCount(pendingFilter)==0,"빈 도감 예상");ApplyFilters(); // 바람의 수호 카드가 없는 상태를 재현한다.
        RequireFilter(VisibleBookCards().Length==0 && query=="GuArDiAn" && filter==2 && deckFilters.Count==2,"빈 도감과 덱 조건 보존"); // 도감의 결과가 없어도 덱의 선택은 유지한다.
        ClearCardCriteria();RequireFilter(bookFilter==0 && !bookFilters.Active && VisibleBookCards().Length==Card.All.Length,"도감 초기화"); // 현재 화면에만 초기화를 적용한다.
        RequireFilter(query=="GuArDiAn" && filter==2 && deckFilters.Active && VisibleDeckCards().Single().Art=="EX-03","도감 초기화 후 덱 독립성"); // 다른 화면의 검색과 선택이 사라지지 않아야 한다.
        screen="Deck";query="없는 카드";RequireFilter(VisibleDeckCards().Length==0 && FilterResultCount(guard)==0,"빈 덱 검색"); // 검색어만으로도 빈 결과가 될 수 있다.
        ClearCardCriteria(); // 이름과 등급 및 두 선택 그룹을 함께 해제한다.
        RequireFilter(query=="" && filter==0 && !deckFilters.Active && VisibleDeckCards().Length==Card.All.Length && deckOrder.Mode==CardOrder.Mode.Hp && deckOrder.Descending,"덱 초기화 후 정렬 유지"); // 체력순은 조건 초기화와 별개로 유지한다.
        RequireFilter(deck.SequenceEqual(profile.Deck) && copies.SequenceEqual(profile.Cards),"편성 또는 보유 수량 변경"); // 보유 카드 변경과 편성 변경을 각각 검증한다.
        profile=new Profile();var initial=JsonUtility.ToJson(profile); // 일부 카드를 아직 획득하지 못한 신규 프로필을 따로 준비한다.
        OpenFilters();pendingFilter=support;int owned=FilterResultCount(support);ApplyFilters(); // 덱은 보유한 지원 카드에 대해서만 건수를 보여 준다.
        RequireFilter(owned==4 && VisibleDeckCards().Length==owned && VisibleDeckCards().All(c=>profile.Owned(c)>0),"신규 덱의 미획득 제외"); // 미보유 두 종은 편성 목록에 나오면 안 된다.
        screen="Collection";OpenFilters();pendingFilter=support;int total=FilterResultCount(support);ApplyFilters(); // 도감은 같은 조합의 잠긴 카드도 포함한다.
        RequireFilter(total==6 && VisibleBookCards().Length==total && VisibleBookCards().Count(c=>profile.Owned(c)==0)==2 && initial==JsonUtility.ToJson(profile),"신규 도감 미획득 표시"); // 조회가 카드 지급이나 저장 데이터 수정으로 이어지면 실패한다.
    }
    void CheckFilters(string key) // 기본 일곱 장면과 각 영문판 촬영 상태를 분리한다.
    {
        bool en=key.EndsWith("EN",System.StringComparison.Ordinal);string scene=en?key.Substring(0,key.Length-2):key; // 영문 접미사만 제거해 정확한 장면 키를 비교한다.
        CaptureScreenState("DeckFull");prefs.English=en; // 사용자 저장에 접근하지 않고 전체 보유 프로필을 생성한다.
        var support=ReviewCriteria(SummonTrait.Support,"Fire","Water"); // 편성 화면에서는 두 속성과 지원을 고른다.
        var guard=ReviewCriteria(SummonTrait.Guard,"Water"); // 도감과 가디언 검색에서는 물과 수호를 고른다.
        var empty=ReviewCriteria(SummonTrait.Guard,"Wind"); // 검색어 없이도 결과가 없는 조합을 만든다.
        VerifyFilterLogic(support,guard,empty); // 현재 언어의 검색과 정렬 및 취소 동작을 검증한다.
        CaptureScreenState("DeckFull");prefs.English=en; // 검증 중의 페이지나 잠긴 카드 상태가 촬영본에 남지 않게 한다.
        RequireFilter(!deckFilters.Active && !bookFilters.Active && !filterOpen,"검수 상태 격리"); // 다음 캡처로 조건을 넘기지 않음을 확인한다.
        var selection=support; // 가장 자주 확인하는 덱 복수 선택을 기본값으로 둔다.
        switch(scene) // 키마다 촬영할 화면과 조건을 명시한다.
        {
            case "FilterMenu":break; // 덱은 확인 전의 필터 창을 연 채로 촬영한다.
            case "FilterDeck":ReviewFilterOrder();break; // 덱에서 체력 내림차순을 유지한다.
            case "FilterBookMenu":case "FilterBook":screen="Collection";selection=guard;break; // 도감은 같은 조합의 적용 전과 후를 비교한다.
            case "FilterEmpty":screen="Collection";selection=empty;break; // 도감의 빈 결과와 초기화 버튼을 보여 준다.
            case "FilterSearch":query=en?"guardian":"가디언";filter=2;selection=guard;break; // 각 언어의 실제 검색어로 웨이브 가디언만 고른다.
            case "FilterLocked":screen="Collection";profile=new Profile();selection=ReviewCriteria(SummonTrait.Support,"Fire");break; // 신규 도감의 보유 카드 두 종과 미획득 두 종을 함께 표시한다.
            default:throw new System.ArgumentException("지원하지 않는 필터 검수 키 "+key); // 잘못 요청된 장면이 성공으로 기록되지 않게 한다.
        }
        OpenFilters();pendingFilter=selection;int count=FilterResultCount(pendingFilter); // 적용 전에 실제 버튼에 노출될 결과 수를 구한다.
        bool menu=scene.EndsWith("Menu",System.StringComparison.Ordinal); // 두 메뉴 예시만 선택 중인 상태로 구분한다.
        if(!menu)ApplyFilters(); // 나머지 다섯 장면은 조회 조건을 확정한다.
        int expected=scene=="FilterEmpty"?0:scene=="FilterSearch"?1:scene=="FilterLocked"?4:screen=="Deck"?6:3; // 현재 카드 원본을 기준으로 예상한 종류 수다.
        RequireFilter(filterOpen==menu && count==expected && (menu || (screen=="Deck"?VisibleDeckCards():VisibleBookCards()).Length==count),"촬영 결과 수 "+key); // 언어별 검색과 메뉴 예시도 최종 건수를 점검한다.
        Debug.Log("Filter OK "+key+" count "+count+" sort search rarity preview cancel reset detail locked profile"); // 실제 검증에 성공한 키와 최종 결과 수를 남긴다.
    }
}
