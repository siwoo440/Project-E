using UnityEngine; // 전장과 경기 선택의 초상을 같은 원화에서 표시한다.
public sealed partial class Arena // 상대에 맞는 스탠딩 상단과 대사를 공유한다.
{
    static void RivalFace(int stage,Rect area) // 캐릭터별 빈 여백을 제외하고 실제 상반신을 사용한다.
    {
        var rival=Rival.At(stage);var image=ArtTexture(rival.Portrait); // 선택한 경기의 원화를 한 번만 읽는다.
        if(image==null){Art("Portrait/Student",area,ScaleMode.ScaleToFit);return;} // 특정 초상 누락으로 전투 진행을 막지 않는다.
        float w=(float)rival.Span/image.width,h=(float)rival.Span/image.height; // 정사각형을 유지하도록 가로와 세로 비율을 따로 산출한다.
        var uv=new Rect((float)rival.Left/image.width,1-h,w,h); // 위쪽에서부터 인물 얼굴과 교복까지 보이도록 한다.
        GUI.DrawTextureWithTexCoords(area,image,uv,true); // 복사본이나 별도 텍스처를 만들지 않고 투명도를 유지한다.
    }
    static string GreetingLines(string line) // 긴 인사를 두 줄로 나눌 때 단어가 끊기지 않게 한다.
    {
        int middle=line.Length/2,split=-1; // 짧은 한 문장이라도 양쪽 길이를 비슷하게 맞춘다.
        for(int i=1;i<line.Length-1;i++) // 가운데와 가장 가까운 공백을 찾는다.
        {
            if(line[i]!=' ')continue; // 단어 안에서 자르지 않는다.
            if(split<0 || Mathf.Abs(i-middle)<Mathf.Abs(split-middle))split=i; // 문장 부호가 없을 때 쓸 후보를 기억한다.
            if(i>line.Length/4 && i<line.Length*3/4 && ".!?,".IndexOf(line[i-1])>=0){split=i;break;} // 문장이 나뉘는 지점을 우선한다.
        }
        return split<0?line:line.Substring(0,split)+"\n"+line.Substring(split+1); // 원문과 문장 부호를 유지한다.
    }
    static void RivalSummary(int stage,Match.Briefing info,bool replay) // 선택한 상대의 초상과 인사 및 상태를 한 영역에 표시한다.
    {
        bool en=prefs.English;var rival=Rival.At(stage); // 현재 언어와 인물 정보를 읽는다.
        var accent=dialogueThemes[rival.Portrait].Accent; // 대화창과 초상 장식에 같은 인물색을 적용한다.
        RoundBand(new Rect(642,171,198,198),Color.Lerp(accent,Color.white,.62f),99); // 인물 뒤에 얇은 색 테두리를 둔다.
        RoundBand(new Rect(645,174,192,192),Color.Lerp(accent,Color.white,.87f),96); // 캐릭터 원화가 묻히지 않도록 바탕을 밝힌다.
        DialogueDiamond(655,203,11,accent);DialogueDiamond(674,185,7,gold); // 인물색과 금색 장식을 연결한다.
        RivalFace(stage,new Rect(633,161,216,216)); // 기존의 작은 상반신을 소환수 목록이 있던 자리까지 확대한다.
        Fill(new Rect(643,376,197,2),new Color(.72f,.51f,.22f,.76f)); // 초상의 하단 잘림을 가느다란 금선으로 마감한다.
        Dialogue(new Rect(855,159,348,136),rival.Portrait,rival.Name(en),GreetingLines(rival.Greeting(en,replay)),19); // 각자의 이름표 색을 유지해 첫 인사와 재대결 인사를 표시한다.
        Art("Control/ListRow",new Rect(850,306,358,76)); // 대사 아래쪽까지 상태 표시를 늘린다.
        Art("Icon/HP",new Rect(866,328,32,32),ScaleMode.ScaleToFit); // 소환사 체력을 나타낸다.
        Ink(new Rect(900,320,82,48),en?"HP":"상대 체력",16); // 아래쪽에서 체력과 주기 정보를 나란히 본다.
        Ink(new Rect(981,319,38,49),info.EnemyHealth.ToString(),23); // 실제 경기와 같은 시작 체력을 적는다.
        Fill(new Rect(1028,323,1,42),new Color(.69f,.47f,.23f,.65f)); // 체력과 반복 간격을 시각적으로 구분한다.
        Ink(new Rect(1036,320,94,48),en?"Cycle":"소환 주기",16); // 턴 순서가 반복된다는 점을 알린다.
        Ink(new Rect(1127,320,70,48),info.Lineup.Length+(en?" turns":"턴"),18); // 실제 상대 패턴의 길이만 사용한다.
    }
    void AcademyCapture(string key) // 별도 검수 프로필에서만 로비와 상대 모습을 재현한다.
    {
        if(key=="Lobby" || key=="LobbyStart" || key=="LobbyEdit" || key=="LobbyEditEN" || key=="LobbyTrack" || key=="LobbyTrackEN") // 처음 들어온 로비와 수료 후 중간 진행을 구분한다.
        {
            screen="Lobby";profile=new Profile();prefs.English=key.EndsWith("EN",System.StringComparison.Ordinal); // 실제 저장 파일을 열거나 변경하지 않는다.
            if(key=="LobbyEdit" || key=="LobbyEditEN")profile.Change(Card.Get("N-09"),-1); // 덱 미완성 상태의 아이콘과 안내를 확인한다.
            if(key=="LobbyTrack" || key=="LobbyTrackEN") // 조건에 맞는 실습과 이전 경기 보상을 같은 순서로 받는다.
            {
                var lesson=new School(); // 실제 실습으로 기초 학습과 수료가 각각 기록되게 한다.
                for(int i=0;i<=10;i++)if(!lesson.Accept(i,profile))throw new System.InvalidOperationException("로비 학습 재현 실패"); // 마지막 수료 선택까지 확인한다.
                for(int stage=1;stage<=2;stage++) // 2경기 승리를 통해 인장 수량과 미완료 배너를 검사한다.
                {
                    var battle=ReviewPath.Play(profile,stage);profile.Award(battle.Attempt,battle.Result,stage); // 임시 프로필에 실제 승리 보상을 적용한다.
                }
                var record=new AcademyRecord(profile); // 수료와 경기 승리가 모두 반영됐는지 검사한다.
                if(!record.Advice || !record.Welcome || record.Wins!=2 || profile.Gold!=150 || profile.Seals!=1)throw new System.InvalidOperationException("로비 재화와 수료 상태 불일치"); // 촬영용으로 임의의 숫자를 넣지 않는다.
            }
            Debug.Log("Campus "+key+" "+profile.Gold +", seals "+profile.Seals);return; // 검수한 잔액과 장면을 남긴다.
        }
        if(key!="Rival1" && key!="Rival2" && key!="Rival3" && key!="Rival4")return; // 다른 검수 화면의 입력을 유지한다.
        selectedStage=key[key.Length-1]-'0';OpenGame(); // 첫 턴의 실제 경기 상대와 소환수 배치를 불러온다.
        var opponent=Rival.At(game.Stage); // 플레이어가 선택한 상대의 이름과 그림을 확인한다.
        if(ArtTexture(opponent.Portrait)==null)throw new System.InvalidOperationException("상대 초상 누락 "+opponent.Portrait); // 공통 대체 초상을 정상 원화로 오인하지 않는다.
        Debug.Log("Rival "+game.Stage+" "+opponent.Portrait); // 검수 기록에 원화 식별자를 남긴다.
    }
}
