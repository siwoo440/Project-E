using UnityEngine; // 게임의 금장 패널과 키캡을 사용한다.
public sealed partial class Arena // 한 화면에서 배정과 취소를 처리한다.
{
    static string ExtraKey(KeyBindings bindings,ControlAction action) // 보조 입력을 다른 기능이 쓰지 않을 때만 표시한다.
    {
        string other=action==ControlAction.Discard?"Delete":action==ControlAction.Confirm?"KeypadEnter":null; // 기존 키보드 보조 동작이다.
        return other!=null && bindings.Get(action)!=other && bindings.Matches(action,other)?other:null; // 현재도 작동하는 키 그림만 남긴다.
    }
    void BindingRow(int i,bool en) // 기능 설명과 실제 배정 키를 한 줄로 놓는다.
    {
        int y=183+i*77;bool active=listening==i;var action=controls[i]; // 기능 네 가지의 간격을 통일한다.
        var row=new Rect(279,y,722,74); // 행 전체를 눌러 배정을 바꿀 수 있다.
        Art("Control/ListRow",row); // 조작별로 밝은 카드 바탕을 표시한다.
        if(active)RoundBand(new Rect(292,y+12,5,50),new Color(.98f,.63f,.06f),2); // 입력 대기 중인 행만 금색으로 표시한다.
        Ink(new Rect(300,y+8,246,30),(en?actionEn:actionKo)[i],20); // 조작 이름을 크게 표시한다.
        Ink(new Rect(300,y+37,246,28),(en?detailEn:detailKo)[i],14); // 입력 가능한 상황을 설명한다.
        Fill(new Rect(552,y+13,1,48),new Color(.73f,.54f,.27f,.48f)); // 키캡과 설명을 분리한다.
        var key=editedKeys.Get(action);var extra=ExtraKey(editedKeys,action); // 임시 배정값에서 유효한 두 키를 찾는다.
        KeyPicture(new Rect(extra==null?641:575,y+10,84,54),key); // 보조 키가 없으면 중앙에 둔다.
        if(extra!=null) // 우클릭과 Enter의 기본 보조키를 보여 준다.
        {
            Ink(new Rect(661,y+14,46,46),en?"or":"또는",14); // 동시에 누를 조합과 구별한다.
            KeyPicture(new Rect(708,y+10,84,54),extra); // 보조키에도 동일한 키캡 이미지를 쓴다.
        }
        var button=ButtonFace(new Rect(819,y+10,157,53)); // 선택한 행에서는 같은 버튼으로 대기를 취소한다.
        if(active){Art("Control/Selected",button);Ink(button,en?"Cancel":"입력 취소",17);} // 대기 상태를 금색으로 표시한다.
        else{Art("Blue",button);Label(button,en?"Rebind":"키 변경",17);} // 평소에는 파란색 변경 버튼을 사용한다.
        if(GUI.Button(row,"",GUIStyle.none)){ListenFor(i);Cue("01");} // 버튼과 키 그림 모두 같은 입력을 받는다.
    }
    void ControlMenu() // 현재 게임을 멈춘 채 키만 편집한다.
    {
        bool en=draft.English; // 설정에서 선택 중인 언어를 사용한다.
        Art("Frame/Archive",new Rect(232,22,816,676)); // 넓은 금장 패널에 네 가지 기능을 담는다.
        Label(new Rect(302,51,676,69),en?"Key bindings":"조작 키 설정",29); // 상단에 화면 제목을 표시한다.
        Ink(new Rect(265,137,750,41),en?"Choose an action, then press a key or right-click.":"기능을 선택한 뒤 원하는 키를 누르거나 마우스 오른쪽 버튼을 클릭하세요.",17); // 처음 바꾸는 사용자를 안내한다.
        for(int i=0;i<controls.Length;i++)BindingRow(i,en); // 네 가지 주 키와 보조키를 그린다.
        var area=new Rect(282,505,716,54); // 배정 결과와 저장 안내를 한 곳에 둔다.
        string note=controlNote; // 중복 경고를 선택 완료 전에 보여 준다.
        if(note.Length==0)note=listening>=0?(en?"Waiting for input. Esc cancels.":"키 입력 대기 중입니다. Esc로 취소할 수 있습니다."):(en?"Select Done, then Confirm in Settings to save.":"선택 완료 후 설정 화면에서 확인을 누르면 저장됩니다."); // 선택과 실제 저장 시점을 안내한다.
        RoundBand(area,controlError?new Color(.50f,.08f,.12f):navy,8); // 충돌은 붉은 안내판으로 표시한다.
        if(listening>=0) // Esc를 취소용으로 남기면서 실제 배정할 방법도 제공한다.
        {
            area.width-=125; // 오른쪽의 Esc 배정 버튼 자리를 확보한다.
            if(Button(new Rect(870,510,120,44),en?"Bind Esc":"Esc 지정",14))ReceiveBinding("Escape"); // 특별한 키도 마우스로 지정할 수 있다.
        }
        Label(area,note,16); // 경고, 대기, 저장 안내 중 한 가지만 표시한다.
        if(Button(new Rect(280,578,216,64),en?"Defaults":"기본값 복원",18)) // 초기 배정도 전체 설정에서 확인한 뒤 적용한다.
        {
            editedKeys=new KeyBindings();listening=-1;controlError=false;controlNote=en?"Default keys restored.":"기본 키로 되돌렸습니다."; // 다른 설정은 건드리지 않는다.
        }
        if(Button(new Rect(533,578,214,64),en?"Cancel":"취소",18)){CloseControls(false);return;} // 메인 설정의 키 배정을 보존한다.
        if(Button(new Rect(782,578,218,64),en?"Done":"선택 완료",18))CloseControls(true); // 다른 설정과 한 번에 저장할 준비를 한다.
    }
}
