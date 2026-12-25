using System.Linq; // 실습 배치와 손패의 실제 카드를 확인한다.
public sealed partial class School // 화면 조작과 자동 진행이 같은 전투 규칙을 사용한다.
{
    public bool Manual; // 직접 학습 중에는 동작이 끝나기 전 다음 단계로 넘어갈 수 없다.
    readonly Match practice=CreateTrial(); // 비용과 환급은 두 번째 턴의 실제 결과에 영향을 주지 않는 별도 판에서 배운다.
    readonly Profile sample=new Profile{Deck=new[]{Card.Get("N-01").Id,Card.Get("R-08").Id}}; // 두 장으로 시작하는 임시 덱을 준비한다.
    bool overBudget,returned; // 비용 초과와 환급에 성공했는지 기록한다.
    static Match CreateTrial() // 비용 8 카드와 비용 2 카드를 모두 가진 연습판을 만든다.
    {
        var deck=Hand.Starter();deck[1]=Card.Get("EX-06"); // 탄야 대신 비용 초과를 시험할 블레이즈 에이스를 지급한다.
        var trial=new Match(new Hand(deck,42)){Training=true}; // 기본 마나 5와 진영 효과가 없는 판을 사용한다.
        trial.Hand.Start();return trial; // 고정 여섯 장을 준비한다.
    }
    public Match BoardView => Step==6 || Step==7?practice:Duel; // 비용 단원에서만 환급용 연습판을 노출한다.
    public int Samples => sample.Deck.Length; // 임시 덱의 카드 수를 읽는다.
    public bool Refunded => returned; // 비용 2 전액 환급을 안내할 때 사용한다.
    public bool WaitingUndo => Step==7 && practice.Plans.Count==1; // 배치한 플레임폭스를 클릭할 차례인지 알린다.
    public int Placed => Duel.Plans.Count(u=>!u.Enemy); // 적 배치를 제외한 현재 아군 수를 센다.
    public int Target => Step==1?(Placed==0?Board.Cell(3,2):Board.Cell(2,3)):Step==4 || Step==6 || Step==7?Board.Cell(3,3):-1; // 지시한 칸만 배치 가능하게 한다.
    public string RequiredArt => Step==1?(Placed==0?"N-01":"N-05"):Step==4?"EX-01":Step==6?"EX-06":"N-01"; // 실습에 사용할 카드와 순서를 고정한다.
    public bool CanDrag => Step==1 && Placed<2 || Step==4 && Placed==0 || Step==6 && !overBudget || Step==7 && !WaitingUndo && !returned; // 연속 클릭으로 두 번 놓지 않도록 한다.
    public bool Drop(int slot,int cell) // 조작한 카드와 칸을 먼저 검증하고 실제 배치를 실행한다.
    {
        var match=BoardView;var held=match.Hand.Held; // 현재 실습에서 쓰는 손패를 읽는다.
        if(!CanDrag || cell!=Target || slot<0 || slot>=held.Count || held[slot].Art!=RequiredArt)return false; // 틀린 카드와 칸에서는 마나가 줄지 않는다.
        if(Step!=6)return match.Place(slot,cell); // 실전 배치 함수가 카드와 마나를 차감한다.
        int before=match.Mp,count=held.Count; // 마나 부족일 때 카드와 자원이 보존되어야 한다.
        overBudget=held[slot].Cost>before && !match.Place(slot,cell) && match.Mp==before && held.Count==count; // 실제 거부 후에만 다음 단계를 허용한다.
        return overBudget; // 이 단계에서는 비용 부족을 확인한 것이 성공이다.
    }
    public bool Refund(int cell) // 정확한 유닛을 눌렀을 때만 취소를 허용한다.
    {
        if(!WaitingUndo || cell!=Target || practice.Mp!=3 || !practice.Undo(cell))return false; // 실전 배치 취소로 카드를 돌려받는다.
        returned=practice.Mp==5 && practice.Hand.Held.Count==6 && practice.Hand.Held[0].Art=="N-01"; // 원래 위치와 전액 환급을 함께 검사한다.
        return returned; // 중복 취소를 막고 환급 결과를 보여 준다.
    }
    public bool AddSample(int index) // 오른쪽 덱의 빈자리를 차례로 채운다.
    {
        if(Step!=8 || index!=Samples || index>=4)return false; // 이미 찬 슬롯과 순서를 벗어난 입력을 막는다.
        return sample.Change(Card.Get(index==2?"N-01":"R-08"),1); // 실제 카드 보유량과 편성 상한을 적용한다.
    }
    public bool ReadyForLesson() // 단원에서 요구한 마나·배치·시너지 결과를 확인한다.
    {
        if(Step==1 || Step==2)return Placed==2 && Duel.Mp==2 && Duel.Plans.Any(u=>u.Cell==Board.Cell(3,2) && u.Card.Art=="N-01") && Duel.Plans.Any(u=>u.Cell==Board.Cell(2,3) && u.Card.Art=="N-05"); // 두 기의 위치와 총비용 3을 확인한다.
        if(Step==4 || Step==5)return Placed==1 && Duel.Mp==4 && Duel.Preview().Any(u=>u.Enemy && u.Cell==Board.Cell(6,3)); // 탄야의 비용과 실제 밀어내기 결과를 검사한다.
        if(Step==6)return overBudget; // 마나 부족 경고를 확인해야 한다.
        if(Step==7)return returned; // 취소와 환급을 모두 마쳐야 한다.
        if(Step==8 || Step==9)return Samples==4 && sample.Tier(SummonTrait.Support)==2; // 덱 네 장이 두 번째 효과를 여는지 검사한다.
        return Step<11; // 나머지 단계는 설명을 확인해 진행한다.
    }
    bool PracticeStep() // 기존 자동 검수와 직접 실습의 완료 조건을 통합한다.
    {
        if(!Manual && !ReadyForLesson()) // 기존 순차 검수는 같은 조작을 지정된 순서로 실행한다.
        {
            while(CanDrag)if(!Drop(BoardView.Hand.Held.FindIndex(c=>c.Art==RequiredArt),Target))return false; // 두 배치와 탄야, 마나 부족을 재현한다.
            if(WaitingUndo && !Refund(Target))return false; // 배치했던 칸에서 환급을 확인한다.
            if(Step==8)while(Samples<4)if(!AddSample(Samples))return false; // 시너지 실습에서 두 장을 더 넣는다.
        }
        if(!ReadyForLesson())return false; // 직접 실습 중 허용되지 않은 건너뛰기를 거부한다.
        if(Step==2 || Step==5) // 두 턴의 교대 행동과 소환사 체력 변화를 계산한다.
        {
            if(!Duel.Locked)Duel.Confirm(); // 화면에서 재생한 전투는 중복 확정하지 않는다.
            while(!Duel.Fight.Ended)Duel.Fight.Act(); // 자동 검수에서만 남은 행동을 모두 처리한다.
            Duel.Settle(); // 턴 정산은 한 번만 적용한다.
        }
        if(Step==3)Duel.Next(); // 두 번째 드로우와 상대 배치를 적용한다.
        return true; // 실습 외의 학습 업적과 수료 저장은 기존 흐름을 유지한다.
    }
}
