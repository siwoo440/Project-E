using UnityEngine; // 경과 시간과 단축키를 사용한다.
public sealed partial class Arena // 자동 행동을 시간 순서대로 재생한다.
{
    float due,cutUntil; // 다음 동작 시각을 저장한다.
    void Update() // 게임 프레임당 한 번만 상태를 전진시킨다.
    {
        if(Time.time<cutUntil || game==null || !game.Locked || Time.time<due || game.Fight.Ended) return; // 대기 중에는 진행하지 않는다.
        game.Fight.Act(); due=Time.time+.42f; // 움직임과 타격을 구분할 간격을 둔다.
    }
    void TurnAction() // 준비와 결과 확인 입력을 받는다.
    {
        if(!game.Locked && game.CanFuse && GUI.Button(new Rect(1086,510,174,50),game.Fuse?"합체 취소":"탄야 합체"))game.Fuse=!game.Fuse; // 합체를 미리 선택한다.
        if(game.Locked && game.Fuse && Time.time<cutUntil) // 확정한 결과를 잠시 강조한다.
        {
            Fill(new Rect(370,192,540,168),new Color(.1f,.18f,.36f,.96f)); // 안내 영역을 만든다.
            Label(new Rect(370,205,540,76),"탄야 (강화형) 소환",30); // 결과명과 능력치를 표시한다.
            if(GUI.Button(new Rect(510,288,260,52),"건너뛰기"))cutUntil=Time.time; return; // 연출만 닫고 입력을 마친다.
        }
        if(game.Fuse) Label(new Rect(5,82,300,32),"탄야 (강화형) 소환",15); // 연출을 생략해도 결과를 표시한다.
        var r=new Rect(1086,570,174,75); // 우측 하단을 조작 영역으로 정한다.
        if(!game.Locked) // 배치는 명령을 확정하기 전까지 허용한다.
        {
            if(GUI.Button(r,"턴 종료  ↵") || (Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Return)){drag=-1;game.Confirm();if(game.Fuse)cutUntil=Time.time+2;due=Time.time+.5f;} // 배치를 실행한다.
        }
        else if(game.Fight.Ended) // 결과를 정산한다.
        {
            game.Settle(); // 같은 결과를 여러 번 그려도 중복 적용하지 않는다.
            string msg=game.Finished?(game.Result>0?"승리":game.Result<0?"패배":"무승부"):"턴 결과  "+(game.Delta>0?"상대":"아군")+" HP -"+Mathf.Abs(game.Delta); // 중간 턴과 최종 결과를 구분한다.
            if(game.Finished && !game.Saved && (saveError=="" || GUI.Button(r,saveError))) Record(); // 실패 시 직접 다시 저장한다.
            Label(new Rect(320,469,640,42),msg+(game.Finished?"   골드 +"+game.Gain+"   보유 "+profile.Gold:"")); // 최종 지급액을 표시한다.
            if(game.Finished && !game.Saved) return; // 저장을 끝내야 다음 도전을 연다.
            if(game.Finished && game.Result>0 && selectedStage<Match.Names.Length && GUI.Button(new Rect(1086,512,174,49),"다음 경기")){selectedStage++;Begin();return;} // 해금된 다음 경기를 연다.
            if(game.Finished && GUI.Button(new Rect(910,651,160,44),"로비"))screen="Lobby"; // 로비로 돌아간다.
            if(game.Finished && GUI.Button(new Rect(1086,651,174,44),"덱 편성")) screen="Deck"; // 결과에서 덱을 조정한다.
            if(GUI.Button(r,game.Finished?"재도전":"다음 턴")){if(game.Finished) Begin(); else game.Next();} // 결과에 맞게 진행한다.
        }
    }
}
