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
        if(Button(new Rect(350,514,260,78),"건너뛰기")){FinishExchange(false);return;} // 유지한 다섯 장과 새 카드 한 장을 함께 나눠 준다.
        GUI.enabled=picks.Count>0 && draft==null; // 선택한 카드가 있을 때만 교환한다.
        if(Button(new Rect(661,514,260,78),"선택 교환   "+picks.Count))FinishExchange(true); // 교환이 완료된 패만 공개한다.
        GUI.enabled=draft==null; // 일시정지 입력 제한을 복원한다.
    }
    void FinishExchange(bool change) // 카드 교환과 유지 모두 같은 경로로 배치 단계에 진입한다.
    {
        picks.Sort(); // 교환 순서를 손패 위치에 맞춘다.
        if(!(change?game.Hand.Start(picks.ToArray()):game.Hand.Start()))return; // 실패한 교환은 연출하지 않는다.
        picks.Clear();StartFlight(0); // 교환이 끝난 뒤 여섯 장을 나눠 준다.
        if(change)Cue("02"); // 선택 교환의 기존 효과음을 유지한다.
    }
    void ConfirmTurn() // 모든 입력을 한 번만 확정한다.
    {
        if(InFlight){endAfterFlight=true;return;} // 착지 중 누른 버튼과 엔터를 한 번의 예약으로 처리한다.
        drag=-1;game.Confirm();Cue("03");due=Time.time+.5f; // 합체 여부와 관계없이 일반 턴 확정과 같은 시점에 행동한다.
        OpenSouls(); // 확정 전에는 충돌로 쓰러진 소환수를 무덤에 보내지 않는다.
        journal.Open(game.Fight,Time.time); // 전장에서 배치 효과를 한 번만 재생한다.
    }
    bool Handle(EventType type,Vector2 point,int button,KeyCode key) // 기준 해상도 좌표와 키 입력을 처리한다.
    {
        if(draft!=null || game.Locked || !game.Hand.Ready)return false; // 정지 화면과 확정 상태를 보호한다.
        string binding=InputKey(type,button,key); // 마우스 오른쪽 버튼과 키보드 입력을 같은 방식으로 판단한다.
        if(prefs.Keys.Matches(ControlAction.Confirm,binding)){ConfirmTurn();return true;} // 사용자가 지정한 키로 턴을 확정한다.
        if(InFlight)return false; // 이동 중에는 이전 슬롯을 클릭해 다른 카드를 버리거나 배치하지 않는다.
        int count=game.Hand.Held.Count; // 현재 카드 수에 맞춰 좌표를 검사한다.
        for(int i=0;i<count;i++) // 카드와 겹치는 마우스 입력만 처리한다.
        {
            if(!CardSlot(i,count).Contains(point))continue; // 해당 위치의 카드만 선택한다.
            if(prefs.Keys.Matches(ControlAction.Discard,binding)) // 지정한 키가 손패 위에서 눌렸을 때만 버린다.
            {
                drag=-1;var card=game.Hand.Held[i]; // 손에서 사라질 카드와 원래 칸을 기억한다.
                bool discarded=game.Discard(i); // 버리기 횟수와 취소할 배치 순서를 확인한다.
                if(discarded)StartFlight(i,card); // 성공했을 때만 무덤 위까지 뒤집어 보낸다.
                Cue(discarded?"02":"04");return true; // 기존 성공음과 불가 안내음을 구분한다.
            }
            if(type==EventType.MouseDown && button==0){drag=i;return true;} // 왼쪽 버튼을 누르면 끌기를 준비한다.
        }
        for(int i=0;i<Board.Count;i++) // 전장 칸을 검색한다.
        {
            if(!Tile(i).Contains(point))continue; // 칸 밖의 입력을 무시한다.
            if(type==EventType.MouseUp && drag>=0){bool placed=game.Place(drag,i);Cue(placed?"02":"04");drag=-1;return true;} // 마우스를 놓은 칸에 배치한다.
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
