using System; // 문자열 비교와 열거형 값을 검증한다.
using System.Linq; // 정렬 전후의 원본과 필터 결과를 비교한다.

public static partial class Check // 화면 정렬이 보유량과 실제 편성을 바꾸지 않는지 확인한다.
{
    static void Day72() // 여섯 정렬 기준과 두 언어, 두 방향을 검사한다.
    {
        var profile=new Profile();var deck=profile.Deck.ToArray();var catalog=Card.All.ToArray(); // 실제 편성 순서와 카드 등록 순서를 보존한다.
        var owned=Card.All.Where(c=>profile.Owned(c)>0); // 덱 검색과 같은 방식으로 보유한 카드만 고른다.
        var original=owned.ToArray();var shown=CardOrder.Sort(owned,CardOrder.Mode.Registration); // 기존 검색 결과의 순서를 화면용 등록순과 비교한다.
        Expect(shown.SequenceEqual(original) && CardOrder.Sort(owned,CardOrder.Mode.Registration,true).SequenceEqual(original.Reverse()),"보유 카드 등록순과 역순"); // 보유 카드 외의 항목이 다시 나타나지 않게 한다.
        var fox=Card.Get("N-01");var rabbit=Card.Get("N-09");var slime=Card.Get("N-05"); // 한글과 영문에서 이름 순서가 뒤바뀌는 카드를 선택한다.
        var sample=new[]{fox,rabbit,slime}; // 아쿠아슬라임과 그로우래빗은 마나 비용도 같다.
        Expect(CardOrder.Sort(sample,CardOrder.Mode.Name).SequenceEqual(new[]{rabbit,slime,fox}),"한글 이름순"); // 그로우래빗을 한글 가나다순으로 가장 먼저 표시한다.
        Expect(CardOrder.Sort(sample,CardOrder.Mode.Name,english:true).SequenceEqual(new[]{slime,fox,rabbit}),"영문 이름순"); // 영문 이름은 아쿠아슬라임이 가장 앞선다.
        foreach(bool english in new[]{false,true}) // 현재 언어가 동점 정렬에도 일관되게 적용되어야 한다.
        {
            var names=CardOrder.Sort(catalog,CardOrder.Mode.Name,false,english); // 실전 카드의 한글과 영문 이름은 각각 중복이 없다.
            Expect(CardOrder.Sort(catalog,CardOrder.Mode.Name,true,english).SequenceEqual(names.Reverse()),"이름 역순"); // 이름순의 방향 전환을 확인한다.
            foreach(bool desc in new[]{false,true}) // 두 방향에서 낮은 마나 동점 두 장의 위치를 대조한다.
            {
                var tied=CardOrder.Sort(sample,CardOrder.Mode.Cost,desc,english).Where(c=>c.Cost==1); // 비용이 같은 두 장을 정렬 결과에서 찾는다.
                Expect(tied.SequenceEqual(english?new[]{slime,rabbit}:new[]{rabbit,slime}),"동점 카드의 언어별 이름 유지"); // 숫자 방향과 상관없이 같은 수치에서는 이름 오름차순을 쓴다.
                foreach(var mode in new[]{CardOrder.Mode.Cost,CardOrder.Mode.Attack,CardOrder.Mode.Hp,CardOrder.Mode.Rarity}) // 전체 도감에 있는 네 수치 기준을 모두 확인한다.
                {
                    int Value(Card c)=>mode==CardOrder.Mode.Cost?c.Cost:mode==CardOrder.Mode.Attack?c.Attack:mode==CardOrder.Mode.Hp?c.Hp:Array.IndexOf(CardCatalog.Grades,c.Rarity); // 현재 선택한 기준의 실제 카드 값을 읽는다.
                    var ordered=CardOrder.Sort(Card.All,mode,desc,english); // 도감의 미보유 카드도 제외하지 않고 정렬한다.
                    Expect(ordered.Length==catalog.Length && ordered.Distinct().Count()==catalog.Length && ordered.All(c=>catalog.Contains(c)),"도감 카드 누락과 중복 방지"); // 원본과 동일한 카드 참조가 한 번씩 남는다.
                    var values=ordered.Select(Value); // 화면에 정렬된 수치만 추출한다.
                    Expect(values.SequenceEqual(desc?catalog.Select(Value).OrderByDescending(x=>x):catalog.Select(Value).OrderBy(x=>x)),"주 기준 양방향 정렬 "+mode); // 이름이 숫자나 등급보다 우선하지 않아야 한다.
                }
            }
        }
        var same=new Card("ZZZ","Test",fox.Name,fox.English,fox.Rarity,fox.Faction,fox.Trait,fox.Cost,fox.Attack,fox.Hp,fox.ElementKo,fox.ElementEn,fox.SkillKo,fox.SkillEn); // 같은 이름과 수치를 가진 다른 관리 번호를 검사용으로만 만든다.
        foreach(CardOrder.Mode mode in Enum.GetValues(typeof(CardOrder.Mode))) // 이름까지 같은 동점의 최종 기준을 검증한다.
        {
            if(mode==CardOrder.Mode.Registration)continue; // 등록순에서는 원본 위치가 우선한다.
            var sorted=CardOrder.Sort(new[]{same,fox,fox},mode,true); // 실제 편성처럼 같은 카드를 두 장 넣는다.
            Expect(sorted.SequenceEqual(new[]{fox,fox,same}),"관리 번호와 중복 수량 유지 "+mode); // 내림차순에서도 동점은 관리 번호순이고 보유 장수는 유지된다.
        }
        Expect(CardOrder.Sort(null,CardOrder.Mode.Name).Length==0 && CardOrder.Sort(new Card[]{null},CardOrder.Mode.Hp).Length==0,"빈 입력"); // 표시할 카드가 없는 경우 안전하게 빈 목록을 돌려준다.
        var copy=CardOrder.Sort(Card.All,CardOrder.Mode.Registration);copy[0]=null; // 반환한 배열을 바꿔도 원래 도감에는 영향을 주면 안 된다.
        Expect(catalog.SequenceEqual(Card.All) && profile.Deck.SequenceEqual(deck) && sample.SequenceEqual(new[]{fox,rabbit,slime}),"카드 등록·편성·검색 순서 보존"); // 원본을 직접 재정렬하지 않았는지 확인한다.
    }
}
