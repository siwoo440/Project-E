using UnityEngine; // 실제 손패 입력과 배치 규칙으로 경로 검수 장면을 만든다.
public sealed partial class Arena // 첫 이동과 상대의 선행 이동 후 공격을 나누어 확인한다.
{
    void PathReview(string key) // 검수용으로만 실제 수업 덱을 연다.
    {
        selectedStage=1;OpenGame();bool dragTest=key=="DragHint",attack=key=="AttackHint"; // 첫 상대를 불러오고 검수 조건을 정한다.
        routeTest=9;Unit ghost=null; // 훈련용 전열 칸을 가리킨다.
        if(dragTest) // 손패가 그대로 남는 끌기 상태를 만든다.
        {
            int slot=game.Hand.Held.FindIndex(c=>c.Art=="EX-01"); // 실제 손에 있는 탄야를 선택한다.
            if(slot<0 || !Handle(EventType.MouseDown,CardSlot(slot,game.Hand.Held.Count).center,0,KeyCode.None) || !game.CanPlace(drag,routeTest))throw new System.Exception("드래그 예측 실패"); // 일반 입력 처리기로 드래그를 준비한다.
            ghost=new Unit(game.Hand.Held[drag],routeTest){PlanId=-1}; // 배치 비용을 쓰기 전 화면용 사본을 만든다.
        }
        else // 첫 턴의 플레임폭스를 배치한다.
        {
            if(!game.Place(0,routeTest))throw new System.Exception("첫 이동 검수 배치 실패"); // 가운데 칸으로 이동하도록 유도한다.
            if(attack) // 두 번째 턴에는 반대 진영이 먼저 행동한다.
            {
                game.Confirm();while(game.Fight.Act()){}game.Settle();game.Next();routeTest=16; // 한 턴의 정상 판정과 보충 드로우를 마친다.
                if(!game.Place(game.Hand.Held.FindIndex(c=>c.Art=="N-09"),routeTest))throw new System.Exception("공격 검수 배치 실패"); // 앞으로 올 상대와 마주보게 한다.
            }
        }
        var view=game.Preview(ghost);int index=view.FindIndex(u=>!u.Enemy && u.Cell==routeTest); // 실제 화면과 똑같은 배치 사본을 사용한다.
        var hint=FirstAction.Predict(view,index,game.Turn%2==0,game.Tier(SummonTrait.Guard)==2,game.EvadeSeed); // 선행 순서를 포함한 첫 행동을 검증한다.
        if(attack?hint.Result!=FirstAction.Outcome.Attack || hint.Hit!=17 || hint.Damage!=2:hint.Result!=FirstAction.Outcome.Move || hint.End!=10)throw new System.Exception("경로 검수 판정 불일치"); // 한 칸 이동과 적 선행 후 타격 좌표를 구별한다.
        Debug.Log("First action "+key+" "+hint.Result+" "+(attack?hint.Hit:hint.End)); // 검수본의 예상 칸을 출력한다.
    }
}
