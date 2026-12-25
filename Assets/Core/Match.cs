using System.Collections.Generic; // 전투 배치 순서를 유지한다.
using System.Linq; // 점유 칸을 확인한다.

public sealed partial class Unit // 전투 중의 상태를 카드 원본과 분리한다.
{
    public int PlanId; // 원본과 이동한 미리보기에 같은 배치 번호를 기록한다.
    public Card Card; public int Cell,Hp,Attack,MaxHp,Defense; public bool Enemy; // 위치와 일시적인 수치를 보관한다.
    public Unit(Card card,int cell,bool enemy=false) // 배치할 유닛을 만든다.
    {
        Card=card; Cell=cell; Enemy=enemy; Hp=MaxHp=card.Hp; Attack=card.Attack; // 원래 수치를 복사한다.
    }
    public static bool Mirror(string art,bool enemy) // 원화별 시선과 소속으로만 방향을 결정한다.
    {
        bool left=art=="N-01" || art=="N-02" || art=="N-03" || art=="R-01" || art=="EX-06" || art=="N-07" || art=="N-16"; // 원화에서 왼쪽을 보는 일곱 종을 구분한다.
        return left!=enemy; // 적은 왼쪽으로, 아군은 오른쪽으로 향한다.
    }
    public Unit Copy() => (Unit)MemberwiseClone(); // 예측 계산용 사본을 만든다.
}
public sealed partial class Match // 한 경기 안의 배치 명령을 처리한다.
{
    int nextPlanId; // 취소한 카드와 다시 놓은 카드를 구분한다.
    public Hand Hand; public int Turn=1, Mp=5, AllyHp=10, EnemyHp=3; // 첫 턴의 자원을 지정한다.
    public readonly List<Unit> Plans=new List<Unit>(); // 확정 전 배치를 순서대로 보관한다.
    public bool Locked; // 자동 전투 중에는 입력을 막는다.
    public int MaxMp => System.Math.Min(10,Turn+4); // 기본 최대 마나를 계산한다.
    public Match(Hand hand){Hand=hand;Deck=hand.Held.Concat(hand.DrawPile).ToArray();} // 최초 편성 수량을 저장한다.
    public bool CanPlace(int index,int cell) => Hand.Ready && !Locked && Board.Home(cell) && index>=0 && index<Hand.Held.Count && Hand.Held[index].Cost<=Mp && !Plans.Any(u=>u.Cell==cell); // 자원과 빈칸 여부를 검사한다.
    int OriginalSlot(int index) // 이미 전장에 올려 둔 아군까지 포함해 손패 순서를 복원한다.
    {
        foreach(var unit in Plans.Where(a=>!a.Enemy).OrderBy(a=>a.Slot))if(unit.Slot<=index)index++; // 앞서 비운 자리를 순서대로 센다.
        return index; // 같은 카드가 여러 장이어도 위치로 구분한다.
    }
    public bool Discard(int index) // 배치와 취소 사이에 카드가 빠져도 원래 손패 순서를 지킨다.
    {
        if(Locked || !Hand.Discard(index))return false; // 실패한 버리기는 위치를 변경하지 않는다.
        int removed=OriginalSlot(index); // 버린 카드를 기준으로 취소할 위치를 보정한다.
        foreach(var unit in Plans)if(!unit.Enemy && unit.Slot>removed)unit.Slot--; // 오른쪽의 아군만 한 칸씩 당긴다.
        return true; // 실제로 이동한 한 장만 연출에 넘긴다.
    }
    public bool Place(int index,int cell) // 합법적인 배치만 예약한다.
    {
        if(!CanPlace(index,cell)) return false; // 비용을 변경하기 전에 검사한다.
        var card=Hand.Held[index]; Mp-=card.Cost; Hand.Held.RemoveAt(index); // 비용과 손패를 차감한다.
        index=OriginalSlot(index); // 재배치와 버리기에서 같은 순서 기준을 사용한다.
        Plans.Add(new Unit(card,cell){Slot=index,PlanId=++nextPlanId}); return true; // 취소할 위치를 기억한다.
    }
    public Unit SourceOf(Unit shown) => shown==null || shown.Enemy?null:Plans.Find(u=>!u.Enemy && u.PlanId==shown.PlanId); // 화면에 표시된 아군의 원래 배치 명령을 찾는다.
    public bool UndoVisible(int cell) // 교란과 밀기 결과가 적용된 화면을 기준으로 취소한다.
    {
        if(Locked || !Hand.Ready)return false; // 확정 뒤의 입력을 거부한다.
        var source=SourceOf(Preview().Find(u=>!u.Enemy && u.Cell==cell)); // 표시된 카드와 연결된 배치만 고른다.
        return source!=null && Undo(source.Cell); // 원래 칸과 손패 순서로 비용을 한 번 복원한다.
    }
    public bool Undo(int cell) // 선택한 유닛의 배치만 취소한다.
    {
        var u=Plans.Find(a=>a.Cell==cell && !a.Enemy); // 아군의 명령을 찾는다.
        if(Locked || u==null || Hand.Held.Count>=6) return false; // 손패 공간이 있어야 취소한다.
        Fuse=false;Plans.Remove(u); Mp+=u.Card.Cost; Hand.Held.Insert(System.Math.Min(u.Slot-Plans.Count(p=>!p.Enemy && p.Slot<u.Slot),Hand.Held.Count),u.Card); return true; // 소모한 자원을 복구한다.
    }
}
public sealed partial class Unit { public int Slot; } // 최초 손패의 인덱스를 저장한다.
