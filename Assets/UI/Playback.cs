using UnityEngine; // 경과 시간과 단축키를 사용한다.
public sealed partial class Arena // 자동 행동을 시간 순서대로 재생한다.
{
    float due,cutUntil; // 다음 동작 시각을 저장한다.
    void Update() // 게임 프레임당 한 번만 상태를 전진시킨다.
    {
        Soundtrack();if(draft!=null)return; // 멈춘 동안에는 전투 판정을 중단한다.
        Time.timeScale=screen=="Battle"?prefs.Rate:1f; // 시간에 따라 동작과 애니메이션이 함께 빨라진다.
        if(screen!="Battle" || Time.time<cutUntil || game==null || !game.Locked || Time.time<due || game.Fight.Ended) return; // 대기 중에는 진행하지 않는다.
        game.Fight.Act();if(game.Fight.Victim!=null)Cue("05");if(game.Fight.Ended)Cue("09"); due=Time.time+.42f; // 움직임과 타격을 구분할 간격을 둔다.
    }
    void TurnAction() // 준비와 결과 확인 입력을 받는다.
    {
        if(!game.Locked && game.CanFuse && Button(new Rect(1086,510,174,50),game.Fuse?"합체 취소":"탄야 합체"))game.Fuse=!game.Fuse; // 합체를 미리 선택한다.
        if(game.Locked && game.Fuse && Time.time<cutUntil) // 확정한 결과를 잠시 강조한다.
        {
            Fill(new Rect(0,0,1280,720),new Color(.02f,.07f,.19f,.55f)); // 합체 시 전장보다 연출을 강조한다.
            Art("Control/Tab",new Rect(307,220,666,171)); // 강화형의 명칭을 받치는 띠를 놓는다.
            Art("Units/EX-07",new Rect(325,173,250,245),ScaleMode.ScaleToFit); // 두 기가 합쳐진 강화형을 표시한다. // 안내 영역을 만든다.
            Label(new Rect(541,242,360,62),"탄야 (강화형) 소환",30); // 결과명과 능력치를 표시한다.
            if(Button(new Rect(590,299,255,58),"건너뛰기"))cutUntil=Time.time; return; // 연출만 닫고 입력을 마친다.
        }
        if(game.Fuse && !game.Locked)Label(new Rect(1070,474,200,32),"탄야 합체 준비",16); // 연출을 생략해도 결과를 표시한다.
        var r=new Rect(1086,570,174,75); // 우측 하단을 조작 영역으로 정한다.
        if(!game.Locked) // 배치는 명령을 확정하기 전까지 허용한다.
        {
            if(EndTurn(r) || (draft==null && Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Return)){drag=-1;game.Confirm();Cue(game.Fuse?"08":"03");if(game.Fuse)cutUntil=Time.time+2;due=Time.time+.5f;} // 배치를 실행한다.
        }
        else if(game.Fight.Ended) // 결과를 정산한다.
        {
            game.Settle(); // 같은 결과를 여러 번 그려도 중복 적용하지 않는다.
            string msg=game.Finished?(game.Result>0?"승리":game.Result<0?"패배":"무승부"):"턴 결과  "+(game.Delta>0?"상대":"아군")+" HP -"+Mathf.Abs(game.Delta); // 중간 턴과 최종 결과를 구분한다.
            if(game.Finished && !game.Saved && (saveError=="" || Button(r,saveError,14))) Record(); // 실패 시 직접 다시 저장한다.
            Art("Control/Tab",new Rect(371,459,538,48)); // 결과가 배경 위에서도 선명하게 보이도록 한다.
            Label(new Rect(380,462,520,40),msg+(game.Finished?"   골드 +"+game.Gain+"   보유 "+profile.Gold:"")); // 최종 지급액을 표시한다.
            if(game.Finished && !game.Saved) return; // 저장을 끝내야 다음 도전을 연다.
            if(game.Finished && game.Result>0 && selectedStage<Match.Names.Length && Button(new Rect(1086,512,174,49),"다음 경기")){selectedStage++;Begin();return;} // 해금된 다음 경기를 연다.
            if(game.Finished && Button(new Rect(1086,469,174,43),"로비",16))screen="Lobby"; // 로비로 돌아간다.
            if(game.Finished && Button(new Rect(1086,651,174,44),"덱 편성")) screen="Deck"; // 결과에서 덱을 조정한다.
            if(Button(r,game.Finished?"재도전":"다음 턴")){if(game.Finished) Begin(); else game.Next();} // 결과에 맞게 진행한다.
        }
    }
}
