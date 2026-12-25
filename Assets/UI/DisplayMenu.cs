using UnityEngine; // 사용자 확인을 받은 화면 설정을 실제 렌더링에 연결한다.
public sealed partial class Arena // 기존 설정과 전투 정지 상태 안에서 화면 옵션을 편집한다.
{
    static FilterMode artworkFilter=FilterMode.Bilinear; // 아직 불러오지 않은 원화에도 동일한 확대 필터를 적용한다.
    bool videoOpen,videoPicked;VideoOptions videoEdit; // 화면 탭 안에서만 사용하는 임시 값을 유지한다.
    void ApplyDisplay(VideoOptions next) // 저장된 설정 복원과 일반 사용자의 확인에만 반응한다.
    {
        if(capturing)return; // 검수 모드에서는 창·프레임·필터에 어떤 변경도 적용하지 않는다.
        if(next.Frames==30 || next.Frames==60)QualitySettings.vSyncCount=0; // 선택한 프레임 제한보다 수직 동기화가 우선하지 않게 한다.
        Application.targetFrameRate=next.FrameCap; // 실제 렌더링 빈도를 선택한 값으로 제한한다.
        artworkFilter=next.Sharp?FilterMode.Point:FilterMode.Bilinear; // 원화의 확대 방식으로 선명하게와 부드럽게를 구별한다.
        foreach(var image in cache.Values)if(image!=null)image.filterMode=artworkFilter; // 이전에 불러온 원화를 다시 읽지 않고도 선택을 반영한다.
        bool resize=next.HasSize; // 언어나 음량만 확인한 경우 창 크기는 유지한다.
        bool modeChange=next.ModeChosen; // 명시적으로 고른 모드만 적용한다.
        if(!resize && !modeChange)return; // 기존 화면 설정이 없다면 운영체제에서 받은 창을 그대로 사용한다.
        var mode=modeChange?(next.Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed):Screen.fullScreenMode; // 바탕 화면 해상도를 바꾸지 않는 전체화면을 쓴다.
        int width=resize?next.Width:Screen.width,height=resize?next.Height:Screen.height; // 모드만 바꿀 때는 게임의 기존 렌더링 크기를 쓴다.
        if(width>0 && height>0 && (Screen.width!=width || Screen.height!=height || Screen.fullScreenMode!=mode))Screen.SetResolution(width,height,mode); // 필요한 경우에만 게임 창을 변경한다.
    }
    void OpenDisplay() // 기존 설정창의 다른 편집 내용은 그대로 남긴다.
    {
        if(draft==null)return; // 설정창이 닫혀 있다면 화면 편집을 열지 않는다.
        videoEdit=draft.Video;videoOpen=true; // 이전에 선택한 값을 복사해 확인 전 변경을 격리한다.
    }
    void CloseDisplay(bool keep) // 화면 탭에서 나갈 때 실제 변경은 아직 반영하지 않는다.
    {
        if(keep && videoOpen && draft!=null){draft.Video=videoEdit;videoPicked=true;} // 선택 완료를 눌렀을 때만 상위 설정에 전달한다.
        videoOpen=false; // 취소 또는 완료 후 정지 메뉴로 돌아간다.
    }
    void DisplayPair(int y,string caption,string first,string second,bool right,int row) // 창 방식과 프레임 제한 및 필터를 두 개의 버튼으로 정렬한다.
    {
        Ink(new Rect(321,y,164,57),caption,18); // 왼쪽에 항목 이름을 놓는다.
        for(int i=0;i<2;i++) // 현재 설정에 대응하는 버튼만 선택 상태로 그린다.
        {
            bool choice=i==1; // 오른쪽 선택지를 나타낸다.
            if(!ChoiceButton(new Rect(500+234*i,y,224,57),choice?second:first,right==choice,17))continue; // 실제 클릭한 행과 열만 처리한다.
            if(row==0)videoEdit.ChooseMode(choice); // 테두리 없는 전체화면 또는 창 모드를 선택한다.
            else if(row==1)videoEdit.Frames=choice?60:30; // 초당 표시할 최대 프레임 수를 선택한다.
            else videoEdit.Sharp=choice; // 부드러운 보간 또는 선명한 점 필터를 선택한다.
            Cue("01"); // 즉시 버튼 선택음을 재생한다.
        }
    }
    void DisplayMenu() // 기존 설정에서 화면 항목만 따로 열어 보여 준다.
    {
        bool en=prefs.English; // 이미 적용된 메뉴 언어를 사용한다.
        Art("Frame/Panel",new Rect(245,37,790,646)); // 테두리가 있는 중앙 화면 설정판을 표시한다.
        Art("Control/Tab",new Rect(402,71,476,66)); // 설정 제목을 남색 띠에 표시한다.
        Label(new Rect(408,71,436,66),en?"Display settings":"화면 설정",25); // 화면 전용 메뉴임을 분명하게 알린다.
        bool full=videoEdit.FullscreenOr(Screen.fullScreen); // 전체화면을 설정하지 않았다면 실제 창 상태로 표시한다.
        int w=videoEdit.WidthOr(Screen.width),h=videoEdit.HeightOr(Screen.height); // 설정이 없는 사용자에게는 현재 크기를 먼저 보여 준다.
        Art("Control/ListRow",new Rect(315,149,650,53)); // 현재와 선택 중인 렌더링 해상도를 비교한다.
        Ink(new Rect(324,151,632,49),(en?"Current  ":"현재  ")+Screen.width+" × "+Screen.height+(en?"     /     Selected  ":"     /     선택  ")+w+" × "+h,17); // 적용 전까지 실제 창 크기는 유지된다.
        for(int i=0;i<3;i++) // 지원하는 가로 해상도를 한 줄에 배치한다.
        {
            int width=1280+320*i,height=720+180*i; // 원화 표시가 늘어나지 않는 세 가지 크기를 계산한다.
            if(ChoiceButton(new Rect(316+i*220,218,208,59),width+" × "+height,w==width && h==height,17)){videoEdit.ChooseSize(i);Cue("01");} // 고른 해상도만 임시 상태에 반영한다.
        }
        DisplayPair(298,en?"Window mode":"화면 모드",en?"Windowed":"창 모드",en?"Fullscreen":"전체화면",full,0); // 창 표시 방식을 선택한다.
        DisplayPair(370,en?"Frame limit":"프레임 제한","30 FPS","60 FPS",videoEdit.FrameCap==60,1); // 원하는 최대 프레임을 선택한다.
        DisplayPair(442,en?"Image filter":"이미지 필터",en?"Smooth":"부드럽게",en?"Sharp":"선명하게",videoEdit.Sharp,2); // 모든 게임 이미지의 필터링 품질을 고른다.
        Ink(new Rect(300,506,680,53),en?"Select Done, then Apply in Settings to save.":"선택 완료 후 설정창에서 확인을 눌러야 적용됩니다.",17); // 적용과 취소의 기준을 안내한다.
        if(Button(new Rect(377,570,247,66),"취소",19)){CloseDisplay(false);return;} // 이전에 고른 화면 설정으로 돌아간다.
        if(Button(new Rect(655,570,247,66),en?"Done":"선택 완료",19))CloseDisplay(true); // 상위 창의 확인 전까지는 실제 화면을 바꾸지 않는다.
    }
}
