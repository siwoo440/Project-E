using UnityEngine; // 마우스 입력과 사각형을 사용한다.
using System.Linq; // 편성 결과를 목록으로 변환한다.
public sealed partial class Arena // 카드를 선택하고 전장으로 이동한다.
{
    Match game; int drag=-1; // 현재 경기와 끌고 있는 카드를 기억한다.
    static Rect CardSlot(int index,int count) => new Rect(676-count*65+index*130,509,124,178); // 손패가 중앙에 놓이도록 계산한다.
    void Begin() // 첫 전투의 손패를 연다.
    {
        game=new Match(new Hand(System.Array.ConvertAll(profile.Deck,Card.Get).ToList(),42)); game.Training=true; game.Hand.Start(); game.Enemies(); // 현재 덱으로 생성한다.
    }
    partial void Overlay() // 배치 상태를 갱신하고 그린다.
    {
        if(Menu()) return; // 선택 화면에서는 배치를 막는다.
        if(game==null) Begin(); // 첫 전투를 준비한다.
        var evt=Event.current; var held=game.Hand.Held; // 입력과 현재 손패를 읽는다.
        for(int i=0;i<held.Count;i++) // 손에 든 카드별로 입력을 검사한다.
        {
            Rect r=CardSlot(i,held.Count); var card=held[i]; // 카드의 위치와 정의를 찾는다.
            Fill(r,i==drag?new Color(.75f,.46f,.06f):new Color(.13f,.23f,.45f)); // 선택된 카드를 구분한다.
            Label(r,card.Name+"\nMP "+card.Cost+"\n"+card.Attack+" / "+card.Hp,17); // 이름과 비용을 표시한다.
            if(!game.Locked && evt.type==EventType.MouseDown && r.Contains(evt.mousePosition)){if(evt.button==1) game.Hand.Discard(i); else drag=i;evt.Use();} // 우클릭은 버리고 좌클릭은 집는다.
        }
        for(int i=0;i<Board.Count;i++) // 각 칸에서 놓기와 취소를 판정한다.
        {
            if(!Tile(i).Contains(evt.mousePosition)) continue; // 커서 아래의 칸만 검사한다.
            if(game.CanPlace(drag,i)) Fill(Tile(i),new Color(1,.83f,.25f,.65f)); // 가능한 배치만 강조한다.
            if(evt.type==EventType.MouseUp && drag>=0) game.Place(drag,i); // 놓는 순간에만 배치한다.
            if(evt.type==EventType.MouseDown && drag<0 && game.Undo(i)) evt.Use(); // 배치한 아군을 클릭하면 취소한다.
        }
        if(evt.type==EventType.MouseUp) drag=-1; // 영역 밖에 놓아도 끌기를 해제한다.
        Unit ghost=null; // 놓을 칸의 유닛을 임시 생성한다.
        for(int i=0;i<Board.Count;i++) if(Tile(i).Contains(evt.mousePosition) && game.CanPlace(drag,i)) ghost=new Unit(held[drag],i); // 배치 가능한 칸에서만 예측한다.
        foreach(var u in game.Locked?game.Fight.Units:game.Preview(ghost)) Label(Tile(u.Cell),u.Card.Name+"\n"+u.Attack+" / "+u.Hp,16); // 확정 전에는 예측 위치를 보여 준다.
        Hud(); TurnAction(); // 편성 상태와 진행 버튼을 표시한다.
    }
}
