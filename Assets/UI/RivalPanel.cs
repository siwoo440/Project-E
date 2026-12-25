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
    static void RivalLine(int stage,int hp,bool replay) // 선택한 인물과 도전 상태에 맞춰 한 줄 대사를 보여 준다.
    {
        bool en=prefs.English;var rival=Rival.At(stage); // 경기 번호와 언어를 대사와 동일하게 유지한다.
        Art("Control/ListRow",new Rect(642,143,566,73)); // 이전 상대 편성 영역만 사용해 보상과 공략을 가리지 않는다.
        RivalFace(stage,new Rect(652,147,63,63)); // 전투에 표시할 상대의 상반신을 먼저 보여 준다.
        Ink(new Rect(720,147,269,30),rival.Name(en)+(en?"   ·   Enemy lineup":"   ·   상대 편성"),16); // 상대와 등장 소환수의 관계를 적는다.
        Art("Icon/HP",new Rect(1005,153,20,20),ScaleMode.ScaleToFit); // 전투와 같은 하트 원화를 사용한다.
        Ink(new Rect(1025,147,160,30),(en?"Enemy HP   ":"상대 체력   ")+hp,16); // 실제 시작 체력과 동일한 수치를 표시한다.
        Ink(new Rect(717,176,471,30),"“"+rival.Greeting(en,replay)+"”",15); // 같은 경기를 다시 선택할 때는 재대결 대사로 바꾼다.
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
