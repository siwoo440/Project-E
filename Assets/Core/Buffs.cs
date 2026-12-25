using System.Collections.Generic; // 배치한 아군을 조회한다.
using System.Linq; // 효과를 받을 유닛을 추린다.
public sealed partial class Unit // 전투 한 턴의 수치를 수정한다.
{
    public void Heal(int n) => Hp=System.Math.Min(MaxHp,Hp+n); // 최대 체력 이상으로 회복하지 않는다.
    public void Raise(int n){MaxHp+=n; Heal(n);} // 최대 체력과 현재 체력을 함께 늘린다.
    public void Buff(List<Unit> units) // 배치마다 적용하는 강화를 계산한다.
    {
        ApplySummonBuffs(units); // 신규 소환수의 인접·전체 강화와 부활 준비를 적용한다.
        if(Card.Art=="SSR-01")foreach(var a in units.Where(a=>a.Enemy==Enemy))a.Attack+=3; // 창세의 불꽃은 같은 편 모두에게 한 번 적용한다.
        if(Card.Art=="N-05") Raise(1); // 물방울 보호를 적용한다.
        foreach(var ally in units.Where(a=>a.Enemy==Enemy && Board.Distance(a.Cell,Cell)==1)) // 본인을 제외한 인접 아군을 찾는다.
        {
            if(Card.Art=="N-01") ally.Attack++; // 플레임폭스의 함성을 적용한다.
            if(Card.Art=="R-08") ally.Raise(2); // 오션 가디언의 보호를 적용한다.
        }
    }
}
