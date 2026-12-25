using System; // 화면 설정을 기존 음량 및 언어 설정과 함께 직렬화한다.
[Serializable] // 설정을 저장할 때 선택한 값만 기록한다.
public struct VideoOptions // 옵션 복사 시 미확정 상태가 원본과 분리되도록 값 형식을 사용한다.
{
    public int Width,Height,Frames; // 해상도가 0인 이전 저장은 실행 중인 창 크기를 그대로 사용한다.
    public bool ModeChosen,Fullscreen,Sharp; // 창 표시 선택 여부와 전체화면, 필터링을 구별한다.
    public int FrameCap => Frames==30?30:60; // 이전 저장 또는 범위 밖 값에는 기본 60프레임을 사용한다.
    public bool HasSize => Width==1280 && Height==720 || Width==1600 && Height==900 || Width==1920 && Height==1080; // 지원하는 세 가지 가로 해상도만 적용한다.
    public int WidthOr(int current) => HasSize?Width:current; // 선택하지 않은 화면 가로 길이는 현재 값을 우선한다.
    public int HeightOr(int current) => HasSize?Height:current; // 저장한 높이가 올바르지 않으면 현재 창 크기를 유지한다.
    public bool FullscreenOr(bool current) => ModeChosen?Fullscreen:current; // 창 모드가 지정되지 않았다면 게임을 실행한 방식을 보존한다.
    public void ChooseSize(int index) // 화면 메뉴에서 제공하는 세 가지 선택만 받는다.
    {
        if(index<0 || index>2)return; // 범위 밖의 값을 선택하더라도 기존 정보를 보존한다.
        Width=1280+320*index;Height=720+180*index; // 모든 선택지에서 16대 9 화면 비율을 유지한다.
    }
    public void ChooseMode(bool full) // 창 모드와 테두리 없는 전체화면을 전환한다.
    {
        ModeChosen=true;Fullscreen=full; // 처음 설정한 모드를 다음 실행에서도 기억한다.
    }
}
