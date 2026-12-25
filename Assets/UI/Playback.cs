using UnityEngine; // 경과 시간과 단축키를 사용한다.
public sealed partial class Arena // 자동 행동을 시간 순서대로 재생한다.
{
    float due; // 다음 동작 시각을 저장한다.
    void Update() // 게임 프레임당 한 번만 상태를 전진시킨다.
    {
        if(game==null || !game.Locked || Time.time<due || game.Fight.Ended) return; // 대기 중에는 진행하지 않는다.
        game.Fight.Act(); due=Time.time+.42f; // 움직임과 타격을 구분할 간격을 둔다.
    }
    void TurnAction() // 준비와 결과 확인 입력을 받는다.
    {
        var r=new Rect(1086,570,174,75); // 우측 하단을 조작 영역으로 정한다.
        if(!game.Locked) // 배치는 명령을 확정하기 전까지 허용한다.
        {
            if(GUI.Button(r,"턴 종료  ↵") || (Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Return)){drag=-1;game.Confirm();due=Time.time+.5f;} // 배치를 실행한다.
        }
        else if(game.Fight.Ended) // 결과를 정산한다.
        {
            game.Settle(); // 같은 결과를 여러 번 그려도 중복 적용하지 않는다.
            string msg=game.Finished?(game.Result>0?"승리":game.Result<0?"패배":"무승부"):"턴 결과  "+(game.Delta>0?"상대":"아군")+" HP -"+Mathf.Abs(game.Delta); // 중간 턴과 최종 결과를 구분한다.
            if(game.Finished && !game.Saved && (saveError=="" || GUI.Button(r,saveError))) Record(); // 실패 시 직접 다시 저장한다.
            Label(new Rect(320,469,640,42),msg+(game.Finished?"   골드 +"+game.Gain+"   보유 "+profile.Gold:"")); // 최종 지급액을 표시한다.
            if(game.Finished && !game.Saved) return; // 저장을 끝내야 다음 도전을 연다.
            if(game.Finished && GUI.Button(new Rect(1086,651,174,44),"덱 편성")) screen="Deck"; // 결과에서 덱을 조정한다.
            if(GUI.Button(r,game.Finished?"재도전":"다음 턴")){if(game.Finished) Begin(); else game.Next();} // 결과에 맞게 진행한다.
        }
    }
}
