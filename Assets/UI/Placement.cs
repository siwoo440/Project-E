using UnityEngine; // 마우스 입력과 사각형을 사용한다.
using System.Linq; // 편성 결과를 목록으로 변환한다.
public sealed partial class Arena // 카드를 선택하고 전장으로 이동한다.
{
    Match game; int drag=-1; // 현재 경기와 끌고 있는 카드를 기억한다.
    static Rect CardSlot(int index,int count) => new Rect(676-count*65+index*130,518,124,182); // 손패가 중앙에 놓이도록 계산한다.
    void Begin() // 첫 전투의 손패를 연다.
    {
        drag=-1;cutUntil=0;due=0;game=Match.Create(profile,selectedStage); // 선택한 챕터로 진입한다.
    }
    partial void Overlay() // 배치 상태를 갱신하고 그린다.
    {
        if(Menu()) return; // 선택 화면에서는 배치를 막는다.
        if(game==null) Begin(); // 첫 전투를 준비한다.
        Hud(); // 카드를 그리기 전에 아래쪽 배경을 처리한다.
        var evt=Event.current; var held=game.Hand.Held; // 입력과 현재 손패를 읽는다.
        for(int i=0;i<held.Count;i++) // 손에 든 카드별로 입력을 검사한다.
        {
            Rect r=CardSlot(i,held.Count); var card=held[i]; // 카드의 위치와 정의를 찾는다.
            Face(r,card,!game.Locked && (drag==i || r.Contains(evt.mousePosition))); // 손패의 글자와 원화를 같은 영역에 그린다.
            if(draft==null && !game.Locked && evt.type==EventType.MouseDown && r.Contains(evt.mousePosition)){if(evt.button==1) Cue(game.Hand.Discard(i)?"02":"04"); else drag=i;evt.Use();} // 우클릭은 버리고 좌클릭은 집는다.
        }
        for(int i=0;i<Board.Count;i++) // 각 칸에서 놓기와 취소를 판정한다.
        {
            if(draft!=null || !Tile(i).Contains(evt.mousePosition)) continue; // 커서 아래의 칸만 검사한다.
            if(game.CanPlace(drag,i)) Art("Tile/AllyActive",Tile(i)); // 가능한 배치만 강조한다.
            if(evt.type==EventType.MouseUp && drag>=0) Cue(game.Place(drag,i)?"02":"04"); // 놓는 순간에만 배치한다.
            if(evt.type==EventType.MouseDown && drag<0 && game.Undo(i)) evt.Use(); // 배치한 아군을 클릭하면 취소한다.
        }
        if(evt.type==EventType.MouseUp) drag=-1; // 영역 밖에 놓아도 끌기를 해제한다.
        Unit ghost=null; // 놓을 칸의 유닛을 임시 생성한다.
        for(int i=0;i<Board.Count;i++) if(Tile(i).Contains(evt.mousePosition) && game.CanPlace(drag,i)) ghost=new Unit(held[drag],i); // 배치 가능한 칸에서만 예측한다.
        foreach(var u in game.Locked?game.Fight.Units:game.Preview(ghost)) Piece(u); // 실제 또는 가상 배치의 유닛과 수치를 표시한다.
        if(drag>=0 && drag<held.Count && ghost==null)Art("Units/"+held[drag].Art,new Rect(evt.mousePosition.x-38,evt.mousePosition.y-36,76,72),ScaleMode.ScaleToFit); // 배치 범위 밖에서도 선택한 대상을 따라 그린다.
        TurnAction(); // 편성 상태와 진행 버튼을 표시한다.
    }
}
