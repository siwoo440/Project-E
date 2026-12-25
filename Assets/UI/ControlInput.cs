using UnityEngine; // 입력 이벤트와 키캡 이미지를 같은 키 코드로 다룬다.
public sealed partial class Arena // 기존 설정 초안에 키 배정 편집을 연결한다.
{
    static readonly ControlAction[] controls={ControlAction.Discard,ControlAction.Confirm,ControlAction.Pause,ControlAction.Balance}; // 조작 화면의 행 순서를 고정한다.
    static readonly string[] actionKo={"카드 버리기","턴 확정","일시정지 · 설정","전투 검수"}; // 현재 조작의 이름을 표시한다.
    static readonly string[] actionEn={"Discard card","End turn","Pause / Settings","Combat lab"}; // 영어 설정에서도 동작을 구분한다.
    static readonly string[] detailKo={"손패 위에서 턴당 한 번","배치한 소환수로 전투 진행","설정 열기 또는 닫기","로비에서 자동 경기 비교"}; // 각 키를 사용할 수 있는 상황을 설명한다.
    static readonly string[] detailEn={"Once per turn over a card","Confirm your deployment","Open or close settings","Compare matches in the lobby"}; // 사용 조건도 언어에 맞춘다.
    bool controlsOpen,controlError; // 키 변경 화면과 오류 안내를 구분한다.
    int listening=-1; // 선택한 기능에 대해서만 새 키를 받는다.
    KeyBindings editedKeys; // 선택 완료 전에는 메인 설정 초안을 변경하지 않는다.
    string controlNote=""; // 충돌한 동작이나 바뀐 설정을 설명한다.
    readonly System.Collections.Generic.HashSet<KeyCode> shortcutDown=new System.Collections.Generic.HashSet<KeyCode>(); // 키를 오래 눌러도 같은 동작이 반복되지 않게 한다.
    static string KeyId(KeyCode code) // 플랫폼에 따라 다른 이름으로 읽히는 키를 정리한다.
    {
        if(code==KeyCode.LeftCommand)return "LeftCommand"; // 왼쪽 애플 키와 메타 키의 공통 이름이다.
        if(code==KeyCode.RightCommand)return "RightCommand"; // 오른쪽 별칭도 하나의 키로 처리한다.
        return code.ToString(); // 실제 코드에 맞는 그림 파일 이름을 사용한다.
    }
    static bool AllowedKey(string id) // 이전 설정에 없는 값과 잘못된 저장 데이터를 구분한다.
    {
        if(id=="Mouse1")return true; // 마우스는 우클릭만 배정할 수 있다.
        if(!System.Enum.TryParse<KeyCode>(id,out var code) || !System.Enum.IsDefined(typeof(KeyCode),code))return false; // 임의 문자열을 그림 경로로 사용하지 않는다.
        return code!=KeyCode.None && !id.StartsWith("Mouse") && !id.StartsWith("Joystick") && !id.StartsWith("Wheel") && id==KeyId(code); // 마우스 드래그, 조이스틱과 숫자로 된 식별자를 제외한다.
    }
    static string InputKey(EventType type,int button,KeyCode code) // 입력 하나에 하나의 이름을 부여한다.
    {
        if(type==EventType.MouseDown && button==1)return "Mouse1"; // 왼쪽 드래그는 기존 배치 경로에 남긴다.
        return type==EventType.KeyDown && code!=KeyCode.None?KeyId(code):null; // 키를 뗄 때는 동작하지 않는다.
    }
    static void KeyPicture(Rect area,string key) // 화면 설정과 전투에서 동일한 키캡을 그린다.
    {
        string file=key=="Mouse1"?"Control/KeyRight":"Control/Keyboard/"+key; // 키보드와 우클릭 그림의 위치를 구분한다.
        if(ArtTexture(file)!=null)Art(file,area,ScaleMode.ScaleToFit);else Label(area,key,13); // 리소스가 없는 플랫폼에서도 조작을 확인할 수 있게 한다.
    }
    static void RestoreControls(Options values) // 키 설정이 없던 버전도 안전하게 불러온다.
    {
        values.Keys.Normalize(AllowedKey); // 손상된 슬롯만 정리하고 기존 키를 유지한다.
    }
    void OpenControls() // 메인 설정 화면에서 작업 중인 값을 복사한다.
    {
        controlsOpen=true;editedKeys=draft.Keys;listening=-1;controlNote="";controlError=false; // 새로 열 때 이전 입력 대기를 초기화한다.
    }
    void CloseControls(bool apply) // 조작 화면의 취소와 선택 완료를 구분한다.
    {
        if(apply)draft.Keys=editedKeys; // 전체 설정의 확인을 누르기 전까지는 현재 게임에 적용하지 않는다.
        listening=-1;controlsOpen=false;controlNote="";controlError=false; // 키 대기와 충돌 안내를 닫는다.
    }
    void ListenFor(int row) // 현재 선택한 키를 다시 누르면 입력 대기를 해제한다.
    {
        listening=listening==row?-1:row;controlNote="";controlError=false; // 새 행의 이름과 안내만 남긴다.
    }
    void ReceiveBinding(string id) // 실제 입력을 검증하고 중복이라면 현재 키를 유지한다.
    {
        bool en=draft.English;var names=en?actionEn:actionKo; // 선택한 언어로 변경 결과를 알려 준다.
        if(!AllowedKey(id)) // 게임에 전달되지 않는 입력은 등록하지 않는다.
        {
            controlNote=en?"Choose a keyboard key or right-click.":"키보드 키 또는 마우스 오른쪽 버튼을 사용하세요.";controlError=true;return; // 다른 키를 기다린다.
        }
        for(int i=0;i<controls.Length;i++) // 주 키가 같은 동작이 있는지 찾는다.
        {
            if(i==listening || editedKeys.Get(controls[i])!=id)continue; // 자기 키의 재입력은 허용한다.
            controlNote=en?"Already used by "+names[i]+". Try another key.":names[i]+"에 사용 중입니다. 다른 키를 눌러 주세요.";controlError=true;return; // 먼저 지정한 키를 몰래 지우지 않는다.
        }
        if(!editedKeys.TryAssign(controls[listening],id))return; // 지원하는 키만 저장한다.
        controlNote=names[listening]+(en?" updated.":" 키를 변경했습니다.");controlError=false;listening=-1; // 성공한 행은 즉시 새 이미지로 표시한다.
    }
    void OnApplicationFocus(bool focused) // 창을 벗어날 때 키 해제 신호를 놓쳐도 잠기지 않게 한다.
    {
        if(!focused){shortcutDown.Clear();listening=-1;rivalPressed=Rect.zero;} // 복귀할 때 새 입력부터 받는다.
    }
    void RouteControls(Event e) // 설정창을 먼저 처리해 키 변경이 게임 동작으로 전달되지 않게 한다.
    {
        if(HandleRivalPointer(e.type,e.mousePosition,e.button)){e.Use();return;} // 그리기 전에 상대 덱의 클릭을 한 번만 전달한다.
        if(e.type==EventType.KeyUp){shortcutDown.Remove(e.keyCode);return;} // 다음 물리 입력을 받을 준비를 한다.
        string id=InputKey(e.type,e.button,e.keyCode);if(id==null)return; // 포인터 이동과 왼쪽 클릭에는 관여하지 않는다.
        bool escape=id=="Escape"; // 설정 안에서 취소는 항상 Esc로 할 수 있다.
        if(draft==null && screen=="Deck" && GUI.GetNameOfFocusedControl()=="DeckQuery" && !escape)return; // 카드 검색 중에는 문자 입력을 우선한다.
        if(e.type==EventType.KeyDown && !shortcutDown.Add(e.keyCode)){e.Use();return;} // 키 반복으로 메뉴가 열리고 닫히는 일을 방지한다.
        if(filterOpen && draft==null){if(escape)filterOpen=false;e.Use();return;} // 취소 키로 임시 선택만 버리고 필터 창을 닫는다.
        if(orderOpen && draft==null){if(escape)orderOpen=false;e.Use();return;} // 정렬 창에서는 취소 키만 처리한다.
        if(controlsOpen) // 키 입력 대기와 조작 설정 취소를 분리한다.
        {
            if(escape){if(listening>=0)ListenFor(listening);else CloseControls(false);} // Esc는 입력 대기 또는 조작 설정만 한 단계 취소한다.
            else if(listening>=0)ReceiveBinding(id); // 선택 중인 기능이 있을 때만 배정한다.
            e.Use();return; // 중복 키도 아래 화면으로 전달하지 않는다.
        }
        if(draft==null && screen=="RivalDeck" && escape){CloseRivalDeck();e.Use();return;} // 상대 덱에서 이스케이프를 누르면 경기 선택으로 돌아간다.
        if(prefs.Keys.Matches(ControlAction.Pause,id) || escape && (draft!=null || screen=="Start")) // 설정 내부의 안전한 뒤로 가기 동작을 유지한다.
        {
            if(videoOpen)CloseDisplay(false);else PauseEscape(); // 확인하지 않은 설정은 취소한다.
            e.Use(); // 같은 입력이 턴이나 메뉴를 연속으로 바꾸지 않게 한다.
        }
    }
}
