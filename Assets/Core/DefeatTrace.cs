using System.Collections.Generic; // 이번 전투에서 처리한 원본과 이번 행동의 표시 대상을 보관한다.

public sealed class DefeatTrace // 묘지에 실제 카드를 넣지 않고 사망 연출에 필요한 정보만 기록한다.
{
    public struct Fall // 하나의 원본 카드가 퇴장한 위치와 소속을 표시한다.
    {
        public Card Card; // 합체형은 손패에서 사용한 재료 카드로 표시한다.
        public Card Form; // 강화 소환수의 사망 직전 모습과 원본 카드를 구분한다.
        public int Cell; // 체력이 다한 순간의 칸을 유지한다.
        public bool Enemy; // 적 퇴장은 아군 묘지 수량에 포함하지 않는다.
    }

    public readonly List<Fall> Latest=new List<Fall>(); // 직전 호출에서 새로 확인한 퇴장만 노출한다.
    public int Arrivals {get;private set;} // 현재 전투에서 쓰러진 아군의 원본 장수를 누적한다.
    public Combat Fight {get;private set;} // 다른 턴의 기록이 현재 묘지에 더해지지 않게 구분한다.
    readonly HashSet<Unit> counted=new HashSet<Unit>(); // 같은 카드 종류라도 개별 배치 명령을 한 번씩만 센다.
    Unit first,second; // 강화 탄야 한 기로 대체한 두 원본 명령을 기억한다.

    bool Prepare(Match game) // 새로 확정한 전투인지 판별하고 필요한 상태만 초기화한다.
    {
        Latest.Clear(); // 같은 자료가 다시 들어오면 연출 목록이 비어 있어야 한다.
        var next=game!=null && game.Locked?game.Fight:null; // 손패를 끌거나 미리 보는 동안에는 확정 전투가 없다.
        if(next==Fight)return false; // 같은 전투에서는 누적 수량과 중복 방지 기록을 지키도록 한다.
        Fight=next;Arrivals=0;counted.Clear();first=second=null; // 직전 전투의 원본 참조를 해제한다.
        if(Fight==null)return false; // 확정하지 않은 배치는 쓰러진 것으로 보지 않는다.
        if(game.Fuse && game.CanFuse) // 실제 합체가 가능한 상태로 확정한 경우에만 재료를 묶는다.
        {
            foreach(var plan in game.Plans) // 합체 규칙과 같은 배치 순서에서 첫 두 탄야만 확인한다.
            {
                if(plan.Enemy || plan.Card.Art!="EX-01")continue; // 상대 탄야와 다른 소환수는 재료가 아니다.
                if(first==null)first=plan;else{second=plan;break;} // 합체형이 남는 첫 번째 명령을 기준으로 삼는다.
            }
        }
        return true; // 새 전투에서만 배치 직후의 퇴장을 검사한다.
    }

    static Unit Source(Match game,Unit unit) // 전투 중 옮겨진 칸이나 같은 종류의 다른 카드와 구별한다.
    {
        if(!unit.Enemy && unit.PlanId>0)return game.SourceOf(unit); // 아군의 실제 배치 번호를 최우선으로 사용한다.
        int origin=unit.DeployedAt>=0?unit.DeployedAt:unit.Cell; // 적과 번호 없는 검사용 배치는 효과 직전 칸으로 식별한다.
        return game.Plans.Find(p=>p.Enemy==unit.Enemy && p.Cell==origin); // 교란이나 밀기로 바뀐 현재 위치를 원본으로 오인하지 않는다.
    }

    void Record(Unit plan,Unit unit,int cell) // 원본 한 장을 퇴장 목록에 기록한다.
    {
        if(plan==null || !counted.Add(plan))return; // 빠진 원본과 이미 처리한 배치는 제외한다.
        Latest.Add(new Fall{Card=plan.Card,Form=unit.Card,Cell=cell,Enemy=plan.Enemy}); // 이후 유닛이 사라져도 카드와 위치 정보가 유지된다.
        if(!plan.Enemy)Arrivals++; // 보이는 아군 장수만 바꾸고 실제 묘지는 턴 정산에 맡긴다.
    }

    public void Open(Match game) // 배치 확정 직후 첫 행동 전에 밀기 충돌로 제거된 카드를 찾는다.
    {
        if(!Prepare(game) || Fight.Acting!=null || game.Scored)return; // 뒤늦게 연결된 전투의 소멸이나 지난 사망은 배치 사망으로 추정하지 않는다.
        foreach(var unit in game.EntryFalls)Report(game,unit,unit.Cell); // 확정할 때 기록한 실제 충돌 칸을 쓴다.
    }

    void Report(Match game,Unit unit,int cell) // 배치 충돌과 전투 피해를 같은 규칙으로 기록한다.
    {
        if(unit.Enemy){Record(unit,unit,cell);return;} // 적은 빛으로만 퇴장한다.
        var plan=Source(game,unit); // 원본을 찾을 때 최종 위치와 배치 위치를 구분한다.
        Record(plan,unit,cell); // 죽은 소환수의 원본 카드 한 장을 보낸다.
        if(plan!=null && plan==first && unit.Card.Art=="EX-07")Record(second,unit,cell); // 강화 탄야의 두 번째 원본도 보낸다.
    }

    public void Observe(Match game,HealthTrace trace) // 한 행동이나 마지막 정산 직후에 체력 변화 기록을 받는다.
    {
        Prepare(game); // 배치 연출 없이 전투에 들어와도 이전 턴 기록은 이어받지 않는다.
        if(Fight==null || trace==null || trace.Fight!=Fight)return; // 다른 전투에서 넘어온 체력 변화를 차단한다.
        foreach(var change in trace.Latest) // 한 번의 공격으로 쓰러진 모든 대상을 확인한다.
        {
            var unit=change.Target; // 체력 기록이 보존한 원래 전투 인스턴스를 읽는다.
            if(unit==null || change.Before<=0 || change.Delta>=0 || unit.Hp>0 || Fight.Units.Contains(unit))continue; // 부활, 회복, 생존과 체력 손실 없는 소멸을 제외한다.
            Report(game,unit,change.Cell); // 마지막 칸을 기준으로 연출을 예약한다.
        }
    }
}
