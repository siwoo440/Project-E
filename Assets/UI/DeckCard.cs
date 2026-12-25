using UnityEngine; // 덱 편성 화면의 세로형 카드와 선택 표시를 그린다.
public sealed partial class Arena // 전투 손패의 원화와 금테를 카드 목록에도 사용한다.
{
    const int gridColumns=4,gridCapacity=gridColumns*2; // 상세 패널 왼쪽에 두 줄을 배치한다.
    static Rect GridCardRect(int index)=>new Rect(458+index%gridColumns*123,127+index/gridColumns*155,106,146); // 그림과 클릭 판정에 같은 영역을 쓴다.
    static void CardIllustration(Card card,Rect area) // 카드 전용 원화가 없는 소환수도 속성에 맞는 배경을 사용한다.
    {
        if(ArtTexture("Cards/"+card.Art)!=null){Art("Cards/"+card.Art,area,ScaleMode.ScaleAndCrop);return;} // 카드 전용 원화의 비율을 유지하며 테두리 내부를 채운다.
        string scene=card.ElementKo=="불"?"Fire":card.ElementKo=="물"?"Water":card.ElementKo=="풀"?"Grove":"Light"; // 프로젝트의 기존 배경 네 가지를 속성으로 구분한다.
        Art("Cards/Backdrop"+scene,area,ScaleMode.ScaleAndCrop); // 원본의 비율을 유지하면서 사각형을 가득 채운다.
        Fill(area,new Color(.025f,.045f,.13f,.20f)); // 밝은 배경과 소환수의 윤곽을 분리한다.
        Art("Units/"+card.Art,new Rect(area.x+1,area.y+4,area.width-2,area.height-4),ScaleMode.ScaleToFit); // 그림을 확대하고 마나 표시와의 간격을 둔다.
    }
    static void GridCardName(Rect box,Card card) // 긴 한글과 영문 이름도 숫자 위에 한 줄로 맞춘다.
    {
        var name=new GUIContent(prefs.English?card.English:card.Name); // 선택된 언어에 맞는 이름을 사용한다.
        var style=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,fontSize=13,alignment=TextAnchor.MiddleCenter,wordWrap=false,padding=new RectOffset()}; // 카드 하단의 중앙에 정렬한다.
        while(style.fontSize>10 && style.CalcSize(name).x>box.width)style.fontSize--; // 긴 이름만 필요한 만큼 줄인다.
        style.normal.textColor=style.hover.textColor=navy;GUI.Label(box,name,style); // 마우스를 올려도 원래 색을 유지한다.
    }
    static void GridCard(Rect box,Card card,bool selected) // 공격력과 체력은 덱에 등록된 원래 수치를 쓴다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 클릭은 바깥의 실제 버튼에서 처리한다.
        var r=ButtonFace(box);bool hover=GUI.enabled && box.Contains(Event.current.mousePosition); // 눌림 피드백 중에도 판정 영역은 움직이지 않는다.
        GUI.DrawTexture(new Rect(r.x+1,r.y+3,r.width,r.height),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,1f,new Color(.24f,.13f,.04f,.19f),0,8); // 금테 아래에 얕은 그림자를 넣는다.
        if(selected || hover) // 상세 패널에서 보고 있는 카드와 마우스가 올라간 카드를 강조한다.
        {
            Color accent=selected?new Color(1f,.70f,.015f):new Color(.20f,.52f,1f,.68f); // 선택한 카드에만 황금빛 강조를 적용한다.
            GUI.DrawTexture(new Rect(r.x-3,r.y-3,r.width+6,r.height+6),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,1f,accent,0,10); // 인접 카드와 간격을 유지하며 테두리를 그린다.
        }
        CardIllustration(card,new Rect(r.x+4,r.y+5,r.width-8,94)); // 위쪽 약 3분의 2를 원화에 할당한다.
        Art("Frame/Hand",r); // 전투 손패와 같은 금색 프레임과 하단 명판을 사용한다.
        Art("Control/Tab",new Rect(r.x-2,r.y+5,27,23)); // 왼쪽 위에 남색 마나 배지를 올린다.
        Label(new Rect(r.x-1,r.y+4,22,24),card.Cost.ToString(),15); // 숫자 전용 글꼴로 마나 비용만 표시한다.
        CornerGrade(r,card.Rarity,23); // 카드 목록에서 우측 상단에 등급별 글자 이미지를 붙인다.
        GridCardName(new Rect(r.x+5,r.y+99,r.width-10,21),card); // 원화와 수치 사이의 명판을 사용한다.
        Mark(r.x+9,r.y+118,"Attack",card.Attack.ToString(),39); // 검 오른쪽에 기본 공격력을 표시한다.
        Mark(r.xMax-48,r.y+118,"Defense",card.Hp.ToString(),39); // 방패 오른쪽에 기본 체력을 표시한다.
    }
}
