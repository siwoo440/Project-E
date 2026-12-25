using UnityEngine; // 화면 설정과 일시정지를 담당한다.
public sealed partial class Arena // 전투 시간과 입력을 동시에 정지한다.
{
    static Options prefs=new Options();Options draft; // 적용 값과 수정 값을 나누어 둔다.
    static readonly string[] speeds={"1×","1.5×","2×"}; // 설정값과 버튼 순서를 일치시킨다.
    static bool ChoiceButton(Rect area,string text,bool selected,int size=18) // 배속과 등급 등 선택된 항목만 금색 원화와 체크로 강조한다.
    {
        var face=ButtonFace(area); // 기본 버튼과 같은 방식으로 입력에 반응한다.
        if(selected) // 색상 외에도 체크 표시로 현재 선택값을 알린다.
        {
            Art("Control/Selected",new Rect(face.x-1,face.y-3,face.width+2,face.height+6)); // 투명 여백을 보정해 파란 버튼과 같은 크기로 그린다.
            var saved=GUI.matrix; // 해상도별 확대 비율을 보존한다.
            float inset=face.width<100?17:Mathf.Max(28,face.width*.15f); // 짧은 등급과 긴 자동 환산 버튼의 여백을 따로 계산한다.
            var joint=new Vector2(face.x+inset,face.center.y+3); // 체크를 글자 왼쪽에 놓는다.
            GUI.matrix=Diagonal(joint); // 두 획을 체크 모양으로 기울인다.
            Fill(new Rect(-7,-2,9,3),navy); // 왼쪽의 짧은 획을 그린다.
            Fill(new Rect(-1,-12,3,13),navy); // 오른쪽으로 올라가는 긴 획을 그린다.
            GUI.matrix=saved; // 숫자는 기울이지 않고 중앙에 맞춘다.
            face.x+=7;Ink(face,text,size); // 밝은 금색 위에 진한 글자를 놓는다.
        }
        else // 선택하지 않은 버튼은 기본 모양을 유지한다.
        {
            Art("Blue",face);Label(face,text,size); // 파란 면에 흰색 글자를 표시한다.
        }
        return GUI.Button(area,"",GUIStyle.none); // 원래 영역 안에서 마우스를 놓았을 때만 선택한다.
    }
    void SelectSpeed(int index) // 확인하기 전까지 편집 중인 배속만 변경한다.
    {
        if(draft==null || index<0 || index>=speeds.Length || draft.Speed==index)return; // 잘못된 선택과 같은 값의 중복 입력을 무시한다.
        draft.Speed=index; // 다음 화면 갱신부터 새 버튼 한 개만 선택 상태로 표시한다.
        Cue("01"); // 다른 설정 버튼과 같은 클릭음을 재생한다.
    }
    void Settings(bool open,bool save=false) // 설정 진입과 이탈을 한곳에서 처리한다.
    {
        drag=-1; // 설정을 열 때 들고 있는 카드를 내려놓는다.
        controlsOpen=false;listening=-1; // 바깥 설정을 닫거나 다시 열면 키 변경 대기를 해제한다.
        pauseChoice=PauseChoice.None; // 새 메뉴를 열거나 닫을 때 이전의 확인 상태를 버린다.
        videoOpen=false;if(open)videoPicked=false; // 상위 설정을 새로 열면 하위 메뉴의 임시 선택을 초기화한다.
        if(open){draft=prefs.Copy();Time.timeScale=0;return;} // 전투 행동과 컷인 시간을 정지한다.
        if(save && draft!=null) // 확인한 경우에만 적용한다.
        {
            prefs=draft; // 선택한 언어와 속도를 반영한다.
            if(!capturing){PlayerPrefs.SetString("options",JsonUtility.ToJson(prefs));PlayerPrefs.Save();} // 진행 저장과 별도로 유지한다.
            if(!capturing && videoPicked)ApplyDisplay(prefs.Video); // 검수에서는 저장과 화면 변경을 모두 막고 일반 확인에서만 실제 옵션을 적용한다.
        }
        videoPicked=false; // 적용 또는 취소를 마친 상태를 다음 메뉴로 넘기지 않는다.
        draft=null;Time.timeScale=screen=="Battle"?prefs.Rate:1;ApplyAudio(prefs); // 원래 설정으로 취소하거나 확정한 상태로 복귀한다.
    }
    int Volume(int y,string name,int amount) // 백분율을 변경한다.
    {
        Ink(new Rect(380,y,160,40),name,18); // 조절하는 대상을 표시한다.
        var track=new Rect(548,y+6,229,28); // 작은 손잡이 주위까지 클릭 가능한 영역으로 사용한다.
        var old=GUI.color;GUI.color=Color.clear; // 기본 회색 트랙은 입력 처리만 담당한다.
        int value=Mathf.RoundToInt(GUI.HorizontalSlider(track,amount,0,100));GUI.color=old; // 키보드와 마우스로 조정한 수치를 받아 온다.
        float x=track.x+6+(track.width-12)*value/100f; // 양쪽 끝의 손잡이 여백을 유지한다.
        RoundBand(new Rect(track.x,y+15,track.width,10),navy,5); // 어두운 트랙 위에 선택량을 강조한다.
        RoundBand(new Rect(track.x+2,y+17,x-track.x,6),new Color(.16f,.55f,.98f),3); // 현재 음량까지 채운다.
        RoundBand(new Rect(x-11,y+9,22,22),navy,11); // 손잡이 그림자를 둔다.
        RoundBand(new Rect(x-8,y+12,16,16),gold,8); // 금장 손잡이로 조절 위치를 알린다.
        RoundBand(new Rect(x-4,y+14,8,5),Color.white,2); // 밝은 반사광으로 조절점을 구분한다.
        Ink(new Rect(794,y,89,40),value+"%",18);return value; // 실제 적용할 백분율을 확인한다.
    }
    void OptionsMenu() // 설정창 외의 입력을 막는다.
    {
        if(draft==null) // 평상시에는 하나의 버튼만 보인다.
        {
            if(screen=="Battle") // 현재 턴을 유지하고 일시정지한다.
            {
                var icon=new Rect(1227,8,45,45);Art("Icon/Pause",icon); // 소환사 초상 오른쪽 위에 두어 칸을 가리지 않는다.
                if(GUI.Button(icon,"",GUIStyle.none))Settings(true); // 버튼으로 일시정지한다.
            }
            return; // 설정창을 숨긴다.
        }
        Fill(new Rect(0,0,1280,720),new Color(.01f,.04f,.12f,.64f)); // 배경과 메뉴를 구분한다.
        if(CanInterrupt && pauseChoice!=PauseChoice.None){PauseConfirm();return;} // 확인창 아래의 설정을 조작할 수 없게 한다.
        if(controlsOpen){ControlMenu();return;} // 입력을 받는 동안에는 다른 설정을 가린다.
        if(videoOpen){DisplayMenu();return;} // 화면 설정에 들어가면 아래쪽 메뉴 입력을 차단한다.
        Art("Frame/Panel",new Rect(313,51,654,618)); // 설정판을 배치한다.
        Art("Control/Tab",new Rect(399,86,479,64));Label(new Rect(401,86,452,64),screen=="Battle"?"일시정지   ·   설정":"설정",25); // 현재 정지 상태를 명시한다.
        draft.Master=Volume(172,"전체 음량",draft.Master);draft.Music=Volume(227,"배경 음악",draft.Music);draft.Sfx=Volume(282,"효과음",draft.Sfx); // 세 채널의 음량을 선택한다.
        bool en=draft.English; // 변경 중인 언어를 새 버튼에 반영한다.
        if(Button(new Rect(363,336,179,55),draft.Mute?"음소거 ON":"음소거 OFF",16))draft.Mute=!draft.Mute; // 음소거를 즉시 미리 듣는다.
        if(Button(new Rect(550,336,179,55),(en?"Display":"화면 설정")+(videoPicked?" *":""),17)){OpenDisplay();return;} // 화면 변경 여부를 표시한다.
        bool keysChanged=System.Array.Exists(controls,a=>draft.Keys.Get(a)!=prefs.Keys.Get(a)); // 저장되지 않은 키 변경을 별표로 구분한다.
        if(Button(new Rect(737,336,179,55),(en?"Controls":"조작 키")+(keysChanged?" *":""),17)){OpenControls();return;} // 별도 키 배정 화면을 연다.
        ApplyAudio(draft); // 슬라이더 변경을 미리 듣는다.
        Ink(new Rect(363,404,168,50),"전투 속도",17); // 전투 중에만 적용할 배속을 알린다.
        for(int i=0;i<speeds.Length;i++) // 1배, 1.5배, 2배를 선택한다.
        {
            var area=new Rect(527+i*119,401,113,55); // 각 배속의 클릭 범위와 간격을 유지한다.
            if(ChoiceButton(area,speeds[i],i==draft.Speed))SelectSpeed(i); // 선택이 바뀌면 이전 버튼은 원래 색으로 돌아간다.
        }
        Ink(new Rect(363,473,168,49),"언어",18); // 적용 예정 언어를 표시한다.
        if(Button(new Rect(530,469,348,56),draft.English?"English":"한국어",18))draft.English=!draft.English; // 한국어와 영어를 바꾼다.
        Ink(new Rect(358,525,560,28),draft.English?"English covers menus and card names. Lessons are in Korean.":"영어는 메뉴와 카드명에 적용되며 실습 대사는 한국어입니다.",14); // 영어 적용 범위를 안내한다.
        PauseActions(); // 경기 도중에만 재시작과 포기 메뉴를 제공한다.
        if(draft==null)return; // 계속하기로 정지 상태를 풀었다면 추가 입력을 무시한다.
        if(Button(new Rect(394,557,226,63),"취소"))Settings(false); // 기존 설정을 복구한다.
        if(Button(new Rect(648,557,226,63),"확인"))Settings(false,true); // 새 설정을 확정한다.
    }
}
