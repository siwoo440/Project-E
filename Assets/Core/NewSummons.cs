using System.Collections.Generic; // 전장에 놓인 전체 유닛을 순회한다.
using System.Linq; // 인접 대상과 생존 아군의 순서를 결정한다.

public sealed partial class Profile // 규정 덱과 입학 시 보유하는 추가 소환수를 나눈다.
{
    internal static string[] StartingCollection() => Hand.Starter().Select(c=>c.Id).Concat(Card.All.Where(c=>c.EnrollmentGift).Select(c=>c.Id)).ToArray(); // 기본 덱 20장과 추가 12장의 보유 목록을 만든다.
    internal static Profile MixedReviewDeck() // 20종을 편성한 검증 전용 프로필을 실제 출전 규칙으로 만든다.
    {
        var p=new Profile{Unlocked=4}; // 검증할 네 경기를 모두 사용할 수 있게 한다.
        foreach(var card in Hand.Starter().Distinct()) // 규정 덱의 여덟 종을 한 장씩 남긴다.
        {
            while(p.Count(card)>1)if(!p.Change(card,-1))throw new System.InvalidOperationException("기본 카드 수량 오류"); // 기존 덱에서 중복된 열두 장을 뺀다.
        }
        foreach(var card in Card.All.Where(c=>c.EnrollmentGift)) // 입학 선물 열두 장을 더한다.
        {
            if(!p.Change(card,1))throw new System.InvalidOperationException("추가 카드 편성 오류 "+card.Id); // 실제 보유 목록에 있는 카드를 사용한다.
        }
        if(!p.ValidDeck || p.Deck.Distinct().Count()!=20)throw new System.InvalidOperationException("검증용 20종 20장 덱 오류"); // 정상 덱만 검증에 투입한다.
        return p; // 현재 사용자 저장에 접근하지 않는 독립 객체를 반환한다.
    }
    internal void CompleteCollection() // 업데이트 이전에 생성한 프로필의 보유 목록을 보강한다.
    {
        var missing=Card.All.Where(c=>c.EnrollmentGift && Owned(c)==0).Select(c=>c.Id).ToArray(); // 이미 구매하거나 획득한 소환수는 유지한다.
        if(missing.Length>0)Cards=Cards.Concat(missing).ToArray(); // 부족한 입학 카드를 한 번씩만 지급하고 덱과 재화는 보존한다.
    }
}
public sealed partial class Unit // 신규 소환수의 배치 효과를 예측과 확정에 똑같이 적용한다.
{
    public void ApplySummonBuffs(List<Unit> units) // 카드를 배치한 턴에만 임시 수치를 부여한다.
    {
        int attack=0,life=0;bool team=false; // 능력치와 범위를 카드별로 구분한다.
        switch(Card.Art) // 원화 키로 고유 효과를 결정한다.
        {
            case "N-07":life=1;break; // 미스트드롭은 인접 아군의 체력을 높인다.
            case "N-14":attack=1;break; // 스파클윙은 인접 아군의 공격력을 높인다.
            case "N-16":attack=life=1;break; // 프리즘베이비는 인접 아군의 두 수치를 높인다.
            case "R-04":attack=2;break; // 플레임 위저드는 인접 아군의 공격력을 두 단계 높인다.
            case "R-05":Raise(2);return; // 아쿠아 나이트는 자신의 현재와 최대 체력을 늘린다.
            case "SR-01":team=true;attack=2;break; // 인페르노 팔라딘은 같은 편 전체의 공격력을 올린다.
            case "SR-02":Revive=true;return; // 블레이징 피닉스는 한 차례 부활을 준비한다.
            case "SR-13":team=true;attack=life=1;break; // 솔라 세인트는 같은 편 전체의 두 수치를 높인다.
            default:return; // 별도 배치 능력이 없는 카드는 기존 동작을 유지한다.
        }
        foreach(var ally in units) // 배치에 참가한 유닛의 전투용 사본만 변경한다.
        {
            if(ally.Enemy!=Enemy || (!team && Board.Distance(ally.Cell,Cell)!=1))continue; // 모두에게 적용하는 효과 이외에는 자신과 비인접 아군을 제외한다.
            ally.Attack+=attack;if(life>0)ally.Raise(life); // 실제 HP와 상한을 동시에 늘린다.
        }
    }
}
public sealed partial class Combat // 첫 유효 공격 직후 한 번만 추가 효과를 발동한다.
{
    void FirstHitEffect(Unit source,Unit victim) // 일반 공격 후 사망과 부활 처리가 끝난 상태를 받는다.
    {
        switch(source.Card.Art) // 명시된 네 종류 이외에는 후속 효과를 건너뛴다.
        {
            case "R-10": // 비네스 드래곤은 타격 후 자신을 치료한다.
                if(Units.Contains(victim))Hit(victim,2); // 첫 공격의 적이 생존했을 때 추가 피해를 입힌다.
                source.Heal(1);break; // 최대 체력을 넘지 않게 회복한다.
            case "R-12": // 플라워 드래곤은 타격 후 아군 전체를 치료한다.
                if(Units.Contains(victim))Hit(victim,2); // 첫 대상이 이미 제거된 경우 다시 제거하지 않는다.
                foreach(var ally in Units.Where(u=>u.Enemy==source.Enemy))ally.Heal(1); // 살아 있는 같은 편만 회복한다.
                break; // 아군 전체 회복을 한 번만 적용한다.
            case "SR-04": // 플레임 아크 위저드는 인접한 적 둘을 공격한다.
                var near=Units.Where(u=>u.Enemy!=source.Enemy && Board.Distance(source.Cell,u.Cell)==1).OrderByDescending(u=>u==victim).ThenBy(u=>u.Cell).Take(2).ToArray(); // 생존한 원래 대상과 가장 위쪽의 적 순으로 두 기를 잡는다.
                foreach(var target in near)Hit(target,3); // 대상이 쓰러져도 나머지 타격을 처리한다.
                break; // 세 번째 대상까지 공격하지 않는다.
            case "SR-16": // 라이트 아크 드래곤은 거리에 관계없이 반대편 전체를 공격한다.
                foreach(var target in Units.Where(u=>u.Enemy!=source.Enemy).ToArray())Hit(target,1); // 여러 기가 제거되어도 남은 대상까지 피해를 적용한다.
                break; // 같은 턴의 다음 기본 공격에는 반복하지 않는다.
        }
    }
}
