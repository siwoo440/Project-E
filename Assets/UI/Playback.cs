using UnityEngine; // 경과 시간과 단축키를 사용한다.
public sealed partial class Arena // 자동 행동을 시간 순서대로 재생한다.
{
    float due,cutUntil; // 다음 동작 시각을 저장한다.
    void Update() // 게임 프레임당 한 번만 상태를 전진시킨다.
    {
        Soundtrack();if(draft!=null)return; // 멈춘 동안에는 전투 판정을 중단한다.
        Time.timeScale=screen=="Battle"?prefs.Rate:1f; // 시간에 따라 동작과 애니메이션이 함께 빨라진다.
        if(screen!="Battle" || Time.time<cutUntil || game==null || !game.Locked || Time.time<due || game.Fight.Ended) return; // 대기 중에는 진행하지 않는다.
        ResolveBeat();if(game.Fight.Victim!=null)Cue("05");if(game.Fight.Ended)Cue("09"); due=Time.time+.42f; // 움직임과 타격을 구분할 간격을 둔다.
    }
    void TurnAction() // 준비와 결과 확인 입력을 받는다.
    {
        if(!game.Locked && game.CanFuse && Button(new Rect(1152,592,124,44),game.Fuse?"합체 취소":"탄야 합체"))game.Fuse=!game.Fuse; // 합체를 미리 선택한다.
        if(game.Locked && game.Fuse && Time.time<cutUntil) // 확정한 결과를 잠시 강조한다.
        {
            Fill(new Rect(0,0,1280,720),new Color(.02f,.07f,.19f,.55f)); // 합체 시 전장보다 연출을 강조한다.
            Art("Control/Tab",new Rect(307,220,666,171)); // 강화형의 명칭을 받치는 띠를 놓는다.
            Art("Units/EX-07",new Rect(325,173,250,245),ScaleMode.ScaleToFit); // 두 기가 합쳐진 강화형을 표시한다. // 안내 영역을 만든다.
            Label(new Rect(541,242,360,62),"탄야 (강화형) 소환",30); // 결과명과 능력치를 표시한다.
            if(Button(new Rect(590,299,255,58),"건너뛰기"))cutUntil=Time.time; return; // 연출만 닫고 입력을 마친다.
        }
        if(game.Fuse && !game.Locked)Label(new Rect(951,473,174,32),"탄야 합체 준비",16); // 합체 예약은 무덤 더미 위에 표시한다.
        var r=new Rect(1151,game.Locked?571:637,125,74); // 우측 하단을 조작 영역으로 정한다.
        if(!game.Locked) // 배치는 명령을 확정하기 전까지 허용한다.
        {
            if(EndTurn(r))ConfirmTurn(); // 버튼과 엔터 키에서 같은 처리를 호출한다.
        }
        else if(game.Fight.Ended) // 결과를 정산한다.
        {
            if(!game.Scored)ResolveBeat(true); // 최종 효과와 정산 직후의 체력 변화도 한 번만 표시한다.
            if(game.Finished)ShowFinalRewards(); // 최종 결과는 실제 보상과 저장 상태를 함께 보여 준다.
            else ShowTurnSummary(r); // 중간 턴은 다음 배치로 이어지는 피해 안내만 표시한다.
        }
    }
}
