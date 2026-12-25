using UnityEngine; // 상단 정보와 편성 카드 목록을 그린다.
using System.Linq; // 상대의 사용 마나를 합산한다.
public sealed partial class Arena // 게임 상태별로 안내를 전환한다.
{
    int page; // 네 칸 단위로 편성 목록을 이동한다.
    void Hud() // 경기 중 사용하는 상태 정보를 모아 그린다.
    {
        Art("HUD/Ally",new Rect(94,14,417,93));Art("HUD/Enemy",new Rect(767,14,417,93)); // 양쪽 소환사 패널을 놓는다.
        Art("Portrait/Lumi",new Rect(0,-15,160,161),ScaleMode.ScaleToFit);Art("Portrait/Student",new Rect(1115,-15,160,161),ScaleMode.ScaleToFit); // 선수 초상화를 양쪽에 배치한다.
        Ink(new Rect(139,13,94,43),"루미",23);Ink(new Rect(1010,15,133,41),Match.Names[game.Stage-1],15); // 이름과 경기 대상을 알린다.
        Mark(172,68,"HP",game.AllyHp+"/10",82);Mark(276,68,"MP",game.Mp+"/"+(game.MaxMp+game.ManaBonus),88);Mark(392,68,"Deck",game.Hand.DrawPile.Count.ToString()); // 현재 마나와 다음에 뽑을 수량을 확인한다.
        int cost=game.Plans.Where(u=>u.Enemy).Sum(u=>u.Card.Cost); // 상대가 사용한 소환 비용을 계산한다.
        Mark(808,68,"HP",game.EnemyHp.ToString());Mark(896,68,"MP",(game.MaxMp-cost)+"/"+game.MaxMp,87); // 적의 체력과 남은 마나를 표시한다.
        Ink(new Rect(995,60,110,40),game.Enraged?"각성  ATK +1":"STAGE "+game.Stage,15); // 전열 강화 상태를 표시한다.
        Art("HUD/Turn",new Rect(518,2,244,111));Label(new Rect(538,21,204,48),"TURN "+game.Turn,27); // 현재 턴을 중앙에 크게 표시한다.
        string phase=!game.Locked?"배치 단계":!game.Fight.Ended?"자동 전투":game.Finished?"경기 결과":"턴 결과"; // 종료 단계에서 전투 중 문구를 없앤다.
        Ink(new Rect(540,72,200,34),phase,18); // 전투 진행 단계를 표시한다.
        Fill(new Rect(0,504,1280,216),new Color(.03f,.075f,.2f,.27f)); // 손패 주변의 배경 명도를 조절한다.
        Art("HUD/Roster",new Rect(8,535,263,148)); // 편성 수량을 담는 패널을 배치한다.
        var cards=game.Slots(page);string tip="편성 슬롯    "+(page+1); // 올려 둔 카드가 없을 때의 제목을 정한다.
        for(int i=0;i<cards.Length;i++) // 한 번에 네 장까지 보여 준다.
        {
            var c=cards[i];var r=new Rect(23+i*58,563,55,55); // 동일한 크기로 아이콘을 정렬한다.
            Art("Tile/Ally",r);Art("Units/"+c.Art,r,ScaleMode.ScaleToFit); // 긴 이름 대신 원화를 배치한다.
            Ink(new Rect(r.x,615,r.width,27),game.OnBoard(c)+"/"+game.InDeck(c),15); // 살아 있는 수만 현재 수량에 반영한다.
            if(r.Contains(Event.current.mousePosition))tip=c.Name; // 마우스를 올리면 제목에 이름을 표시한다.
        }
        Art("Control/Tab",new Rect(25,514,225,44));Label(new Rect(28,514,211,44),tip,16); // 긴 이름이 끊어지지 않도록 가로 공간을 확보한다.
        if(Button(new Rect(30,644,48,30),"<",14) && page>0)page--; // 앞쪽 카드 네 장을 표시한다.
        if(Button(new Rect(197,644,48,30),">",14) && game.Slots(page+1).Length>0)page++; // 다음 편성 카드를 확인한다.
        Ink(new Rect(75,644,120,30),"편성 "+(page+1),14); // 페이지 번호를 표시한다.
        if(!game.Locked) // 배치할 수 있을 때만 조작법을 안내한다.
        {
            Art("Control/Tab",new Rect(386,470,507,40));Label(new Rect(394,470,469,40),game.Hand.Empty?"뽑을 카드가 없어요":"드래그 배치   ·   우클릭 버리기   ·   Enter 확정",14); // 키보드와 마우스 조작을 함께 설명한다.
        }
    }
}
