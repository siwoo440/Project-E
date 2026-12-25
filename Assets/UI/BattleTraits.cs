using UnityEngine; // 전투 중에 두 더미와 특징별 활성 단계를 표시한다.
public sealed partial class Arena // 배치 카드나 생존 수가 바뀌어도 입장한 덱을 기준으로 한다.
{
    int traitProbe=-1; // 촬영할 때만 지정된 특징 설명을 펼친다.
    static Rect TraitBand(int i)=>new Rect(7,532+i*45,157,41); // 왼쪽에 네 특징을 세로로 쌓는다.
    static Rect PileRect(bool grave)=>new Rect(grave?1063:181,542,78,108); // 여섯 장을 펼친 손패의 양옆에 카드 뒷면을 둔다.
    static void RoundBand(Rect box,Color color,float radius=5) // 글자보다 살짝 넓은 반투명 바탕을 그린다.
    {
        GUI.DrawTexture(box,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,1f,color,0,radius); // 같은 모서리 곡률로 배경을 맞춘다.
    }
    static void DrawCardBack(Rect box) // 정지한 더미와 이동 중인 카드가 같은 뒷면을 사용한다.
    {
        var back=ArtTexture("Cards/Back"); // 기존 카드 뒷면 텍스처를 공유한다.
        if(back!=null)GUI.DrawTextureWithTexCoords(box,back,new Rect(.178f,.078f,.651f,.863f),true); // 원본의 투명 여백을 제외한다.
    }
    static void Pile(bool grave,int count) // 덱과 무덤 모두 현재 수량에 따라 두께와 숫자를 구분한다.
    {
        var r=PileRect(grave);var tint=GUI.color; // 더미의 기준 좌표와 원래 색상을 보관한다.
        int layers=Mathf.Min(4,grave?count:Mathf.CeilToInt(count/4f)); // 무덤은 두 번째 카드부터 한 장씩 쌓이는 모습을 보여 준다.
        RoundBand(new Rect(r.x-2,r.y+4,r.width+4,r.height+7),new Color(.03f,.05f,.14f,.46f),8); // 카드가 놓인 위치를 비어 있을 때도 구별한다.
        for(int i=Mathf.Max(0,layers-1);i>=0;i--) // 가장 아래쪽부터 같은 뒷면을 겹쳐 그린다.
        {
            GUI.color=count==0?new Color(.67f,.7f,.81f,.38f):i==0?Color.white:new Color(.72f,.76f,.91f); // 비어 있는 더미의 뒷면은 흐리게 남긴다.
            DrawCardBack(new Rect(r.x,r.y+i*3,r.width,r.height)); // 위에 놓이는 카드의 마지막 위치를 이동 경로와 맞춘다.
        }
        GUI.color=tint; // 다음 텍스트와 프레임에는 원래 색상을 사용한다.
        string caption=grave?(prefs.English?"Grave":"무덤 더미"):(prefs.English?"Draw":"뽑을 더미"); // 놓인 위치와 이름으로 더미를 식별한다.
        var tag=new Rect(r.x-8,665,r.width+16,33);RoundBand(tag,new Color(.025f,.06f,.16f,.9f),6); // 하단에 더미 이름을 둔다.
        Label(tag,caption,15); // 카드를 가리지 않는 이름표를 표시한다.
        Rect badge=new Rect(r.center.x-21,r.y-15,42,31);RoundBand(badge,gold,10); // 카드 위쪽의 장수 테두리를 그린다.
        RoundBand(new Rect(badge.x+2,badge.y+2,38,27),navy,8);Label(badge,count.ToString(),19); // 빈 더미에도 0을 표시해 카드 유무를 명확히 알린다.
    }
    void HandPiles() // 실제 손패 모델의 두 목록을 직접 읽는다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 프레임을 그릴 때만 텍스처를 가져온다.
        Pile(false,VisibleDrawCount);Pile(true,VisibleGraveCount); // 출발과 착지에 맞춰 카드 두께와 숫자를 같이 바꾼다.
    }
    bool PointingAtTrait(int i)=>!InFlight && draft==null && drag<0 && !game.Finished && (traitProbe==i || !capturing && TraitBand(i).Contains(Event.current.mousePosition)); // 카드 드래그와 설정에서는 설명을 가린다.
    static void TraitRequirement(Rect box,int index,int tier,bool compact) // 전투 목록과 상세 설명에서 같은 발동 기준을 배경 없이 그린다.
    {
        var previous=GUI.contentColor; // 다른 설명 글자에 강조색이 남지 않도록 원래 색을 보관한다.
        bool active=tier>index; // 실습의 시너지 비활성 규칙까지 반영한 실제 단계와 비교한다.
        if(compact)GUI.contentColor=active?gold:new Color(.71f,.76f,.85f); // 어두운 목록에서 충족한 기준은 금색, 미달은 옅은 회색으로 구분한다.
        else GUI.contentColor=active?new Color(.03f,.32f,.64f):new Color(.35f,.38f,.45f); // 밝은 상세창에서는 파란색과 진한 회색을 사용한다.
        string suffix=prefs.English?(compact?"+":" cards"):"장"; // 영문 목록에서는 좁은 폭 안에 최소 장수를 표시한다.
        Label(box,(index==0?"2":"4")+suffix,compact?13:15); // 두 조건은 같은 글자 크기로 각 열의 중앙에 맞춘다.
        GUI.contentColor=previous; // 다음 문구에는 기존 글자색을 적용한다.
    }
    void BattleTraits() // 문장, 편성 수량, 특징명과 두 발동 기준을 나란히 표시한다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 입력 판정과 별도로 실제 화면에만 장식한다.
        var title=new Rect(TraitBand(0).x,506,TraitBand(0).width,24);RoundBand(title,new Color(.04f,.075f,.15f,.84f)); // 목록의 너비와 가운데에 제목을 맞춘다.
        Label(title,game.Training?(prefs.English?"Synergy off":"실습 · 시너지 미적용"):(prefs.English?"Synergies":"특징 시너지"),13); // 첫 수업에서는 보너스가 꺼진 이유를 알린다.
        for(int i=0;i<traitKo.Length;i++) // 이름과 수치 위치를 고정해 도중에 순서가 뒤집히지 않게 한다.
        {
            var trait=(SummonTrait)i;int count=game.TraitCount(trait),level=game.Tier(trait);var band=TraitBand(i); // 전투와 같은 단계 판정을 읽는다.
            float y=band.y;bool over=PointingAtTrait(i); // 포인터가 있는 항목만 강조한다.
            RoundBand(new Rect(22,y+1,142,39),over?new Color(.10f,.22f,.43f,.96f):new Color(.022f,.039f,.088f,level==0?.69f:.88f)); // 반투명한 가로 띠에 문장을 겹쳐 놓는다.
            var tint=GUI.color;if(level==0)GUI.color=new Color(.78f,.81f,.9f,.68f); // 미달 항목의 문장을 은은하게 만든다.
            Art(traitArt[i],new Rect(4,y-1,45,44),ScaleMode.ScaleToFit);GUI.color=tint; // 카드 분류와 동일한 문장을 쓴다.
            var old=GUI.contentColor;GUI.contentColor=level>0?gold:Color.white; // 실제 편성 장수도 활성 단계에 따라 강조한다.
            Label(new Rect(48,y,30,41),count.ToString(),20);GUI.contentColor=old; // 두 자리까지 들어가는 수량 열을 문장 중앙에 맞춘다.
            var name=new Rect(78,y+1,82,20);Label(name,TraitName(trait),14); // 두 기준의 정중앙 위에 한글과 영어 이름을 표시한다.
            float column=name.width*.5f; // 두 기준에 같은 너비를 배정한다.
            for(int t=0;t<2;t++)TraitRequirement(new Rect(name.x+t*column,name.yMax,column,19),t,level,true); // 2장과 4장을 같은 높이의 두 열에 정렬한다.
        }
    }
    void InspectTrait() // 문장에 마우스를 올리면 두 효과를 구체적으로 안내한다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 키보드 이벤트를 소비하지 않는다.
        for(int i=0;i<traitKo.Length;i++)if(PointingAtTrait(i)) // 선택된 줄에 대한 정보만 그린다.
        {
            var trait=(SummonTrait)i;bool en=prefs.English;int tier=game.Tier(trait); // 현재 보너스와 문구를 연결한다.
            Art("Frame/Panel",new Rect(14,275,612,193)); // 손패 영역과 시너지 목록 위쪽에 팝업을 연다.
            string condition=game.Training?(en?"Disabled in Intro":"소환학 개론에서는 적용되지 않습니다"):(en?"Tier ":"활성 단계  ")+tier+" / 2"; // 실습과 실제 적용을 구분한다.
            Ink(new Rect(36,298,568,40),TraitName(trait)+"     ·     "+condition,18); // 보유 수가 기준을 충족해도 실습이면 비활성으로 안내한다.
            for(int n=0;n<2;n++) // 두 줄로 발동 조건과 효과를 보여 준다.
            {
                var box=new Rect(44,343+44*n,74,42);TraitRequirement(box,n,tier,false); // 상세창에서도 별도 표식 없이 발동 기준을 같은 열에 표시한다.
                var previous=GUI.contentColor;GUI.contentColor=navy; // 밝은 패널 위에서 효과를 읽기 쉽게 한다.
                NumberText.Draw(new Rect(126,box.y,470,box.height),(en?tierEn:tierKo)[2*i+n],15,true); // 길이가 다른 두 설명의 왼쪽 끝과 기준별 높이를 맞춘다.
                GUI.contentColor=previous; // 다음 항목의 색상에 영향을 주지 않는다.
            }
            break; // 포인터 아래의 한 항목만 설명한다.
        }
    }
}
