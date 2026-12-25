using UnityEngine; // 전투 중단 메뉴와 확인 화면을 그린다.
public sealed partial class Arena // 실제 경기와 모의 검수에서 같은 중단 규칙을 쓴다.
{
    enum PauseChoice { None, Restart, Leave } // 재시작과 포기 확인 단계를 분리한다.
    PauseChoice pauseChoice; // 플레이어가 최종 확인하기 전까지 경기 상태를 유지한다.
    bool CanInterrupt => draft!=null && screen=="Battle" && game!=null && !game.Finished; // 결산 완료 경기에서 보상을 우회할 수 없게 한다.
    void PauseEscape() // 확인창이 열려 있으면 먼저 그 창만 닫는다.
    {
        if(screen=="Start" && draft==null && (replace || exitPrompt || slotPicker)){replace=exitPrompt=slotPicker=false;return;} // Esc로 저장 변경과 덮어쓰기 등 확인을 취소한다.
        if(draft!=null && pauseChoice!=PauseChoice.None)pauseChoice=PauseChoice.None; // 작성 중인 옵션과 정지 상태를 유지한다.
        else Settings(draft==null); // 정지 메뉴 자체를 닫을 때는 설정을 원래대로 돌린다.
    }
    void EndAttempt() // 확인한 경우에만 진행 중인 경기를 폐기한다.
    {
        if(!CanInterrupt || pauseChoice==PauseChoice.None)return; // 연속 입력으로 두 경기가 생성되는 것을 막는다.
        bool retry=pauseChoice==PauseChoice.Restart; // 설정창을 닫기 전에 요청을 기억한다.
        selectedStage=game.Stage; // 경기 선택 화면과 관계없이 현재 대전을 기준으로 삼는다.
        ClearFlight(); // 포기 또는 재시작 시 도중에 예약한 턴 종료도 취소한다.
        game=null;drag=-1;picks.Clear();due=0; // 손패 선택과 재생 대기 상태를 정리한다.
        saveError="";screen=retry?"Battle":"Lobby"; // 포기 시 정산이나 보상 지급 없이 로비로 이동한다.
        Settings(false); // 확인하지 않은 옵션은 폐기하고 전투 또는 로비의 속도를 복원한다.
        if(retry)Begin(); // 일반전 손패 교환을 포함해 새 경기와 시도 식별자를 만든다.
    }
    void PauseActions() // 경기에서만 표시하는 전용 메뉴를 그린다.
    {
        if(!CanInterrupt)return; // 결과 및 메인 화면에서는 일반 설정 창만 표시한다.
        bool en=prefs.English; // 적용된 언어를 기준으로 설명을 표시한다.
        Art("Frame/Panel",new Rect(968,145,300,425)); // 기존 옵션과 겹치지 않게 오른쪽에 보조 패널을 놓는다.
        Art("Control/Tab",new Rect(993,174,249,55)); // 경기 조작 영역을 설정과 구별한다.
        Label(new Rect(995,174,232,55),en?"Match":"경기 관리",20); // 제목을 장식 안쪽에 맞춘다.
        Ink(new Rect(988,236,260,48),Match.Names[game.Stage-1]+"   ·   "+game.Turn+(en?" T":"턴"),17); // 중단할 경기와 턴을 안내한다.
        if(Button(new Rect(1000,294,235,64),en?"Resume":"경기 계속",18)){Settings(false);return;} // 설정을 변경하지 않고 경기로 돌아간다.
        if(Button(new Rect(1000,371,235,64),en?"Restart match":"경기 재시작",18))pauseChoice=PauseChoice.Restart; // 재시작 전에 확인을 받는다.
        if(Button(new Rect(1000,448,235,64),en?"Leave match":"경기 포기",18))pauseChoice=PauseChoice.Leave; // 무보상 포기 안내를 연다.
        Ink(new Rect(992,517,253,29),en?"No rewards on exit":"중단한 경기는 보상 없음",14); // 취소 가능한 시점에 보상 규칙을 명시한다.
    }
    void PauseConfirm() // 최종 확인 중인 동안에는 설정 조절 버튼을 노출하지 않는다.
    {
        bool retry=pauseChoice==PauseChoice.Restart;bool en=prefs.English; // 확인할 동작과 현재 언어를 확인한다.
        Art("Frame/Panel",new Rect(314,157,652,406)); // 확인창을 화면 중앙에 배치한다.
        Art("Control/Tab",new Rect(411,198,461,67)); // 확인할 행동을 제목으로 강조한다.
        Label(new Rect(408,198,444,67),retry?(en?"Restart this match?":"경기를 다시 시작할까요?"):(en?"Leave this match?":"경기를 포기할까요?"),24); // 이동 전에 정확한 결과를 묻는다.
        Ink(new Rect(347,274,586,48),Match.Names[game.Stage-1]+"   ·   TURN "+game.Turn,18); // 현재 경기 이름과 턴 정보를 남긴다.
        Ink(new Rect(344,323,592,46),retry?(en?"Start over from turn 1 with the same deck.":"같은 덱으로 1턴부터 다시 시작합니다."):(en?"Return to the lobby without recording a loss.":"패배로 기록하지 않고 로비로 돌아갑니다."),18); // 재시작과 포기의 차이를 설명한다.
        Ink(new Rect(344,369,592,43),en?"Current progress is lost. No rewards are granted.":"현재 경기 진행은 사라지며 보상은 지급되지 않습니다.",17); // 경기 기록과 지급 여부를 알린다.
        if(Button(new Rect(385,442,232,66),en?"Cancel":"취소",19)){pauseChoice=PauseChoice.None;return;} // 취소 후 정지 메뉴로 돌아간다.
        if(Button(new Rect(658,442,232,66),retry?(en?"Restart":"재시작"):(en?"Return to lobby":"로비 복귀"),19))EndAttempt(); // 확정된 요청만 실행한다.
    }
    void CheckPause(string key) // 임시 프로필로 중단과 재개 시의 경기 상태를 확인한다.
    {
        screen="Battle";selectedStage=2;Begin(); // 일반전에서 재시작과 포기를 검증한다.
        var previous=game;var unchanged=profile.Gold;int stamps=profile.Seals;int unlocked=profile.Unlocked;int awards=profile.Settled.Length; // 참여 전 프로필의 진행도와 보유 자산을 보관한다.
        Settings(true);draft.Mute=!prefs.Mute;pauseChoice=PauseChoice.Leave;PauseEscape(); // 확인창에서 취소해도 설정은 유지해야 한다.
        if(game!=previous || draft==null || draft.Mute==prefs.Mute || Time.timeScale!=0 || pauseChoice!=PauseChoice.None)throw new System.InvalidOperationException("경기 포기 취소 오류"); // 결과가 확정되기 전에는 경기 상태가 바뀌지 않아야 한다.
        pauseChoice=PauseChoice.Restart;EndAttempt(); // 현재 경기를 새 시도로 교체한다.
        if(game==previous || game.Attempt==previous.Attempt || game.Turn!=1 || game.Stage!=2 || draft!=null || prefs.Mute || Time.timeScale!=prefs.Rate)throw new System.InvalidOperationException("경기 재시작 오류"); // 같은 경기의 첫 턴과 새 식별자를 확인한다.
        Settings(true);pauseChoice=PauseChoice.Leave;EndAttempt(); // 로비 복귀 시 패배 보상을 지급하지 않는다.
        if(game!=null || screen!="Lobby" || draft!=null || Time.timeScale!=1 || profile.Gold!=unchanged || profile.Seals!=stamps || profile.Unlocked!=unlocked || profile.Settled.Length!=awards)throw new System.InvalidOperationException("무보상 포기 처리 오류"); // 획득물이나 승패가 변하지 않았는지 비교한다.
        selectedStage=1;OpenGame();game.Place(2,9);game.Place(2,15);Settings(true); // 검수 화면에는 두 소환수를 놓은 경기의 정지 상태를 재현한다.
        pauseChoice=key=="PauseRetry"?PauseChoice.Restart:key=="PauseLeave"?PauseChoice.Leave:PauseChoice.None; // 메뉴와 각 확인창을 따로 검수한다.
        Debug.Log("Pause OK cancel restart leave unchanged profile"); // 자동 검수 로그에 성공 여부를 남긴다.
    }
}
