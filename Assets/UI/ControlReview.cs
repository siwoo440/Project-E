using UnityEngine; // 실제 게임 설정과 조작 입력을 검수한다.
public sealed partial class Arena // 사용자 저장 파일은 바꾸지 않고 키를 배정한다.
{
    void CheckBinding(bool success,string message) // 키 검수에서 실패한 위치를 알려 준다.
    {
        if(!success)throw new System.InvalidOperationException("조작 설정 오류 "+message); // 캡처 성공으로 잘못 표시하지 않는다.
    }
    void ReviewBindingInput(KeyCode code) // 실제 키를 눌렀다 떼는 이벤트를 같은 경로로 보낸다.
    {
        RouteControls(new Event{type=EventType.KeyDown,keyCode=code}); // 키를 눌러 배정하거나 메뉴를 연다.
        RouteControls(new Event{type=EventType.KeyUp,keyCode=code}); // 키를 떼어 다음 입력을 허용한다.
    }
    void CheckControls(string key) // 720p와 1080p에서 화면과 입력, 저장 형식을 함께 검증한다.
    {
        screen="Battle";selectedStage=1;Begin();prefs.English=key.EndsWith("EN",System.StringComparison.Ordinal); // 고정 실습 덱을 사용한다.
        var legacy=JsonUtility.FromJson<Options>("{\"Master\":71}");RestoreControls(legacy); // 단축키 항목이 없었던 설정을 복원한다.
        CheckBinding(legacy.Master==71 && legacy.Keys.Matches(ControlAction.Discard,"Mouse1") && legacy.Keys.Matches(ControlAction.Confirm,"KeypadEnter"),"이전 저장"); // 기존 음량과 보조키를 유지한다.
        foreach(KeyCode code in System.Enum.GetValues(typeof(KeyCode))) // 현재 Unity 버전이 전달하는 코드만 확인한다.
        {
            string id=KeyId(code);if(!AllowedKey(id) || id=="Mouse1")continue; // 드래그와 조이스틱은 편집 범위에서 제외한다.
            CheckBinding(System.IO.File.Exists(System.IO.Path.Combine(Application.streamingAssetsPath,"Control","Keyboard",id+".png")),id); // 배정 가능한 키에는 모두 이미지가 있어야 한다.
        }
        Settings(true);OpenControls();ListenFor(0);ReviewBindingInput(KeyCode.Return); // 이미 턴 종료에 쓰는 키를 입력한다.
        CheckBinding(controlError && listening==0 && editedKeys.Get(ControlAction.Discard)=="Mouse1" && !game.Locked,"키 충돌"); // 충돌로 인한 중복 실행을 막는다.
        if(key=="KeyConflict")return; // 충돌 안내가 보이는 순간을 촬영한다.
        ReviewBindingInput(KeyCode.Escape);CheckBinding(controlsOpen && listening<0,"입력 취소"); // 키 대기만 닫는다.
        ListenFor(0);ReviewBindingInput(KeyCode.Q);CloseControls(false); // 하위 창에서 취소한다.
        CheckBinding(draft.Keys.Get(ControlAction.Discard)=="Mouse1","하위 취소"); // 변경하지 않은 원래 초안을 확인한다.
        OpenControls();ListenFor(1);ReviewBindingInput(KeyCode.Space);CloseControls(true);Settings(false); // 전체 취소를 확인한다.
        CheckBinding(prefs.Keys.Get(ControlAction.Confirm)=="Return","설정 취소"); // 확정 전에는 기존 키를 유지한다.
        Settings(true);OpenControls(); // 실제로 지정할 키를 다시 선택한다.
        if(key=="KeySettings" || key=="KeySettingsEN")return; // 배정 전의 기본 키와 보조 키를 보여 준다.
        ListenFor(0);ReviewBindingInput(KeyCode.Q);ListenFor(1);ReviewBindingInput(KeyCode.Space); // 손패와 턴 확정에 새 키를 쓴다.
        ListenFor(2);ReviewBindingInput(KeyCode.P);ListenFor(3);ReviewBindingInput(KeyCode.F7); // 일시정지와 전투 검수도 변경한다.
        CloseControls(true);Settings(false,true); // 설정 화면의 최종 확인과 같은 경로를 사용한다.
        prefs=JsonUtility.FromJson<Options>(JsonUtility.ToJson(prefs));RestoreControls(prefs); // 게임을 다시 열 때와 같은 형식으로 복원한다.
        CheckBinding(prefs.Keys.Matches(ControlAction.Balance,"F7") && !prefs.Keys.Matches(ControlAction.Balance,"F8"),"검수 키 복원"); // 지정한 검수 키만 인식한다.
        ReviewBindingInput(KeyCode.P);CheckBinding(draft!=null && Time.timeScale==0,"메뉴 열기"); // P로 설정 화면을 연다.
        ReviewBindingInput(KeyCode.P);CheckBinding(draft==null && Time.timeScale>0,"메뉴 닫기"); // 같은 키로 설정 화면을 닫는다.
        var pos=CardSlot(0,6).center; // 실제 손패 맨 왼쪽 카드를 가리킨다.
        CheckBinding(!Handle(EventType.MouseDown,pos,1,KeyCode.None) && !Handle(EventType.KeyDown,pos,0,KeyCode.Delete),"기존 버리기 키 해제"); // 바뀐 키와 이전 키가 동시에 동작하지 않아야 한다.
        CheckBinding(Handle(EventType.KeyDown,pos,0,KeyCode.Q) && game.Hand.Grave.Count==1,"새 버리기 키"); // 한 장만 무덤으로 보낸다.
        CheckBinding(!Handle(EventType.KeyDown,pos,0,KeyCode.Return) && Handle(EventType.KeyDown,pos,0,KeyCode.Space) && game.Locked,"새 확정 키"); // 기존 Enter 입력을 거부하고 Space를 허용한다.
        Debug.Log("Key rebind OK defaults conflict cancel save reload Q Space P F7"); // 검수 성공 기록을 남긴다.
        Begin(); // 설정을 유지한 채 새 실습의 실제 안내를 확인한다.
    }
}
