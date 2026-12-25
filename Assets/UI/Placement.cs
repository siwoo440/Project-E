using UnityEngine; // 마우스 입력과 사각형을 사용한다.
using System.Linq; // 편성 결과를 목록으로 변환한다.
public sealed partial class Arena // 카드를 선택하고 전장으로 이동한다.
{
    Match game; int drag=-1; // 현재 경기와 끌고 있는 카드를 기억한다.
    static Rect CardSlot(int index,int count) => new Rect(664-count*65+index*130,518,124,182); // 손패가 중앙에 놓이도록 계산한다.
    void Begin() // 첫 전투의 손패를 연다.
    {
        drag=-1;cutUntil=0;due=0;picks.Clear();game=capturing?Match.Create(profile,selectedStage):Match.NewGame(profile,selectedStage); // 선택한 챕터로 진입한다.
    }
    void DrawDisplacement(Unit unit) // 실제 취소 대상과 이동 전 위치를 연결한다.
    {
        var origin=game.SourceOf(unit);if(origin==null || origin.Cell==unit.Cell)return; // 이동한 아군만 표시한다.
        var a=Tile(origin.Cell);var b=Tile(unit.Cell); // 두 칸의 중심을 구한다.
        var v=b.center-a.center;var matrix=GUI.matrix; // 화살표를 돌리기 전 좌표를 보존한다.
        GUI.matrix=matrix*Matrix4x4.TRS(a.center,Quaternion.Euler(0,0,Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg),Vector3.one); // 이동 방향대로 화살표를 돌린다.
        var rect=new Rect(-35,-35,70,70);PushArrow(rect,navy,10);PushArrow(rect,gold,5); // 표시된 유닛을 가리지 않게 출발 칸에 표시한다.
        GUI.matrix=matrix; // 전장 좌표를 복구한다.
    }
    Vector2 BattlePointer=>capturing && routeTest>=0?Tile(routeTest).center:Event.current.mousePosition; // 실제 입력을 변경하지 않고 검수 시에만 가상 위치를 전달한다.
    partial void Overlay() // 배치 상태를 갱신하고 그린다.
    {
        if(Menu()) return; // 선택 화면에서는 배치를 막는다.
        if(game==null) Begin(); // 첫 전투를 준비한다.
        if(!game.Hand.Ready){Exchange();return;} // 교환 전 배치와 턴 종료를 막는다.
        var pointer=BattlePointer; // 모든 전장 처리가 같은 논리 좌표를 읽는다.
        var input=Event.current; // 화면 좌표를 게임의 기준 좌표로 받는다.
        if(Handle(input.type,input.mousePosition,input.button,input.keyCode))input.Use(); // 실제 입력과 검수에 동일한 처리를 사용한다.
        Hud(); // 카드를 그리기 전에 아래쪽 배경을 처리한다.
        var evt=Event.current; var held=game.Hand.Held; // 입력과 현재 손패를 읽는다.
        for(int i=0;i<held.Count;i++) // 손에 든 카드별로 입력을 검사한다.
        {
            Rect r=CardSlot(i,held.Count); var card=held[i]; // 카드의 위치와 정의를 찾는다.
            Face(r,card,!game.Locked && (drag==i || r.Contains(evt.mousePosition)),!game.Locked && game.Mp<card.Cost); // 손패의 글자와 원화를 같은 영역에 그린다.
        }
        for(int i=0;i<Board.Count;i++) // 각 칸에서 놓기와 취소를 판정한다.
        {
            if(draft!=null || !Tile(i).Contains(pointer)) continue; // 커서 아래의 칸만 검사한다.
            if(game.CanPlace(drag,i)) Art("Tile/AllyActive",Tile(i)); // 가능한 배치만 강조한다.
        }
        Unit ghost=null; // 놓을 칸의 유닛을 임시 생성한다.
        for(int i=0;i<Board.Count;i++) if(Tile(i).Contains(pointer) && game.CanPlace(drag,i)) ghost=new Unit(held[drag],i){PlanId=-1}; // 배치 가능한 칸에서만 예측한다.
        var view=game.Locked?game.Fight.Units:game.Preview(ghost); // 이번 프레임의 예상 위치를 한 번 계산한다.
        if(!game.Locked && drag<0)foreach(var unit in view)DrawDisplacement(unit); // 교란으로 이동한 아군의 출발지를 표시한다.
        statusHint=null; // 이번 프레임에 가리킨 표식만 다시 찾는다.
        foreach(var u in view) Piece(u); // 실제 또는 가상 배치의 유닛과 수치를 표시한다.
        PathHint(view,ghost); // 다른 유닛의 선행 행동을 반영한 첫 이동과 공격을 표시한다.
        if(drag>=0 && drag<held.Count && ghost==null)Creature(held[drag],false,new Rect(evt.mousePosition.x-38,evt.mousePosition.y-36,76,72)); // 배치 범위 밖에서도 선택한 대상을 따라 그린다.
        DrawSkills(); // 타격과 회복을 먼저 그리고 그 위에 실제 숫자를 놓는다.
        HealthNumbers(); // 정산과 합체 안내가 나오기 전에 소환수의 체력 변화를 표시한다.
        TurnAction(); // 편성 상태와 진행 버튼을 표시한다.
        InspectBattle(view); // 손패와 전장 상세를 우선 표시한다.
        InspectTrait(); // 특징에 마우스를 올렸을 때 해당 효과를 설명한다.
    }
}
