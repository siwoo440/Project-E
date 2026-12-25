using System.Linq; // 같은 특징의 수량과 더미 전체 장수를 대조한다.
public static partial class Check // 소환수 특징과 두 더미의 동작을 함께 검증한다.
{
    static void Day55() // 입장 시 구성과 실제 적용 수치가 일치하는지 확인한다.
    {
        var fox=Card.Get("N-01");var rabbit=Card.Get("N-09");var ocean=Card.Get("R-08");var feint=Card.Get("EX-02"); // 진영과 역할이 서로 다른 카드를 고른다.
        var draft=new Profile{Deck=new[]{fox.Id,feint.Id}}; // 같은 진영이어도 고유 능력은 서로 다르다.
        Expect(fox.Faction==feint.Faction && draft.Tier(SummonTrait.Support)==0 && draft.Tier(SummonTrait.Control)==0,"진영만으로는 효과 없음"); // 진영 조건이 남지 않아야 한다.
        draft.Deck=new[]{fox.Id,ocean.Id}; // 다른 진영의 아군 강화 능력을 함께 편성한다.
        Expect(fox.Faction!=ocean.Faction && draft.Tier(SummonTrait.Support)==1,"다른 진영의 지원 두 장"); // 지원 1단계가 활성화된다.
        var profile=Profile.MixedReviewDeck();var battle=Match.Create(profile,2); // 신규 플레이어가 실제로 편성할 수 있는 혼합 덱을 사용한다.
        var all=System.Enum.GetValues(typeof(SummonTrait)).Cast<SummonTrait>().ToArray(); // 판정에 사용한 특징 목록을 읽는다.
        Expect(all.Length==4 && all.Sum(t=>battle.TraitCount(t))==20 && all.All(t=>battle.Tier(t)==profile.Tier(t)),"특징별 편성 합계"); // 카드 한 장을 두 번 합산하지 않는다.
        Expect(battle.Mp==6 && battle.Tier(SummonTrait.Assault)==2 && battle.Tier(SummonTrait.Support)==2,"추가 마나와 두 가지 2단계"); // 실제 효과에 필요한 조건을 확인한다.
        var puppy=Card.Get("N-02");battle.Plans.Clear();battle.Plans.Add(new Unit(fox,0));battle.Plans.Add(new Unit(puppy,9));battle.Plans.Add(new Unit(rabbit,21)); // 서로 붙지 않게 배치해 소환 자체의 강화와 구별한다.
        var view=battle.Preview(); // 실제 전투와 같은 준비 단계를 진행한다.
        Expect(view.Single(u=>u.Card==fox).Evade && !view.Single(u=>u.Card==puppy).Evade,"지원 소환수만 회피"); // 회피가 다른 특징으로 전파되지 않는지 확인한다.
        Expect(view.Single(u=>u.Card==puppy).Attack==puppy.Attack+1 && view.Single(u=>u.Card==fox).Attack==fox.Attack,"강습 소환수만 공격 강화"); // 강화 대상과 비대상을 함께 검증한다.
        Expect(view.All(u=>u.Regen>=1),"수호 재생 공유"); // 수호 1단계 효과는 모든 아군에게 적용된다.
        var train=Match.Create(profile,1);Expect(all.All(t=>train.Tier(t)==0) && train.Mp==5,"개론전 효과 미적용"); // 고정 덱을 이용하는 수업은 보너스를 끈다.
        var hand=train.Hand;Expect(hand.DrawPile.Count==14 && hand.Held.Count==6 && hand.Grave.Count==0,"첫 두 더미"); // 입장 직후의 장수를 검사한다.
        for(int i=0;i<15;i++) // 매번 한 장씩 버리고 나머지 한 장을 보충한다.
        {
            Expect(hand.Discard(0) && !hand.Discard(0),"턴당 한 장만 버리기"); // 중복 입력이 무덤 수량을 바꾸지 않아야 한다.
            Expect(hand.DrawPile.Count==14-i && hand.Grave.Count==i+1 && hand.Held.Count==5,"무덤과 뽑을 더미 일치"); // 마지막 카드를 뽑은 직후까지 추적한다.
            hand.NewTurn(); // 뽑을 더미가 비면 무덤에서 다시 섞는다.
        }
        Expect(hand.DrawPile.Count==14 && hand.Held.Count==6 && hand.Grave.Count==0,"무덤 재순환"); // 순환 시 카드가 늘거나 사라지지 않는지 확인한다.
    }
}
