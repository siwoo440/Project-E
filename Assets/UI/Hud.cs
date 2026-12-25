using UnityEngine; // 전투 상태 영역을 그린다.
public sealed partial class Arena // 전투 상단과 하단 정보를 모은다.
{
    int page; // 편성 목록의 쪽 번호를 저장한다.
    void Hud() // 양측 자원과 편성을 표시한다.
    {
        Label(new Rect(20,24,465,52),"루미   HP "+game.AllyHp+"   MP "+game.Mp+"/"+game.MaxMp+"   덱 "+game.Hand.DrawPile.Count); // 아군 정보를 그린다.
        Label(new Rect(490,16,300,82),"TURN "+game.Turn+(game.Locked?"\n자동 전투":"\n배치 단계"),24); // 턴과 단계를 안내한다.
        Label(new Rect(800,24,456,52),Match.Names[game.Stage-1]+"   HP "+game.EnemyHp); // 상대 정보를 그린다.
        if(game.Enraged)Label(new Rect(813,66,450,48),game.Transition==game.Turn?"카이 각성  ·  전열 공격 +1":"전열 강화 중",16); // 최초 전환과 유지 상태를 구분한다.
        var cards=game.Slots(page); // 현재 페이지의 카드를 찾는다.
        for(int i=0;i<cards.Length;i++) // 네 칸을 가로로 나열한다.
        {
            var c=cards[i]; var r=new Rect(12+i*65,550,61,80); // 카드별 표시 위치를 정한다.
            Fill(r,new Color(.22f,.32f,.51f)); Label(r,c.Name+"\n"+game.OnBoard(c)+"/"+game.InDeck(c),13); // 배치 수와 편성 수를 나란히 보여 준다.
        }
        if(GUI.Button(new Rect(12,640,60,40),"<") && page>0) page--; // 이전 쪽을 연다.
        if(GUI.Button(new Rect(206,640,60,40),">") && game.Slots(page+1).Length>0) page++; // 마지막 쪽을 넘지 않게 한다.
        Label(new Rect(73,640,133,40),"편성 "+(page+1),16); // 현재 편성 페이지를 표시한다.
        Label(new Rect(12,498,255,46),game.Hand.Empty?"뽑을 카드가 없어요":"드래그로 배치 · 우클릭으로 버리기",14); // 손패 조작을 안내한다.
    }
}
