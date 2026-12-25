using UnityEngine; // 상대 편성의 카드와 소환 순서를 그린다.

public sealed partial class Arena // 상대 덱은 플레이어의 편집용 덱 및 도감과 분리한다.
{
    Card rivalChoice; // 상대 덱에서 현재 살펴보는 카드 한 종을 가리킨다.
    Rect rivalPressed; // 카드를 누른 채 다른 칸으로 끌어 놓으면 선택하지 않는다.
    Rect RivalButtonFace(Rect area) // 다른 금장 메뉴 버튼과 동일한 높이 변화를 적용한다.
    {
        if(rivalPressed!=area || !GUI.enabled || !area.Contains(Event.current.mousePosition))return ButtonFace(area); // 대기 중에는 기본 효과를 사용한다.
        area.y+=1;return area; // 누르는 동안 살짝 내려간다.
    }
    static readonly Rect rivalOpen=new Rect(644,574,200,71),rivalBack=new Rect(894,578,292,67); // 그릴 때와 입력을 받을 때 같은 버튼 범위를 사용한다.
    static Rect RivalCardArea(Rect box)=>new Rect(box.x,box.y,box.width,box.height+44); // 카드 아래의 횟수도 선택 영역에 포함한다.
    static float TurnHeight(int turns)=>turns==4?75:turns==3?91:109; // 소환 주기에 맞게 행 간격을 조절한다.
    static float TurnCenter(int turns,int turn)=>290+(turn+.5f-turns*.5f)*TurnHeight(turns); // 전체 소환 순서를 패널 가운데에 맞춘다.
    static Rect RivalTurnSlot(Card[][] rows,int turn,int i) // 해당 턴의 각 소환수를 개별로 고를 수 있게 한다.
    {
        float side=Mathf.Min(74,TurnHeight(rows.Length)-18); // 아이콘이 행 밖으로 나가지 않게 한다.
        float x=1091+(i-(rows[turn].Length-1)*.5f)*79; // 등장 수에 맞춰 정렬한다.
        return new Rect(x-side/2,TurnCenter(rows.Length,turn)-side/2,side,side); // 그림 위치와 선택 영역을 일치시킨다.
    }
    Rect RivalTarget(Vector2 point,out Card card) // 상대 덱 버튼 또는 선택한 카드의 실제 화면 영역을 찾는다.
    {
        card=null; // 이동 버튼을 누를 때는 상세 카드를 변경하지 않는다.
        if(screen=="Stages")return rivalOpen.Contains(point)?rivalOpen:Rect.zero; // 다른 경기 메뉴에는 영향을 주지 않는다.
        if(rivalBack.Contains(point))return rivalBack; // 오른쪽의 복귀 버튼을 검사한다.
        var info=Match.Describe(previewStage);int n=info.Opponents.Length; // 현재 보고 있는 경기의 실제 편성을 불러온다.
        for(int i=0;i<n;i++) // 큰 카드와 소환 횟수를 한 영역으로 취급한다.
        {
            var area=RivalCardArea(RivalCardBox(n,i)); // 가운데 정렬한 카드의 위치를 구한다.
            if(area.Contains(point)){card=info.Opponents[i];return area;} // 소환수의 상세 정보로 연결한다.
        }
        for(int turn=0;turn<info.Lineup.Length;turn++) // 턴별 목록의 중복 소환도 각각 선택할 수 있다.
        {
            var cards=info.Lineup[turn]; // 해당 턴의 실제 소환 순서를 사용한다.
            for(int i=0;i<cards.Length;i++) // 턴에 배치되는 아이콘을 검사한다.
            {
                var slot=RivalTurnSlot(info.Lineup,turn,i); // 같은 소환수라도 누른 위치를 구분한다.
                if(slot.Contains(point)){card=cards[i];return slot;} // 큰 카드와 같은 원본을 가리킨다.
            }
        }
        return Rect.zero; // 빈 곳은 다른 조작을 막지 않는다.
    }
    bool HandleRivalPointer(EventType type,Vector2 point,int button) // 실제 플레이와 입력 검수에서 같은 클릭 판정을 사용한다.
    {
        if(draft!=null || (screen!="Stages" && screen!="RivalDeck")){rivalPressed=Rect.zero;return false;} // 설정이나 다른 메뉴로 이동하면 누름을 취소한다.
        if(button!=0 || (type!=EventType.MouseDown && type!=EventType.MouseUp))return false; // 왼쪽 클릭 이외에는 개입하지 않는다.
        if(type==EventType.MouseUp && rivalPressed.width==0)return false; // 다른 메뉴가 받은 누름은 해당 메뉴에서 처리한다.
        var target=RivalTarget(point,out var card); // 배율이 반영된 입력 위치로 대상을 찾는다.
        if(type==EventType.MouseDown){rivalPressed=target;return target.width>0;} // 누른 위치를 다음 입력까지 보관한다.
        var pressed=rivalPressed;rivalPressed=Rect.zero; // 한 번의 클릭으로 한 번만 선택한다.
        if(pressed!=target)return true; // 누른 영역을 벗어난 뒤 놓으면 선택을 취소한다.
        if(target==rivalOpen)OpenRivalDeck(ShownStage); // 잠금과 관계없이 미리보기만 연다.
        else if(target==rivalBack){Cue("01");CloseRivalDeck();} // 직전에 보던 경기로 돌아간다.
        else SelectRivalCard(card); // 카드와 턴별 초상에서 동일한 상세 정보를 연다.
        return true; // 방금 연 화면으로 입력이 넘어가지 않게 한다.
    }
    void RivalDeckButton(Rect slot) // 경기 선택 하단에 카드 뒷면이 겹친 버튼을 둔다.
    {
        bool hover=GUI.enabled && slot.Contains(Event.current.mousePosition); // 실제 클릭 범위 안에서만 강조한다.
        var face=RivalButtonFace(slot); // 카드와 버튼이 함께 움직이게 한다.
        Art(hover?"Control/Selected":"Blue",face); // 로비 메뉴와 같은 선택 색을 사용한다.
        var saved=GUI.matrix; // 카드 그림에만 회전을 적용한다.
        for(int i=0;i<2;i++) // 금테가 있는 게임 카드 뒷면을 포갠다.
        {
            var center=new Vector2(face.x+42+i*13,face.center.y-1); // 겹친 모서리와 두께를 보여 준다.
            GUI.matrix=saved*Matrix4x4.TRS(center,Quaternion.Euler(0,0,i==0?-12:7),Vector3.one); // 화면 배율을 곱하기 전 버튼 내부를 기준으로 기울인다.
            DrawCardBack(new Rect(-17,-24,34,48));GUI.matrix=saved; // 실제 더미와 같은 그림을 사용한다.
        }
        var text=new Rect(face.x+72,face.y,face.width-91,face.height); // 카드 그림 옆에 기능을 분명히 적는다.
        string label=prefs.English?"Rival deck":"상대 덱 보기"; // 내 덱 편집과 구분한다.
        if(hover)Ink(text,label,17);else Label(text,label,17); // 리본에 맞춰 글씨 색을 고른다.
    }
    void OpenRivalDeck(int stage) // 잠금과 무관하게 경기에서 공개하는 편성을 읽는다.
    {
        previewStage=stage;rivalChoice=Match.Describe(stage).Opponents[0]; // 출전 대상과 플레이어 덱을 바꾸지 않는다.
        screen="RivalDeck";Cue("01"); // 상대의 카드를 보는 화면으로 이동한다.
    }
    void CloseRivalDeck() // 열람 전 경기의 상세 화면으로 돌아간다.
    {
        rivalPressed=Rect.zero;rivalChoice=null;screen="Stages"; // 선택한 경기 번호만 유지한다.
    }
    void SelectRivalCard(Card card) // 큰 카드와 턴별 초상이 같은 정보를 가리킨다.
    {
        rivalChoice=card;Cue("01"); // 사용자 보유 카드에 추가하지 않고 설명만 교체한다.
    }
    static Rect RivalCardBox(int count,int index) // 현재 경기에서 쓰는 두 종에서 네 종까지 가운데에 놓는다.
    {
        float gap=count==4?177:199; // 네 종도 한 줄 안에 들어오는 간격을 선택한다.
        return new Rect(421+(index-(count-1)*.5f)*gap-74,186,148,217); // 카드 원래 비율을 유지한다.
    }
    void RivalCard(Card card,Rect box,int times) // 기본 능력치와 한 주기 동안의 실제 소환 횟수를 표시한다.
    {
        bool selected=card==rivalChoice; // 같은 카드가 등장한 턴을 함께 강조한다.
        var hit=RivalCardArea(box); // 카드와 아래 횟수 표기를 함께 누를 수 있다.
        var pose=RivalButtonFace(hit);box.y=pose.y; // 클릭하기 전에 카드 움직임을 보여 준다.
        bool over=GUI.enabled && hit.Contains(Event.current.mousePosition); // 마우스로 가리킨 칸을 구한다.
        if(selected || over)RoundBand(new Rect(box.x-5,box.y-5,box.width+10,box.height+10),selected?gold:new Color(.23f,.52f,.91f),12); // 현재 선택한 카드에 금테를 두른다.
        var old=GUI.matrix; // 기존 손패와 같은 수치 및 등급 아이콘을 확대해 쓴다.
        GUI.matrix=old*Matrix4x4.TRS(box.position,Quaternion.identity,new Vector3(box.width/124,box.height/182,1)); // 고정 글자 위치까지 원본과 함께 확대한다.
        Face(new Rect(0,0,124,182),card,false);GUI.matrix=old; // 카드 앞면을 그린 뒤 다음 영역의 배율을 복구한다.
        var badge=new Rect(box.x+13,box.yMax+10,box.width-26,34); // 카드 앞면과 출현 횟수 표기를 나눈다.
        RoundBand(badge,selected?navy:new Color(.86f,.75f,.59f,.42f),8); // 선택한 수치만 짙게 표시한다.
        string amount=prefs.English?times+(times==1?" summon":" summons"):times+"회 소환"; // 보유 장수 대신 주기 안의 횟수로 적는다.
        if(selected)Label(badge,amount,16);else Ink(badge,amount,16); // 영문 복수형과 숫자 글꼴을 유지한다.
    }
    static void RivalDetails(Card card) // 상대 덱의 선택 카드 한 종을 크게 설명한다.
    {
        Art("Control/ListRow",new Rect(57,468,728,180)); // 원화와 능력 및 효과를 하나의 영역 안에 둔다.
        Creature(card,true,new Rect(80,490,159,130)); // 전장에 등장할 때의 모습을 보여 준다.
        Fill(new Rect(260,496,1,122),new Color(.72f,.51f,.23f,.65f)); // 소환수 모습과 설명을 나눈다.
        Art("Control/Tab",new Rect(281,485,249,44)); // 긴 카드명도 사용할 수 있는 명패를 쓴다.
        Label(new Rect(289,485,215,44),prefs.English?card.English:card.Name,18); // 상대의 고유 이름을 사용한다.
        Grade(new Rect(539,491,55,32),card.Rarity); // 실제 카드 등급을 표시한다.
        ElementIcon(new Rect(604,490,34,34),card.ElementEn); // 원래 속성 아이콘을 사용한다.
        Ink(new Rect(642,486,107,42),TraitName(card.Trait),17); // 시너지에 쓰는 특징을 표시한다.
        Mark(329,540,"MP",card.Cost.ToString(),70);Mark(483,540,"Attack",card.Attack.ToString(),70);Mark(628,540,"HP",card.Hp.ToString(),70); // 비용과 기본 공격력 및 체력을 구분한다.
        InfoText(new Rect(284,568,469,60),card,17); // 실제 전투에 쓰이는 카드의 스킬 설명을 불러온다.
    }
    void RivalTurns(Match.Briefing info) // 한 주기의 모든 턴을 순서대로 보여 준다.
    {
        bool en=prefs.English;int length=info.Lineup.Length; // 실제 소환 횟수와 중복 여부를 유지한다.
        float h=TurnHeight(length); // 표시할 턴 수에 따라 행 간격을 맞춘다.
        for(int turn=0;turn<length;turn++) // 규칙에 지정된 첫 등장 순서로 나열한다.
        {
            float y=TurnCenter(length,turn);var cards=info.Lineup[turn]; // 해당 턴에서 나오는 모든 카드를 읽는다.
            Art("Control/ListRow",new Rect(857,y-h/2,365,h)); // 턴 단위로 떨어진 양피지 행을 둔다.
            Art("Control/Tab",new Rect(866,y-21,100,42)); // 왼쪽에 턴 번호용 파란 명패를 표시한다.
            Label(new Rect(868,y-20,85,40),en?"Turn "+(turn+1):(turn+1)+"턴",16); // 첫 턴을 일부터 표시한다.
            for(int i=0;i<cards.Length;i++) // 같은 소환수가 두 번 나오면 두 칸 모두 표시한다.
            {
                var c=cards[i];var slot=RivalTurnSlot(info.Lineup,turn,i);float side=slot.width; // 소환수마다 그림과 입력 범위를 일치시킨다.
                if(c==rivalChoice || GUI.enabled && slot.Contains(Event.current.mousePosition)) // 선택 카드와 연결되는 모든 턴을 강조한다.
                {
                    RoundBand(slot,c==rivalChoice?new Color(.93f,.65f,.12f):navy,9); // 현재 선택과 마우스 강조를 구별한다.
                    RoundBand(new Rect(slot.x+2,slot.y+2,side-4,side-4),new Color(1,.94f,.74f),8); // 원화 주변을 밝게 처리한다.
                }
                Creature(c,true,RivalButtonFace(slot)); // 상대 편의 시선 방향을 지킨다.
            }
        }
        Fill(new Rect(867,450,345,2),new Color(.72f,.51f,.22f,.6f)); // 전술 힌트와 순서를 나눈다.
        Ink(new Rect(862,461,356,30),en?"Match tip":"공략 힌트",18); // 카드를 본 뒤 참고할 정보를 제공한다.
        Ink(new Rect(862,491,356,79),en?tacticsEn[previewStage-1]:tacticsKo[previewStage-1],15); // 선택창에서 뺀 공략 문구는 여기서 확인한다.
    }
    void RivalDeck() // 상대의 카드 보기 전용 화면을 구성한다.
    {
        var info=Match.Describe(previewStage);bool en=prefs.English; // 플레이어의 덱과 구분해 해당 경기만 읽는다.
        Art("Campus",new Rect(0,0,1280,720)); // 경기 선택과 같은 장소를 유지한다.
        Fill(new Rect(0,0,1280,720),new Color(.02f,.06f,.15f,.23f)); // 패널 외부의 배경 밝기를 조금 낮춘다.
        Art("Frame/Archive",new Rect(16,22,810,676)); // 왼쪽의 큰 금테 영역에 카드와 설명을 둔다.
        Art("Frame/Archive",new Rect(820,22,439,676)); // 오른쪽의 별도 명부에 턴별 순서를 둔다.
        RivalFace(previewStage,new Rect(169,53,65,65)); // 선택한 소환사와 현재 덱의 관계를 보여 준다.
        Label(new Rect(236,50,438,71),Rival.At(previewStage).Name(en)+(en?"   ·   Rival deck":"   ·   상대 덱"),26); // 누구의 덱인지 제목으로 명시한다.
        Label(new Rect(852,50,375,71),en?"Summon order":"턴별 소환 순서",23); // 순서 목록의 제목을 표시한다.
        int n=info.Opponents.Length; // 고유한 카드 종류를 센다.
        string summary=en?n+" types    ·    "+info.Total+" summons every "+info.Lineup.Length+" turns":"소환수 "+n+"종    ·    "+info.Lineup.Length+"턴마다 반복    ·    총 "+info.Total+"회 소환"; // 플레이어 덱 장수와 혼동하지 않게 한다.
        Ink(new Rect(73,132,698,40),summary,18); // 한 주기에 몇 번 나오는지 알려 준다.
        for(int i=0;i<n;i++)RivalCard(info.Opponents[i],RivalCardBox(n,i),info.Appearances[i]); // 같은 소환수는 한 장에 횟수를 모아 표시한다.
        RivalTurns(info);RivalDetails(rivalChoice); // 턴별 선택도 같은 프레임에 설명으로 반영한다.
        var face=RivalButtonFace(rivalBack); // 턴 순서 아래에 이전 화면 버튼을 둔다.
        Art("Blue",face);Label(face,en?"Back to stages":"경기 선택으로",20); // 공통 버튼의 크기와 색을 맞춘다.
    }
}
