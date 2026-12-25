using System; // 카드 특징의 실제 등록 순서를 확인한다.
using System.Linq; // 원본 카드 목록과 화면에서 걸러진 결과를 대조한다.

public static partial class Check // 덱 편성과 소환수 도감에 공통으로 쓰는 필터를 검증한다.
{
    static void Day73() // 다섯 속성과 네 특징의 선택 조합을 실제 카드 전체에 적용한다.
    {
        var catalog=Card.All.ToArray();var profile=new Profile(); // 검사 전에 카드 등록 순서와 신규 계정을 준비한다.
        var reward=catalog.First(c=>profile.Owned(c)==0);profile.Acquire(reward); // 미보유 카드 한 장을 새로 획득한 상태를 만든다.
        var cards=profile.Cards.ToArray();var deck=profile.Deck.ToArray(); // 필터 적용 전의 실제 보유 수량과 편성을 기록한다.
        string[] keys={"Fire","Water","Grass","Wind","Light"}; // 현재 등록된 카드에서 속성이 처음 나오는 순서를 명시한다.
        Expect(CardFilter.Elements.SequenceEqual(keys) && CardFilter.ElementNamesKo.SequenceEqual(new[]{"불","물","풀","바람","빛"}),"속성 키와 한글명 순서"); // 양쪽 언어의 버튼 위치가 같아야 한다.
        var traits=(SummonTrait[])Enum.GetValues(typeof(SummonTrait)); // 화면에서 사용하는 특징 인덱스를 가져온다.
        for(int e=0;e<(1<<keys.Length);e++) // 아무것도 고르지 않은 경우와 모두 고른 경우도 포함한다.
        for(int t=0;t<(1<<traits.Length);t++) // 각 속성 조합에 모든 특징 조합을 교차 적용한다.
        {
            var filter=new CardFilter(); // 매번 선택 상태가 비어 있는 필터를 사용한다.
            var chosen=keys.Where((key,i)=>(e&(1<<i))!=0).ToArray(); // 기대 결과는 속성의 영문 키로 판정한다.
            var roles=traits.Where((trait,i)=>(t&(1<<i))!=0).ToArray(); // 특징은 실제 열거형 값으로 판정한다.
            foreach(var key in chosen)filter.ToggleElement(Array.IndexOf(keys,key)); // 선택한 속성 버튼을 각각 한 번씩 누른다.
            foreach(var role in roles)filter.ToggleTrait((int)role); // 선택한 특징 버튼을 각각 한 번씩 누른다.
            Expect(filter.Count==chosen.Length+roles.Length && filter.Active==(e!=0 || t!=0),"필터 선택 개수와 활성 상태"); // 그룹 수가 아닌 개별 선택 수를 확인한다.
            foreach(var c in catalog) // 보유 여부와 무관하게 도감 카드 전체를 비교한다.
            {
                bool expected=(e==0 || chosen.Contains(c.ElementEn)) && (t==0 || roles.Contains(c.Trait)); // 한 그룹 안에서는 하나라도, 두 그룹 사이에서는 모두 일치해야 한다.
                Expect(filter.Matches(c)==expected,"속성·특징 조합 "+e+"/"+t+" "+c.Id); // 잘못 판정한 조합과 카드 번호를 함께 남긴다.
            }
        }
        var original=new CardFilter();original.ToggleElement(0);original.ToggleTrait((int)SummonTrait.Support); // 불 속성 지원 카드를 선택한다.
        var book=original;book.ClearElements(); // 도감에서 속성만 해제한다.
        Expect(book.Count==1 && book.Matches(Card.Get("N-07")) && !book.Matches(Card.Get("N-02")),"특징만 유지"); // 물 지원은 남고 불 강습은 제외된다.
        var draft=original;draft.ClearTraits(); // 필터 창의 임시 값에서 특징만 해제한다.
        Expect(draft.Count==1 && !draft.Matches(Card.Get("N-07")) && draft.Matches(Card.Get("N-02")),"속성만 유지"); // 불 강습은 남고 물 지원은 제외된다.
        Expect(original.Count==2 && original.HasElement(0) && original.HasTrait((int)SummonTrait.Support) && original.Matches(Card.Get("N-01")),"원본 필터 독립성"); // 편집과 초기화가 복사 원본에 전파되지 않아야 한다.
        original.ToggleElement(0);original.ToggleTrait((int)SummonTrait.Support); // 같은 버튼을 다시 눌러 선택을 모두 해제한다.
        foreach(int index in new[]{-1,keys.Length,32})original.ToggleElement(index); // 범위를 벗어난 속성이 첫 선택으로 돌아가지 않아야 한다.
        foreach(int index in new[]{-1,traits.Length,32})original.ToggleTrait(index); // 없는 특징도 무시한다.
        Expect(!original.Active && original.Count==0 && !original.HasElement(32) && !original.HasTrait(-1) && !original.Matches(null),"선택 해제와 잘못된 입력"); // 빈 카드 참조는 제한 없이 조회해도 제외한다.
        Expect(Card.All.SequenceEqual(catalog) && profile.Cards.SequenceEqual(cards) && profile.Deck.SequenceEqual(deck) && profile.Owned(reward)==1,"도감 순서·신규 획득·보유량·덱 보존"); // 필터가 카드 데이터나 편성을 바꾸지 않았는지 확인한다.
    }
}
