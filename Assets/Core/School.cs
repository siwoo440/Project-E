using System.Linq; // 밀어내기와 카드 위치를 조회한다.
public sealed partial class Profile // 학습과 수료를 서로 다른 시점에 기록한다.
{
    public bool Learned,TutorialDone; // 실습 여섯 번째 확인과 마지막 확인을 분리한다.
}
public sealed partial class School // 시범 덱을 이용한 입학 실습을 진행한다.
{
    public int Step {get; private set;} // 허용된 동작을 완료했을 때에만 단계를 높인다.
    public readonly Match Duel=Match.Create(new Profile(),1); // 실제 덱과 분리된 소환학 개론을 사용한다.
    public void Back(){if(Step==10 || Step==11) Step--;} // 저장 실패 시 마지막 확인을 재시도한다.
    public int Number => new[]{1,2,2,3,4,4,5,5,6,6,7,7}[Step]; // 세부 행동을 일곱 단원으로 묶는다.
    public bool Accept(int action,Profile player) // 지시한 행동 이외의 요청을 거부한다.
    {
        if(action!=Step || Step>=11) return false; // 중복 입력과 순서 건너뛰기를 차단한다.
        if(!PracticeStep())return false; // 지시한 카드 배치와 취소 및 시너지 조건을 검사한다.
        if(Step==9)player.Learned=true; // 덱의 2장과 4장 보너스를 모두 확인한 뒤 업적을 기록한다.
        if(Step==10)player.TutorialDone=true; // 마지막 안내를 확인한 뒤 수료 처리한다.
        Step++; return true; // 다음 입력을 허용한다.
    }
}
