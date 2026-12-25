using UnityEngine; // 검수 플레이어 안에서만 설정의 메모리 상태와 화면 유지 여부를 검사한다.
public sealed partial class Arena // 운영체제 창과 실제 저장을 건드리지 않는 설정 검사다.
{
    void VerifyDisplay(string key) // 창 표시와 필터를 바꾸지 않고 설정 취소와 메모리 복원을 확인한다.
    {
        if(!capturing)return; // 플레이어의 일반 실행 경로에서는 검수를 진행하지 않는다.
        var saved=prefs.Copy();int w=Screen.width,h=Screen.height,fps=Application.targetFrameRate,sync=QualitySettings.vSyncCount; // 검수 전 해상도와 렌더링 상태를 보관한다.
        var originalMode=Screen.fullScreenMode;var originalFilter=artworkFilter; // 실제 창 모드와 이미지 필터를 확인용으로 기억한다.
        var empty=new VideoOptions(); // 구버전 설정에서 화면 항목이 비어 있는 상황을 재현한다.
        if(empty.WidthOr(1376)!=1376 || empty.HeightOr(774)!=774 || !empty.FullscreenOr(true) || empty.FullscreenOr(false) || empty.FrameCap!=60)throw new System.InvalidOperationException("기본 창 유지 실패"); // 임의 크기의 창을 지정 크기로 강제하지 않는다.
        screen="Battle";Begin();Settings(true);OpenDisplay(); // 기존 설정에서 화면 설정으로 들어간다.
        for(int i=0;i<3;i++) // 세 가지 해상도의 선택과 화면 비율을 검사한다.
        {
            videoEdit.ChooseSize(i); // 실제 메뉴에서 사용하는 선택 함수를 호출한다.
            if(!videoEdit.HasSize || videoEdit.Width!=1280+320*i || videoEdit.Height!=720+180*i)throw new System.InvalidOperationException("게임 해상도 불일치"); // 크기와 표시 순서를 검증한다.
        }
        videoEdit.ChooseMode(true);videoEdit.Frames=30;videoEdit.Sharp=true;CloseDisplay(false); // 첫 번째 변경은 화면 탭 안에서 취소한다.
        if(videoOpen || videoPicked || !draft.Video.Equals(saved.Video))throw new System.InvalidOperationException("화면 탭 취소 실패"); // 취소한 설정이 상위 창에 넘어오면 안 된다.
        OpenDisplay();videoEdit.ChooseSize(1);videoEdit.ChooseMode(false);CloseDisplay(true); // 화면 탭에서만 선택을 마친다.
        if(!videoPicked || draft.Video.Width!=1600 || !prefs.Video.Equals(saved.Video))throw new System.InvalidOperationException("화면 선택 격리 오류"); // 확인 전에는 임시 값만 수정해야 한다.
        Settings(false); // 상위 설정에서 변경 전체를 취소한다.
        if(!prefs.Video.Equals(saved.Video))throw new System.InvalidOperationException("설정 전체 취소 실패"); // 기존에 저장된 선택을 보존한다.
        Settings(true);OpenDisplay();videoEdit.ChooseSize(2);videoEdit.ChooseMode(true);videoEdit.Frames=30;videoEdit.Sharp=true; // 실제 화면과 다른 설정을 준비한다.
        CloseDisplay(true);Settings(false,true); // 검수 모드의 확인은 임시 메모리만 갱신한다.
        var restored=JsonUtility.FromJson<Options>(JsonUtility.ToJson(prefs)).Video; // 운영체제 저장 영역을 통하지 않고 직렬화 결과를 다시 읽는다.
        if(restored.Width!=1920 || restored.Height!=1080 || restored.FrameCap!=30 || !restored.ModeChosen || !restored.Fullscreen || !restored.Sharp)throw new System.InvalidOperationException("화면 선택 복원 실패"); // 확정된 각 선택이 보존되어야 한다.
        if(w!=Screen.width || h!=Screen.height || originalMode!=Screen.fullScreenMode || originalFilter!=artworkFilter || fps!=Application.targetFrameRate || sync!=QualitySettings.vSyncCount)throw new System.InvalidOperationException("검수 중 창 또는 그래픽 상태 변경"); // 검수 빌드는 실제 창과 그래픽 상태를 그대로 유지한다.
        prefs=saved;prefs.English=key=="VideoEN";Settings(true);OpenDisplay(); // 검수 입력을 버리고 촬영할 상태만 다시 준비한다.
        if(key!="VideoDefault"){videoEdit.ChooseSize(prefs.English?2:1);videoEdit.ChooseMode(prefs.English);videoEdit.Frames=prefs.English?30:60;videoEdit.Sharp=prefs.English;} // 대표 화면은 선택 전과 후의 크기를 비교할 수 있게 한다.
        Debug.Log("Display OK 720p 900p 1080p cancel confirm JSON restore, unchanged "+w+"x"+h+" "+originalMode); // 실제 표시 해상도와 모드를 검증 로그에 남긴다.
    }
}
