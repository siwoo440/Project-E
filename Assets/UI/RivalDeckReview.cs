using UnityEngine; // 검수 중에도 실제 화면의 클릭 범위와 키 배정을 확인한다.

public sealed partial class Arena // 사용자 프로필을 건드리지 않고 상대 덱의 화면 이동을 검수한다.
{
    void DeckPress(Vector2 point,Vector2? release=null) // 실제 게임의 좌표 판정으로 누름과 뗌을 검사한다.
    {
        RouteControls(new Event{type=EventType.MouseDown,button=0,mousePosition=point}); // 검수용 플레이어 안에서만 마우스 누름을 전달한다.
        RouteControls(new Event{type=EventType.MouseUp,button=0,mousePosition=release??point}); // 다른 영역에서 놓는 동작도 재현한다.
    }
    void InspectRivalInput(bool english) // 잠긴 경기 미리보기에서도 버튼과 카드 선택을 확인한다.
    {
        prefs.English=english;screen="Stages";previewStage=3;profile.Unlocked=1; // 성운관 경기를 잠금 상태로 고른다.
        string before=JsonUtility.ToJson(profile);int original=selectedStage; // 읽기 전용 확인을 위해 모든 플레이어 항목을 남긴다.
        DeckPress(new Vector2(693,606),new Vector2(925,607)); // 다른 버튼에서 떼면 어느 쪽도 실행하면 안 된다.
        if(screen!="Stages")throw new System.Exception("상대 덱 드래그 취소 실패"); // 다른 메뉴로 이동하는 경우도 검출한다.
        DeckPress(new Vector2(693,606)); // 버튼의 카드 뒷면 그림을 직접 누른다.
        if(screen!="RivalDeck" || rivalChoice.Art!="EX-01")throw new System.Exception("카드 뒷면으로 열지 못함 "+screen); // 첫 소환수와 화면 이동을 확인한다.
        DeckPress(RivalCardBox(4,3).center); // 왼쪽 목록에서 비네스 드래곤을 고른다.
        if(rivalChoice.Art!="R-10")throw new System.Exception("상대 카드 상세 선택 오류"); // 선택한 원본만 강조해야 한다.
        DeckPress(new Vector2(1091,290)); // 두 번째 턴 가운데 파이어스파크를 누른다.
        if(rivalChoice.Art!="N-03")throw new System.Exception("상대 턴 목록 상세 선택 오류"); // 같은 종류가 둘 나오는 턴을 검사한다.
        DeckPress(new Vector2(1040,610)); // 경기 선택으로 돌아가는 버튼을 누른다.
        if(screen!="Stages" || previewStage!=3)throw new System.Exception("경기 선택 복귀 오류"); // 직전 경기 번호가 유지돼야 한다.
        DeckPress(new Vector2(772,610)); // 버튼의 글자 부분으로 다시 들어간다.
        if(screen!="RivalDeck" || rivalChoice.Art!="EX-01")throw new System.Exception("상대 덱 다시 열기 실패"); // 첫 카드로 초기화한다.
        ReviewBindingInput(KeyCode.Escape); // 실제 키 처리 경로로 뒤로 가기를 누른다.
        if(screen!="Stages" || draft!=null || previewStage!=3 || selectedStage!=original || CanEnterStage(3) || before!=JsonUtility.ToJson(profile))throw new System.Exception("상대 덱 열람 이후 저장 또는 잠금 변경"); // 선택과 열람은 소유권이나 진행도를 바꾸지 않는다.
        Debug.Log("Rival input OK back art label card turn button escape lock profile"); // 카드와 턴 목록 양쪽의 검수 결과를 기록한다.
    }
    void RivalDeckFrame(string key) // 실제 경기별 카드 및 반복 소환 구성을 비교한다.
    {
        prefs.English=key.EndsWith("EN",System.StringComparison.Ordinal); // 한국어와 영어 대사를 분리한다.
        int stage=key[8]-'0';OpenRivalDeck(stage); // 지정한 경기의 실제 카드 정보를 펼친다.
        var info=Match.Describe(stage); // 전투와 같은 상대 목록을 확인한다.
        if(key.Contains("Last"))SelectRivalCard(info.Opponents[info.Opponents.Length-1]); // 긴 기술 설명과 높은 등급 표시를 검사한다.
        if(ArtTexture("Cards/Back")==null || !System.Array.TrueForAll(info.Opponents,c=>ArtTexture("Cards/"+c.Art)!=null && ArtTexture("Units/"+c.Art)!=null))throw new System.Exception("상대 덱 원화 누락"); // 카드와 전투용 이미지가 모두 있어야 한다.
        Debug.Log("Rival deck OK "+stage+" turns "+info.Lineup.Length+" summons "+info.Total+" selected "+rivalChoice.Art); // 한 주기의 화면 합계와 선택 대상을 남긴다.
    }
}
