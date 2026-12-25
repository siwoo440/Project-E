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
        else if(game.Fight.Ended && GUI.Button(r,"다음 턴")) game.Next(); // 결과를 확인하고 다음 턴으로 넘어간다.
    }
}
