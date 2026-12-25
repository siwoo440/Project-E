using UnityEngine; // 출전 전 경기 정보 패널과 목록을 표시한다.
public sealed partial class Arena // 상세 열람과 실제 경기 입장을 구분한다.
{
    int previewStage; // 잠긴 경기의 정보를 보더라도 실제 출전 대상을 바꾸지 않는다.
    static readonly string[] tacticsKo={ // 처음 도전할 때 준비해야 할 행동을 알려 준다.
        "고정 손패로 배치와 밀기를 연습하세요.\n손패 교환과 진영 효과는 적용되지 않습니다.", // 소환학 개론의 예외 규칙이다.
        "페인트폭스는 가까운 아군을 교란합니다.\n배치를 확정하기 전 위치를 확인하세요.", // 교란 뒤에 달라지는 위치를 안내한다.
        "탄야를 정면에 두면 아군이 밀려납니다.\n뒤에 빈칸이 있어야 충돌 피해를 피합니다.", // 밀기와 막힌 칸의 위험을 알린다.
        "카이의 체력이 3 이하가 되면 다음 턴에 각성해요.\n전열에 나오는 적의 공격력이 1 오릅니다." // 각성 조건과 위험한 열을 표시한다.
    };
    static readonly string[] tacticsEn={ // 영문 메뉴에도 입장 전에 알아야 할 규칙을 표시한다.
        "Use the fixed opening hand to practise deployment.\nNo redraw or faction bonuses.", // 첫 경기의 고정 손패를 설명한다.
        "Feint Fox can displace nearby allies.\nCheck the preview before committing.", // 무작위 이동을 예고한다.
        "Tanya pushes units back.\nLeave room behind yours to avoid impact damage.", // 밀기 충돌을 피하는 방법을 설명한다.
        "At 3 HP or less, Kai awakens next turn.\nFrontline enemies gain 1 ATK." // 카이의 각성을 미리 알린다.
    };
    bool CanEnterStage(int stage) => stage>0 && stage<=Match.Names.Length && profile.Unlocked>=stage && profile.ValidDeck; // 덱을 편집한 뒤에도 해금과 20장 조건을 다시 검사한다.
    void BrowseStages() // 덱 편집에서 출전할 경기를 다시 고르게 한다.
    {
        previewStage=selectedStage>=1 && selectedStage<=profile.Unlocked && selectedStage<=Match.Names.Length?selectedStage:0; // 방금 편집했던 경기로 돌아오도록 한다.
        saveError="";screen="Stages"; // 저장이 완료된 뒤에만 경기 상세로 이동한다.
    }
    static string PrizeText(int goldAmount,int seals,Card card) // 보상이 없는 항목은 숨기고 지급되는 항목만 나열한다.
    {
        string text=goldAmount>0?goldAmount+" G":""; // 지급 예정 골드를 표시한다.
        if(seals>0)text+=(text.Length>0?"    +    ":"")+(prefs.English?"Seal":"인장")+" × "+seals; // 재승으로 얻을 수 있는 인장도 표시한다.
        if(card!=null)text+=(text.Length>0?"    +    ":"")+(prefs.English?card.English:card.Name)+" × 1"; // 지정 카드를 보상 규칙에서 조회한다.
        return text.Length>0?text:prefs.English?"None":"없음"; // 무보상과 미표시를 구분한다.
    }
    static void StageReward(int y,string label,string reward,bool current) // 첫 승리 보상과 재승 보상을 한 행씩 표시한다.
    {
        var row=new Rect(648,y,554,52); // 보상 내용을 가로로 나란히 배치한다.
        Art("Control/ListRow",row); // 수치와 배경의 대비를 유지한다.
        var tag=new Rect(652,y+2,154,48); // 해당 경기의 다음 보상을 강조할 영역이다.
        if(current)Art("Control/Selected",tag); // 다음 승리에서 실제로 받을 보상만 금색으로 표시한다.
        Ink(tag,label,17);Ink(new Rect(808,y,377,52),reward,18); // 긴 보상명과 수량을 구분한다.
    }
    void StageList() // 경기 버튼은 상세 정보를 고르는 데만 사용한다.
    {
        int stage=previewStage>0?previewStage:Mathf.Min(profile.Unlocked,Match.Names.Length); // 처음 들어오면 아직 이기지 않은 경기를 선택한다.
        for(int i=1;i<=Match.Names.Length;i++) // 모든 경기의 목표와 보상을 미리 열람할 수 있다.
        {
            string suffix=i>profile.Unlocked?"    · 잠김":i<profile.Unlocked?(prefs.English?"    · Cleared":"    · 완료"):""; // 완료 및 잠금 상태를 구분한다.
            if(ChoiceButton(new Rect(102,272+(i-1)*72,428,65),i+"   "+Match.Names[i-1]+suffix,i==stage,19)){previewStage=stage=i;Cue("01");} // 선택을 바꿔도 경기를 즉시 시작하지 않는다.
        }
        if(Button(new Rect(166,573,300,62),"로비로")){screen="Lobby";previewStage=0;return;} // 돌아갈 때 잠긴 경기의 미리보기를 해제한다.
        StagePanel(stage); // 현재 경기의 상세와 출전 버튼을 표시한다.
    }
    void StagePanel(int stage) // 입장 전에 체력과 위험 요소, 보상을 확인한다.
    {
        var info=Match.Describe(stage);bool en=prefs.English; // 실제 편성 정보를 사용한다.
        bool locked=stage>profile.Unlocked;bool replay=stage<profile.Unlocked; // 첫 클리어와 이미 지난 경기를 구별한다.
        Art("Frame/Archive",new Rect(604,30,642,660)); // 로비 우측 공간에 금장 정보 패널을 배치한다.
        Label(new Rect(666,61,518,65),"STAGE  "+stage+"     ·     "+Match.Names[stage-1],25); // 실제 경기 이름과 번호를 표시한다.
        Ink(new Rect(642,147,275,49),en?"Enemy lineup":"상대 편성",21); // 적군 종류를 안내한다.
        Art("Icon/HP",new Rect(982,157,28,28)); // 전투 HUD와 같은 하트 아이콘으로 상대 소환사 체력을 표시한다.
        Ink(new Rect(1013,150,171,43),(en?"Enemy HP  ":"상대 체력  ")+info.EnemyHealth,17); // 체력이 적 소환사 기준임을 명시한다.
        int count=info.Opponents.Length; // 적 종류에 맞추어 패널 가운데로 정렬한다.
        for(int j=0;j<count;j++) // 모든 턴에 등장하는 소환수 원화를 보여 준다.
        {
            var card=info.Opponents[j];float x=925-87*count+174*j; // 소환수 이름을 위한 가로 폭을 확보한다.
            Creature(card,true,new Rect(x+37,198,100,77)); // 게임처럼 적군은 왼쪽을 바라보게 한다.
            Ink(new Rect(x+2,275,170,35),card.Name,16); // 영어 설정이면 영문 카드명을 표시한다.
        }
        Fill(new Rect(654,316,542,2),new Color(.74f,.55f,.27f,.62f)); // 적 정보와 공략 안내를 나눈다.
        Ink(new Rect(642,326,566,76),en?tacticsEn[stage-1]:tacticsKo[stage-1],18); // 위험 요소와 공략을 두 줄로 안내한다.
        StageReward(415,en?"First win":"첫 승리",PrizeText(info.FirstGold,info.FirstSeals,info.FirstCard),!replay); // 첫 승리로 지급할 자산을 표시한다.
        StageReward(472,en?"Repeat win":"재승",PrizeText(info.ReplayGold,info.ReplaySeals,null),replay); // 반복 승리의 보상을 구분한다.
        string note=locked?(en?"Clear stage "+(stage-1)+" to unlock.":Match.Names[stage-2]+" 승리 후 해금"):!profile.ValidDeck?(en?"Build a valid 20-card deck.":"덱을 20장으로 완성하세요."):stage==1?(en?"Practice deck  ·  20 cards":"실습용 고정 덱   ·   20장"):(en?"Current deck  ·  20 cards":"현재 덱   ·   20장"); // 해금 조건과 사용할 덱을 표시한다.
        Ink(new Rect(659,527,532,41),note,17); // 잠긴 이유를 출전 버튼 가까이에 표시한다.
        if(Button(new Rect(674,578,239,66),"덱 편성",19)){if(!locked)selectedStage=stage;screen="Deck";return;} // 잠긴 경기의 번호를 출전용으로 저장하지 않는다.
        GUI.enabled=draft==null && CanEnterStage(stage); // 설정 중이거나 입장할 수 없으면 출전만 차단한다.
        if(Button(new Rect(938,578,239,66),locked?"잠김":"출전",20) && CanEnterStage(stage)){selectedStage=stage;previewStage=0;OpenGame();} // 확인한 경기의 1턴에 입장한다.
        GUI.enabled=draft==null; // 설정 화면이 열려 있다면 바탕 입력은 계속 막는다.
    }
    void StageCapture(string key) // 기존 검수 순서에 관계없이 상세 화면을 재현한다.
    {
        previewStage=0; // 이전에 선택한 경기 상태를 지운다.
        if(key!="StageIntro" && key!="StageLocked" && key!="StageTrial" && key!="StageNebula" && key!="StageBossEN" && key!="StageReplay")return; // 다른 촬영 화면은 초기 상태로 유지한다.
        screen="Stages";prefs.English=key=="StageBossEN"; // 한국어와 영어 상세 화면을 분리한다.
        previewStage=key=="StageIntro"?1:key=="StageTrial"?2:key=="StageNebula"?3:4; // 검수할 경기 번호를 선택한다.
        profile.Unlocked=key=="StageReplay"?5:key=="StageLocked"?1:previewStage; // 잠금과 최초 및 반복 승리를 구별한다.
        var info=Match.Describe(previewStage); // 임시 프로필로 계산한 정보를 가져온다.
        if(CanEnterStage(previewStage)!=(key!="StageLocked") || profile.Gold!=0 || profile.Seals!=0 || profile.Settled.Length!=0 || info.Opponents.Length==0)throw new System.InvalidOperationException("경기 상세 검증 실패"); // 조회 중 실제 보상 지급이나 잘못된 입장을 막는다.
        Debug.Log("Stage info OK "+previewStage+" opponents "+info.Opponents.Length+" first "+info.FirstGold+" repeat "+info.ReplayGold); // 실제 지급 예상값을 기록한다.
    }
}
