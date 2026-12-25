using UnityEngine; // 현재 손패와 전장에 같은 상세 정보를 표시한다.
public sealed partial class Arena // 카드를 고르기 전에 능력과 배치 조건을 설명한다.
{
    string inspectKey="";float inspectAt;int inspectTest; // 포인터가 같은 대상에 머무른 시간을 확인한다.
    void InspectBattle(System.Collections.Generic.List<Unit> view) // 패널이 카드를 가리지 않도록 포인터 반대편에 배치한다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 레이아웃 갱신 때 포인터 대기 시간이 초기화되지 않게 한다.
        if(InFlight || draft!=null || drag>=0 || game.Locked){inspectKey="";return;} // 조작과 전투 재생 중에는 안내창을 닫는다.
        Vector2 mouse=BattlePointer;Card c=null;Unit unit=null;string id=""; // 현재 가리키는 카드를 찾는다.
        for(int i=0;i<game.Hand.Held.Count;i++) // 손패 수에 맞춘 실제 좌표를 사용한다.
        {
            if(CardSlot(i,game.Hand.Held.Count).Contains(mouse) || inspectTest==i+1){c=game.Hand.Held[i];id="hand"+i+c.Art;break;} // 왼쪽부터 차례로 찾는다.
        }
        foreach(var u in view)if(Tile(u.Cell).Contains(mouse) || inspectTest<0 && !u.Enemy){unit=u;c=u.Card;id="unit"+u.Cell+c.Art;break;} // 미리보기에서 이동한 위치를 사용한다.
        if(inspectKey!=id){inspectKey=id;inspectAt=Time.unscaledTime;} // 다른 대상에 들어가면 대기 시간을 갱신한다.
        if(c==null || inspectTest==0 && Time.unscaledTime-inspectAt<.23f)return; // 빠르게 지나가는 카드에는 표시하지 않는다.
        if(unit!=null) // 전장에 있는 소환수는 상대의 체력과 경로를 가리지 않도록 손패 위에 설명한다.
        {
            bool english=prefs.English; // 배치 안내에 현재 언어를 적용한다.
            Art("Frame/Panel",new Rect(278,510,767,200)); // 마우스가 손패로 이동하는 즉시 닫히는 상세판이다.
            Art("Units/"+c.Art,new Rect(315,534,127,128),ScaleMode.ScaleToFit); // 대상의 원화를 확인한다.
            Ink(new Rect(316,654,141,33),c.Name,15); // 소환수 이름과 그림을 묶는다.
            Ink(new Rect(478,526,151,34),TraitName(c.Trait),17); // 소환수의 특징 이름을 표시한다.
            ElementIcon(new Rect(653,526,34,34),c.ElementEn); // 전장 위의 아군과 적에 같은 속성 아이콘을 쓴다.
            Ink(new Rect(733,526,98,34),(english?"Cost ":"코스트 ")+c.Cost,17); // 소환 비용을 별도 열에 놓는다.
            Grade(new Rect(882,529,64,29),c.Rarity); // 전장의 소환수에도 공통 등급을 쓴다.
            Ink(new Rect(452,562,578,30),(english?"Attack ":"공격력 ")+c.Attack+" → "+unit.Attack+(english?"     Health ":"     체력 ")+unit.Hp+"/"+unit.MaxHp+(english?"     Range 1    Move 1":"     사거리 1칸    이동 1칸"),17); // 현재 값과 기본 공격력을 비교한다.
            InfoText(new Rect(450,598,581,57),c,16); // 고유 효과를 표시한다.
            Ink(new Rect(452,655,583,31),unit.Enemy?(english?"Enemy plan":"상대의 예정 배치"):(english?"Click to cancel":"소환수를 클릭하면 배치 취소"),15);return; // 다른 전장 유닛을 가리지 않고 취소 동작을 알려 준다.
        }
        bool right=inspectTest!=0 || mouse.x<640; // 확인하려는 대상이 패널에 가리지 않도록 한다.
        float x=right?811:21;bool en=prefs.English; // 한글과 영어로 동일한 구도를 사용한다.
        Art("Frame/Lesson",new Rect(x,104,448,392)); // 밝은 바탕 위에 카드 상세를 그린다.
        Label(new Rect(x+62,119,324,50),c.Name,22); // 상단에 긴 이름이 들어갈 여백을 둔다.
        Art("Units/"+c.Art,new Rect(x+29,181,136,103),ScaleMode.ScaleToFit); // 원화의 비율을 보존한다.
        Ink(new Rect(x+158,175,123,44),TraitName(c.Trait),17); // 특징명은 읽을 수 있는 폭을 확보한다.
        ElementIcon(new Rect(x+286,179,36,36),c.ElementEn); // 손패 상세에서 속성을 등급과 구분한다.
        Grade(new Rect(x+342,182,65,31),c.Rarity); // 손패 상세에도 등급을 나란히 표시한다.
        Mark(x+176,222,"MP",c.Cost.ToString(),64); // 손패의 소환 코스트를 표시한다.
        Mark(x+260,222,"Attack",c.Attack.ToString(),64); // 손패의 공격력은 인쇄된 값이다.
        Mark(x+343,222,"HP",c.Hp.ToString(),64); // 방어력과 구별되도록 빨간 하트를 쓴다.
        Ink(new Rect(x+151,251,268,31),en?"Cost       Attack       Health":"코스트        공격력        체력",15); // 중복 수치 대신 아이콘의 이름을 알려 준다.
        Fill(new Rect(x+39,292,370,2),new Color(.74f,.55f,.27f,.62f)); // 효과와 능력치를 구분한다.
        Ink(new Rect(x+27,300,394,74),CardInfo.Skill(c,en),16); // 이 카드의 실제 스킬을 표시한다.
        Ink(new Rect(x+30,372,388,37),en?"Range 1    ·    Move 1":"사거리 1칸     ·     이동 거리 1칸",16); // 기본 공격 사거리와 이동 거리를 알린다.
        string tip=unit==null?(game.Mp<c.Cost?(en?"Not enough MP":"마나 부족"):(en?"Drag to an empty blue tile":"파란 빈칸에 드래그")):unit.Enemy?(en?"Enemy plan":"상대의 예정 배치"):(en?"Click to cancel":"클릭하면 배치 취소"); // 지금 할 수 있는 조작을 구분한다.
        Art("Control/ListRow",new Rect(x+49,412,350,43));Ink(new Rect(x+50,412,348,43),tip,16); // 하단에 조작 안내를 붙인다.
    }
}
