using System.Collections.Generic; // 예측 결과를 별도 목록으로 만든다.
using System.Linq; // 같은 행의 가장 가까운 적을 찾는다.
public sealed partial class Match // 배치 순서에 따라 효과 예측을 반복 계산한다.
{
    public Combat Fight; // 확정 시점의 전투 상태를 보관한다.
    internal readonly List<Unit> EntryFalls=new List<Unit>(); // 확정한 배치 효과로 쓰러진 소환수의 마지막 위치를 보존한다.
    public static void Push(List<Unit> units,Unit actor,int range,List<Unit> fallen=null) // 밀어내기 대상과 목적지를 구한다.
    {
        int dir=actor.Enemy?-1:1; // 상대 진영의 방향을 구한다.
        var target=units.Where(u=>u.Enemy!=actor.Enemy && Board.Y(actor.Cell)==Board.Y(u.Cell) && (u.Cell-actor.Cell)*dir>0 && Board.Distance(actor.Cell,u.Cell)<=range).OrderBy(u=>Board.Distance(actor.Cell,u.Cell)).FirstOrDefault(); // 사거리 안의 정면 적을 고른다.
        if(target==null) return; // 대상이 없으면 아무것도 바꾸지 않는다.
        int origin=target.Cell; // 충돌로 제자리에 남는지 확인할 기준 칸이다.
        int next=Board.Cell(Board.X(target.Cell)+dir,Board.Y(target.Cell)); // 한 칸 뒤의 좌표를 구한다.
        if(next<0 || units.Any(u=>u.Cell==next)) target.Hp-=2; else target.Cell=next; // 막히면 피해를 준다.
        target.ShoveMark=target.Cell==origin?1:0; // 실제 결과에 맞춰 충돌 행이나 밀기 행을 선택한다.
        if(target.Hp<=0){fallen?.Add(target);units.Remove(target);} // 확정할 때만 충돌 지점을 기록하고 전장에서 제거한다.
    }
    public List<Unit> Preview(Unit ghost=null,List<Unit> fallen=null) // 확정 전 배치 결과를 새 사본으로 계산한다.
    {
        var list=Plans.Select(u=>u.Copy()).ToList(); // 원래 명령을 변형하지 않는다.
        if(ghost!=null) list.Add(ghost.Copy()); // 끌고 있는 한 장까지 예측한다.
        var random=new System.Random(Turn+32*Stage); // 취소 후에도 같은 난수 흐름으로 계산한다.
        ApplyFusion(list); // 재료 대신 결과 카드의 효과만 발동한다.
        foreach(var unit in list)unit.DeployedAt=unit.Cell; // 전투 시작 효과 전 원래 위치를 기록해 이동 원인을 구별한다.
        foreach(var u in list.ToArray()) // 원래 배치 순서를 유지한다.
        {
            if(!list.Contains(u)) continue; // 먼저 제거된 유닛을 건너뛴다.
            OnPlace(list,u,random); // 같은 순서에서 교란을 먼저 처리한다.
            if(u.Card.Art=="EX-07") Push(list,u,3,fallen); // 강화 탄야의 사거리 세 칸을 적용한다.
            u.Buff(list); // 임시 복제본에만 강화한다.
            if(u.Card.Art=="EX-01") Push(list,u,2,fallen); // 탄야의 밀어내기를 적용한다.
        }
        Keywords(list,random); Synergy(list); return list; // 경기 시작 시의 편성을 적용한다.
    }
    public int EvadeSeed=>unchecked(Hand.Seed*486187739+Turn*1640531513+Stage*97); // 회피 순서를 미리보기와 실전에서 공유한다.
    public void Confirm() // 동일 명령의 중복 적용을 막는다.
    {
        if(Locked || !Hand.Ready) return; // 아직 교환 중이면 확정하지 않는다.
        EntryFalls.Clear(); // 지난 턴 충돌 정보를 비운다.
        Fight=new Combat(Preview(null,EntryFalls),Turn%2==0,EvadeSeed){Tide=Tier(SummonTrait.Guard)==2}; Locked=true; // 예측과 동일한 전투 상태를 확정한다.
    }
}
