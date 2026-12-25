using System.Linq; // 밀어내기와 카드 위치를 조회한다.
public sealed partial class Profile // 학습과 수료를 서로 다른 시점에 기록한다.
{
    public bool Learned,TutorialDone; // 실습 여섯 번째 확인과 마지막 확인을 분리한다.
}
public sealed class School // 시범 덱을 이용한 입학 실습을 진행한다.
{
    public int Step {get; private set;} // 허용된 동작을 완료했을 때에만 단계를 높인다.
    public readonly Match Duel=Match.Create(new Profile(),1); // 실제 덱과 분리된 소환학 개론을 사용한다.
    public void Back(){if(Step==10 || Step==11) Step--;} // 저장 실패 시 마지막 확인을 재시도한다.
    public int Number => new[]{1,2,2,3,4,4,5,5,6,6,7,7}[Step]; // 세부 행동을 일곱 단원으로 묶는다.
    public bool Accept(int action,Profile player) // 지시한 행동 이외의 요청을 거부한다.
    {
        if(action!=Step || Step>=11) return false; // 중복 입력과 순서 건너뛰기를 차단한다.
        if(Step==1 && !Duel.Place(0,Board.Cell(3,2)))return false; // 첫 손패에서 플레임폭스를 배치한다.
        if(Step==2 || Step==5) // 두 턴 모두 전투와 피해를 계산한다.
        {
            Duel.Confirm();while(Duel.Fight.Act()){} Duel.Settle(); // 전투 루프가 완료되면 소환사 HP를 갱신한다.
        }
        if(Step==3)Duel.Next(); // 두 번째 기본 드로우와 적 배치를 적용한다.
        if(Step==4 && !Duel.Place(Duel.Hand.Held.FindIndex(c=>c.Art=="EX-01"),Board.Cell(3,3)))return false; // 탄야의 밀기 사거리를 맞춘다.
        if(Step==6 && Card.Get("EX-06").Cost<=Duel.Mp)return false; // 확정 후 취소와 비용 초과를 보여 준다.
        if(Step==7) // 별도 연습판에서 실제 취소 환급을 검증한다.
        {
            var trial=Match.Create(new Profile(),1); // 실전 기록은 변경하지 않는다.
            if(!trial.Place(0,16) || trial.Mp!=3 || !trial.Undo(16) || trial.Mp!=5)return false; // 비용 2의 전액 환급을 확인한다.
        }
        if(Step==9)player.Learned=true; // 덱의 2장과 4장 보너스를 모두 확인한 뒤 업적을 기록한다.
        if(Step==10)player.TutorialDone=true; // 마지막 안내를 확인한 뒤 수료 처리한다.
        Step++; return true; // 다음 입력을 허용한다.
    }
}
