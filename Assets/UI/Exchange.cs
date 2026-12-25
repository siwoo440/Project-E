using System.Collections.Generic; // 교환 대상으로 고른 인덱스를 저장한다.
using UnityEngine; // 입력을 받아 손패를 조작한다.
public sealed partial class Arena // 교환과 배치 조작을 구분한다.
{
    readonly List<int> picks=new List<int>(); // 교환 전 선택 상태를 저장한다.
    void Exchange() // 일반전에서 최초 다섯 장을 한 번 교체할 수 있게 한다.
    {
        Fill(new Rect(0,0,1280,720),new Color(.025f,.06f,.18f,.68f)); // 전장을 어둡게 해 선택에 집중시킨다.
        Art("Control/Tab",new Rect(391,94,500,82));Label(new Rect(405,94,437,82),"첫 손패 교환",30); // 단계 이름을 표시한다.
        Label(new Rect(289,181,702,49),"다시 뽑을 카드를 고르세요",21); // 교환 방법을 알린다.
        for(int i=0;i<game.Hand.Held.Count;i++) // 교환 후보 다섯 장을 그린다.
        {
            var r=new Rect(253+i*158,266,141,202); // 고정된 순서로 정렬한다.
            Face(r,game.Hand.Held[i],picks.Contains(i)); // 선택한 카드에 강조를 추가한다.
            if(GUI.Button(r,"",GUIStyle.none) && !picks.Remove(i))picks.Add(i); // 클릭하면 선택 여부를 바꾼다.
        }
        if(Button(new Rect(350,514,260,78),"건너뛰기")){game.Hand.Start();picks.Clear();return;} // 원래 손패에 한 장을 뽑는다.
        GUI.enabled=picks.Count>0 && draft==null; // 선택한 카드가 있을 때만 교환한다.
        if(Button(new Rect(661,514,260,78),"선택 교환   "+picks.Count)){picks.Sort();game.Hand.Start(picks.ToArray());picks.Clear();Cue("02");} // 한 번 교환하고 기본 드로우를 한다.
        GUI.enabled=draft==null; // 일시정지 입력 제한을 복원한다.
    }
    void ConfirmTurn() // 모든 입력을 한 번만 확정한다.
    {
        drag=-1;game.Confirm();Cue(game.Fuse?"08":"03");if(game.Fuse)cutUntil=Time.time+2;due=Time.time+.5f; // 확정 후 첫 행동의 재생 시각을 정한다.
        journal.Open(game.Fight,Mathf.Max(Time.time,cutUntil)); // 합체 연출 후 배치 효과를 한 번 보여 준다.
    }
    bool Handle(EventType type,Vector2 point,int button,KeyCode key) // 기준 해상도 좌표와 키 입력을 처리한다.
    {
        if(draft!=null || game.Locked || !game.Hand.Ready)return false; // 정지 화면과 확정 상태를 보호한다.
        if(type==EventType.KeyDown && (key==KeyCode.Return || key==KeyCode.KeypadEnter)){ConfirmTurn();return true;} // 엔터로 배치를 마친다.
        int count=game.Hand.Held.Count; // 현재 카드 수에 맞춰 좌표를 검사한다.
        for(int i=0;i<count;i++) // 카드와 겹치는 마우스 입력만 처리한다.
        {
            if(!CardSlot(i,count).Contains(point))continue; // 해당 위치의 카드만 선택한다.
            if((type==EventType.MouseDown && button==1) || (type==EventType.KeyDown && key==KeyCode.Delete)){drag=-1;Cue(game.Hand.Discard(i)?"02":"04");return true;} // 마우스 또는 키로 버린다.
            if(type==EventType.MouseDown && button==0){drag=i;return true;} // 왼쪽 버튼을 누르면 끌기를 준비한다.
        }
        for(int i=0;i<Board.Count;i++) // 전장 칸을 검색한다.
        {
            if(!Tile(i).Contains(point))continue; // 칸 밖의 입력을 무시한다.
            if(type==EventType.MouseUp && drag>=0){bool placed=game.Place(drag,i);if(placed)page=0;Cue(placed?"02":"04");drag=-1;return true;} // 마우스를 놓은 칸에 배치한다.
            if(type==EventType.MouseDown && button==0 && drag<0 && game.UndoVisible(i))return true; // 아군을 다시 누르면 취소한다.
        }
        if(type==EventType.MouseUp)drag=-1;return false; // 바깥에 놓은 카드를 되돌린다.
    }
    void VerifyInput() // 검수 모드에서 실제 전투 입력 처리기를 실행한다.
    {
        var source=CardSlot(0,6).center;var cell=Tile(9).center; // 첫 손패와 파란 타일의 중심을 선택한다.
        Handle(EventType.MouseDown,source,0,KeyCode.None);Handle(EventType.MouseUp,cell,0,KeyCode.None); // 드래그하여 카드를 놓는다.
        if(game.Mp!=3 || game.Hand.Held.Count!=5)throw new System.Exception("배치 검사 실패"); // 소환 비용을 확인한다.
        Handle(EventType.MouseDown,cell,0,KeyCode.None);Handle(EventType.MouseDown,source,1,KeyCode.None); // 배치를 취소하고 한 장을 버린다.
        if(game.Mp!=5 || !game.Hand.Discarded)throw new System.Exception("취소 또는 버리기 실패"); // 환급과 버리기 제한을 확인한다.
        Handle(EventType.KeyDown,source,0,KeyCode.Return);if(!game.Locked)throw new System.Exception("턴 종료 실패"); // 엔터를 이용해 배치를 마친다.
        Debug.Log("Input OK "+Screen.width+"x"+Screen.height); // 조작 확인 결과를 해상도별로 남긴다.
    }
}
