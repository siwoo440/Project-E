using System.Linq; // 유닛의 원본을 회수한다.
public sealed partial class Match // 첫 스테이지의 턴을 관리한다.
{
    public bool Enraged; public int Transition; // 카이의 강화 단계와 전환 턴을 기록한다.
    public void Enemies() // 준비 단계에서 적의 위치를 먼저 공개한다.
    {
        if(Plans.Any(u=>u.Enemy)) return; // 적을 두 번 만들지 않는다.
        if(Stage==4 && EnemyHp<=3 && !Enraged){Enraged=true;Transition=Turn;} // 다음 준비 단계에서 한 번만 전환한다.
        int budget=MaxMp; // 적도 해당 턴의 마나만큼만 사용한다.
        var plan=Patterns[Stage-1]; // 스테이지의 고정 편성을 찾는다.
        foreach(var entry in plan[(Turn-1)%plan.Length].Split(' ')) // 첫 행부터 반복한다.
        {
            var p=entry.Split('@');var card=Card.Get(p[0]);int x=p[1][0]-'0',y=p[1][1]-'0'; // 관리 ID와 열·행을 분리한다.
            if(card.Cost>budget || x<5 || x>7)continue; // 불법 명령은 건너뛴다.
            int pos=Board.Cell(x,y); // 배치할 전장 번호를 계산한다.
            if(Plans.Any(u=>u.Cell==pos))pos=Enumerable.Range(1,4).Select(row=>Board.Cell(x,row)).FirstOrDefault(v=>Plans.All(u=>u.Cell!=v)); // 같은 열의 위부터 대체 칸을 찾는다.
            if(pos<=0)continue;Plans.Add(new Unit(card,pos,true));budget-=card.Cost; // 비용을 차감하고 배치를 공개한다.
        }
        if(Enraged)foreach(var u in Plans.Where(u=>u.Enemy && Board.X(u.Cell)==5))u.Attack++; // 이번 턴에 등장한 전열만 강화한다.
    }
    public void Next() // 확정한 한 턴을 정리한다.
    {
        Settle(); if(!Scored || Finished) return; Scored=false; // 중간 턴만 다음 준비 단계로 전환한다.
        Hand.Grave.AddRange(Plans.Where(u=>!u.Enemy).Select(u=>u.Card)); // 사용한 아군 카드를 묘지로 돌린다.
        Fuse=false; Plans.Clear(); Fight=null;Locked=false; Turn++; Mp=MaxMp+ManaBonus; Hand.NewTurn();Enemies(); // 임시 수치와 전장을 초기화한다.
    }
}
