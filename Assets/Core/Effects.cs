using System.Collections.Generic; // 배치 목록을 순회한다.
using System.Linq; // 인접한 유효 대상을 찾는다.
public sealed partial class Unit // 키워드와 발동 기록을 보관한다.
{
    public bool Taunt,Hidden,Pierce,Revive,DeathBuff,Used,Evade; // 개별 효과를 독립 판정한다.
}
public sealed partial class Combat // 피해와 사망 후 효과를 순서대로 처리한다.
{
    readonly System.Random random; public bool Tide; // 회피 난수와 사망 회복을 관리한다.
    public void Banish() // 전투 종료 시 살아 있는 블레이즈 에이스의 소멸을 처리한다.
    {
        foreach(var ace in Units.Where(u=>u.Card.Art=="EX-06").ToArray()) // 처리할 수 있는 소환수만 순회한다.
        {
            if(!Units.Contains(ace))continue; // 먼저 소멸한 에이스의 발동을 방지한다.
            var weak=Units.Where(u=>u.Enemy!=ace.Enemy).OrderBy(u=>u.Hp).ThenBy(u=>u.Attack).ThenBy(u=>u.Cell).FirstOrDefault(); // 현재 체력, 공격력, 칸 번호 순서로 정한다.
            if(weak!=null)Units.Remove(weak); // 사망 후 부활 없이 소멸시킨다.
        }
    }
    public void FinishHit() // 전투 종료 보너스를 적용한다.
    {
        var e=Units.Where(u=>u.Enemy).OrderByDescending(u=>u.Attack).FirstOrDefault(); // 가장 강한 적을 찾는다.
        if(e!=null) Hit(e,1); // 대상이 있을 때만 추가 피해를 준다.
    }
    public void Hit(Unit target,int value) // 피해 처리 중에는 전멸을 판정하지 않는다.
    {
        target.Hp-=value; changed|=value>0; // 현재 체력에 피해를 적용한다.
        if(target.Hp>0) return; // 생존 시 추가 처리가 필요 없다.
        if(target.Revive){target.Revive=false;target.Hp=target.Card.Art=="SR-02"?4:1;return;} // 피닉스는 체력 4로, 일반 부활은 체력 1로 한 번 되살린다.
        if(target.DeathBuff)foreach(var a in Units.Where(a=>a.Enemy==target.Enemy && Board.Distance(a.Cell,target.Cell)==1))a.Attack+=2; // 임종 시 인접 아군을 강화한다.
        Units.Remove(target); // 처리한 대상을 전장에서 제거한다.
        if(Tide && !target.Enemy) Order().FirstOrDefault(a=>!a.Enemy)?.Heal(2); // 전방의 아군을 회복한다.
    }
}
public sealed partial class Match // 배치 효과와 전투 시작 효과를 구분한다.
{
    void OnPlace(List<Unit> list,Unit u,System.Random random) // 교란과 밀기를 한 배치씩 처리한다.
    {
            if(u.Card.Art=="EX-03"){u.Taunt=true; u.Regen++;} // 웨이브 가디언의 상태를 부여한다.
            if(u.Card.Art=="EX-06")foreach(var other in list.Where(v=>v.Enemy!=u.Enemy).ToArray())Disrupt(list,other,random); // 블레이즈 에이스가 반대편 전체에 교란을 준다.
            if(u.Card.Art=="EX-02") Disrupt(list,list.Where(e=>e.Enemy!=u.Enemy && Board.Y(e.Cell)==Board.Y(u.Cell)).OrderBy(e=>Board.Distance(e.Cell,u.Cell)).FirstOrDefault(),random); // 페인트폭스로 같은 행을 교란한다.
            if(!u.Enemy && Tier(SummonTrait.Control)==2) // 교란 두 번째 배치 효과를 처리한다.
            {
                var e=list.FirstOrDefault(a=>a.Enemy && Board.Distance(a.Cell,u.Cell)==1); // 인접 적 한 기를 찾는다.
                if(e!=null && Board.X(e.Cell)<7 && !list.Any(a=>a.Cell==e.Cell+1)) e.Cell++; // 막힌 칸에서는 밀지 않는다.
            }
        if(!u.Enemy && u.Card.Trait==SummonTrait.Support && Tier(SummonTrait.Support)==2) u.Evade=true; // 지원 소환수의 회피를 적용한다.
    }
    void Keywords(List<Unit> list,System.Random random) // 전투 시작 효과는 배치가 끝나면 한 번 처리한다.
    {
        var enemies=list.Where(e=>e.Enemy).ToArray(); // 전투 시작 시점의 생존 적을 모은다.
        if(Tier(SummonTrait.Control)>0 && enemies.Length>0)Disrupt(list,enemies[random.Next(enemies.Length)],random); // 교란 특징의 첫 효과을 발동한다.
    }
    public static void Disrupt(List<Unit> list,Unit target,System.Random rng) // 인접한 빈칸을 고른다.
    {
        if(target==null) return; // 대상이 없으면 생략한다.
        var options=Combat.Neighbors(target.Cell,target.Enemy).Where(p=>!list.Any(a=>a.Cell==p)).ToArray(); // 점유 칸을 제외한다.
        if(options.Length>0) target.Cell=options[rng.Next(options.Length)]; // 빈칸이 없으면 제자리를 지킨다.
    }
}
