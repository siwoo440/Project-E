using UnityEngine; // 전장과 카드 원화를 표시한다.
public sealed partial class Arena // 같은 수치와 아이콘을 여러 화면에서 공유한다.
{
    static readonly Color navy=new Color(.04f,.095f,.24f),gold=new Color(1f,.79f,.31f); // 학원 문장의 기본 색을 정한다.
    static void Ink(Rect box,string text,int size) // 밝은 배경에는 짙은 색으로 인쇄한다.
    {
        var old=GUI.contentColor;GUI.contentColor=navy;Label(box,text,size);GUI.contentColor=old; // 다른 자리의 글자색은 유지한다.
    }
    static void Mark(float x,float y,string icon,string text,float width=56) // 능력치 종류별 아이콘과 수치를 나란히 표시한다.
    {
        Art("Icon/"+icon,new Rect(x,y+2,20,20),ScaleMode.ScaleToFit); // 종류를 직관적으로 구별한다.
        Ink(new Rect(x+17,y,width-17,24),text,16); // 수치 기준선을 맞춘다.
    }
    static bool EndTurn(Rect box) // 단축키와 동일한 턴 확정을 실행한다.
    {
        Art("Control/EndTurn",box);Label(new Rect(box.x,box.y+4,box.width,box.height),"턴 종료",23); // 금테 버튼을 표시한다.
        return GUI.Button(box,"",GUIStyle.none); // 배치 중에만 클릭을 전달한다.
    }
    static void Face(Rect r,Card c,bool active) // 원화와 비용 및 기본 능력치를 표시한다.
    {
        if(active){r.y-=8;Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),gold);} // 선택한 카드를 들어 올린다.
        var art=new Rect(r.x+4,r.y+5,r.width-8,r.height*.66f); // 카드 상단은 원화 영역으로 쓴다.
        if(c.Art=="N-01" || c.Art=="N-05" || c.Art=="N-09" || c.Art=="R-08" || c.Art=="EX-01" || c.Art=="EX-02" || c.Art=="EX-03")Art("Cards/"+c.Art,art); // 전용 삽화를 우선 사용한다.
        else{Art("Tile/Ally",art);Art("Units/"+c.Art,art,ScaleMode.ScaleToFit);} // 다른 소환수는 유닛 일러스트를 배치한다.
        Art("Frame/Hand",r); // 금테와 하단 능력치 판을 덮는다.
        Art("Control/Tab",new Rect(r.x-2,r.y+5,32,29));Label(new Rect(r.x,r.y+3,25,31),c.Cost.ToString(),17); // 비용을 원화 왼쪽 위에 놓는다.
        Ink(new Rect(r.x+3,r.yMax-61,r.width-6,31),c.Name,c.Name.Length>7?12:14); // 이름을 공격력 위에 표시한다.
        Mark(r.x+14,r.yMax-32,"Attack",c.Attack.ToString(),43);Mark(r.xMax-55,r.yMax-32,"Defense",c.Hp.ToString(),43); // 기본 공격력과 체력을 그린다.
    }
    static void Creature(Card card,bool enemy,Rect rect) // 숫자나 손패를 바꾸지 않고 전장 유닛만 반전한다.
    {
        var matrix=GUI.matrix; // 해상도에 맞춘 기존 좌표계를 보존한다.
        if(Unit.Mirror(card.Art,enemy))GUIUtility.ScaleAroundPivot(new Vector2(-1,1),rect.center); // 유닛 중심에서 가로축만 반전한다.
        Art("Units/"+card.Art,rect,ScaleMode.ScaleToFit); // 원래 비율과 위치를 유지한다.
        GUI.matrix=matrix; // 이후 공격력과 체력은 원래 방향으로 그린다.
    }
    void Piece(Unit u) // 전장에서 유닛의 실제 이동과 타격을 재생한다.
    {
        var fight=game.Fight;var at=Tile(u.Cell); // 유닛의 현재 칸을 읽는다.
        float phase=game.Locked?Mathf.Clamp01(1-(due-Time.time)/.42f):1; // 한 행동을 한 번만 보간한다.
        if(fight!=null && u==fight.Acting) // 이번 행동의 당사자에게만 이동이나 돌진을 적용한다.
        {
            at.position=Vector2.Lerp(Tile(fight.From).position,at.position,Mathf.SmoothStep(0,1,phase)); // 한 칸 이동에 감속을 적용한다.
            if(fight.Victim!=null)at.position+=(Tile(fight.Victim.Cell).position-at.position)*(.16f*Mathf.Sin(phase*Mathf.PI)); // 공격 방향으로 짧게 전진한다.
        }
        var c=GUI.color;if(fight!=null && fight.Victim==u && phase<.45f)GUI.color=new Color(1,.57f,.44f); // 피해 대상을 짧게 강조한다.
        Creature(u.Card,u.Enemy,new Rect(at.x+21,at.y-8,103,72));GUI.color=c; // 원화 비율을 유지해 칸 중앙에 그린다.
        Fill(new Rect(at.x+37,at.y+61,71,21),u.Enemy?new Color(.5f,.04f,.07f):navy); // 아군과 적을 표식 색으로 구별한다.
        Art("Icon/Attack",new Rect(at.x+41,at.y+63,16,17));Art("Icon/HP",new Rect(at.x+73,at.y+63,16,17)); // 현재 공격력과 체력을 구별한다.
        Label(new Rect(at.x+55,at.y+60,20,22),u.Attack.ToString(),14);Label(new Rect(at.x+87,at.y+60,20,22),u.Hp.ToString(),14); // 전투 중 변하는 수치를 사용한다.
    }
}
