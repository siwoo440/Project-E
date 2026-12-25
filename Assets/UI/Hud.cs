using UnityEngine; // 상단 정보와 편성 카드 목록을 그린다.
using System.Linq; // 상대의 사용 마나를 합산한다.
public sealed partial class Arena // 게임 상태별로 안내를 전환한다.
{
    const int nameSize=17; // 여섯 글자 경기명도 사선 테두리와 간격을 유지하도록 양쪽 글자 크기를 통일한다.
    static void Nameplate(Rect panel,bool right,string title) // 양쪽 패널의 같은 기준선에 이름을 맞춘다.
    {
        float center=right?panel.xMax-96:panel.xMin+96; // 초상과 사선 테두리 사이의 빈 면을 좌우 대칭으로 잡는다.
        var area=new Rect(center-62,panel.y+7,124,36); // 이름표 안쪽의 세로 중앙에 한 줄을 배치한다.
        Ink(area,title,nameSize); // 양쪽 이름에 같은 글꼴과 중앙 정렬을 적용한다.
    }
    static void KeyHint(float y,string key,string action,bool enabled) // 조작 그림과 기능 이름의 열을 고정한다.
    {
        var tint=GUI.color; // 앞서 설정한 화면색을 보존한다.
        if(!enabled)GUI.color=new Color(tint.r,tint.g,tint.b,tint.a*.46f); // 이번 턴에 쓸 수 없는 조작을 흐리게 표시한다.
        var area=new Rect(1155,y,42,28); // 기존 조작 안내의 크기와 위치를 유지한다.
        if(key=="Drag")Art("Control/KeyDrag",area,ScaleMode.ScaleToFit);else KeyPicture(area,key); // 드래그만 고정하고 다른 키는 설정에서 읽는다.
        Label(new Rect(1198,y-1,10,30),":",15); // 기호를 키와 설명 사이의 같은 위치에 놓는다.
        Label(new Rect(1209,y-1,60,30),action,15); // 설명은 오른쪽 버튼 너비 안에서 읽을 수 있도록 한다.
        GUI.color=tint; // 다음 행과 전투 버튼에는 원래 색상을 사용한다.
    }
    void BattleKeys() // 손패와 무덤 더미의 오른쪽 여백에 조작 안내를 배치한다.
    {
        bool en=prefs.English,held=!InFlight && game.Hand.Held.Count>0; // 언어와 손패에 따라 안내를 바꾼다.
        RoundBand(new Rect(1149,477,126,111),new Color(.79f,.63f,.33f,.92f),10); // 턴 종료 버튼과 어울리는 얇은 금빛 테두리를 만든다.
        RoundBand(new Rect(1150,478,124,109),new Color(.036f,.076f,.167f,.94f),9); // 배경 그림과 키 안내의 명암을 분리한다.
        KeyHint(484,"Drag",en?"Place":"배치",held); // 왼쪽 버튼으로 카드를 끌어 배치한다.
        KeyHint(518,prefs.Keys.Get(ControlAction.Discard),en?"Discard":"버리기",held && !game.Hand.Discarded); // 턴에 한 번만 버릴 수 있다.
        KeyHint(552,prefs.Keys.Get(ControlAction.Confirm),en?"Confirm":"턴 확정",true); // 손패가 없어도 현재 배치를 확정할 수 있다.
        if(game.Hand.Empty) // 뽑을 카드가 없을 때도 기존 알림을 유지한다.
        {
            RoundBand(new Rect(170,473,185,33),navy,7); // 뽑을 더미 위에만 안내한다.
            Label(new Rect(170,473,185,33),"뽑을 카드가 없어요",14); // 안내문이 카드나 조작 키를 가리지 않는다.
        }
    }
    void Hud() // 경기 중 사용하는 상태 정보를 모아 그린다.
    {
        var allyPanel=new Rect(94,14,417,93); // 아군의 이름표와 상태창 위치를 정한다.
        var enemyPanel=new Rect(1280-allyPanel.xMax,allyPanel.y,allyPanel.width,allyPanel.height); // 같은 여백으로 상대 패널을 배치한다.
        Art("HUD/Ally",allyPanel); // 아군 패널의 기준 위치를 이름표와 공유한다.
        Art("HUD/Enemy",enemyPanel); // 상대 패널도 같은 높이와 폭을 유지한다.
        var portrait=new Rect(-3,-15,160,161); // 이름표 바깥쪽에 아군 초상화를 배치한다.
        Art("Portrait/Lumi",portrait,ScaleMode.ScaleToFit); // 루미의 초상화 비율을 그대로 유지한다.
        portrait.x=1280-portrait.xMax; // 긴 경기명과 겹치지 않도록 반대편에도 같은 여백을 둔다.
        RivalFace(game.Stage,new Rect(portrait.x+3,0,122,122)); // 상대의 얼굴이 일시정지 버튼과 전장 첫 행을 가리지 않게 한다.
        Nameplate(allyPanel,false,"루미"); // 왼쪽 이름표 중앙에 주인공 이름을 표시한다.
        Nameplate(enemyPanel,true,Match.Names[game.Stage-1]); // 오른쪽 이름표 중앙에 선택한 경기명을 표시한다.
        Mark(172,68,"HP",game.AllyHp+"/10",82);Mark(276,68,"MP",game.Mp+"/"+(game.MaxMp+game.ManaBonus),88);Mark(392,68,"Deck",VisibleDrawCount.ToString()); // 현재 마나와 다음에 뽑을 수량을 확인한다.
        int cost=game.Plans.Where(u=>u.Enemy).Sum(u=>u.Card.Cost); // 상대가 사용한 소환 비용을 계산한다.
        Mark(808,68,"HP",game.EnemyHp.ToString());Mark(896,68,"MP",(game.MaxMp-cost)+"/"+game.MaxMp,87); // 적의 체력과 남은 마나를 표시한다.
        Ink(new Rect(995,60,110,40),game.Enraged?(prefs.English?"Awake  ATK +1":"각성 공격력 +1"):"STAGE "+game.Stage,15); // 전열 강화 상태를 표시한다.
        Art("HUD/Turn",new Rect(518,2,244,111)); // 가운데 턴 표시판을 배치한다.
        Label(new Rect(538,23,204,48),"TURN "+game.Turn,27); // 장식 아래의 어두운 면 중앙에 현재 턴을 맞춘다.
        string phase=!game.Locked?"배치 단계":!game.Fight.Ended || Returning?"자동 전투":game.Finished?"경기 결과":"턴 결과"; // 종료 단계에서 전투 중 문구를 없앤다.
        Ink(new Rect(540,74,200,34),phase,18); // 아래쪽 밝은 면 중앙에 전투 단계를 맞춘다.
        Fill(new Rect(0,504,1280,216),new Color(.03f,.075f,.2f,.27f)); // 손패 주변의 배경 명도를 조절한다.
        HandPiles(); // 왼쪽 뽑을 더미와 오른쪽 무덤의 실제 장수를 표시한다.
        BattleTraits(); // 이전 편성 목록 자리에 네 가지 특징의 효과를 표시한다.
        if(!game.Locked)BattleKeys(); // 배치 단계에서만 조작 안내를 표시한다.
    }
}
