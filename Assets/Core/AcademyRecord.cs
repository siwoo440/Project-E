using System; // 저장된 해금 범위를 경기 수 안으로 제한한다.
public readonly struct AcademyRecord // 저장 형식을 늘리지 않고 이미 완료한 과제와 경기 수를 읽는다.
{
    public readonly bool Advice,Welcome; // 유이의 조언과 입학 실습 수료를 서로 다른 업적으로 취급한다.
    public readonly int Wins; // 반복 승리를 제외하고 처음으로 통과한 경기 수다.
    public AcademyRecord(Profile profile) // 화면을 열어도 지급 기록과 진행도를 변경하지 않는다.
    {
        Advice=profile.Learned;Welcome=profile.TutorialDone; // 여섯 번째 과정과 마지막 수료 확인을 따로 읽는다.
        Wins=Math.Min(Match.Names.Length,Math.Max(0,profile.Unlocked-1)); // 다음 경기 번호에서 이미 통과한 경기 수만 계산한다.
    }
    public bool Complete=>Wins==Match.Names.Length; // 모든 경기에서 승리했을 때만 완료로 본다.
    public string Upcoming=>Complete?"":Match.Names[Wins]; // 마지막 승리 후에는 존재하지 않는 다음 경기를 조회하지 않는다.
}
public sealed class Rival // 경기 선택의 발화자와 전투 화면의 인물을 동일하게 연결한다.
{
    public readonly string Portrait; // 기존 스탠딩 원화의 상대 경로를 사용한다.
    public readonly int Left,Span; // 원본의 가로 시작 픽셀과 상반신을 표시할 정사각형 너비를 보관한다.
    readonly string ko,en,firstKo,firstEn,againKo,againEn; // 양 언어의 첫 도전과 재대결 대사를 구분한다.
    Rival(string art,int left,int span,string name,string english,string first,string opening,string again,string rematch) // 인물별 원화와 두 종류의 대사를 이어 준다.
    {
        Portrait="Portrait/"+art;Left=left;Span=span; // 기존 초상 파일과도 같은 방식으로 읽는다.
        ko=name;en=english;firstKo=first;firstEn=opening;againKo=again;againEn=rematch; // 모든 문구는 메뉴에서 고른 언어를 따른다.
    }
    public string Name(bool english)=>english?en:ko; // 초상 옆에 상대의 이름 또는 직책을 표시한다.
    public string Greeting(bool english,bool replay)=>replay?(english?againEn:againKo):(english?firstEn:firstKo); // 완료한 경기에 재입장하면 다른 인사를 들려준다.
    static readonly Rival[] roster={ // 리그의 순서와 기존 원화의 인물 설정을 연결한다.
        new Rival("Yui",109,231,"유이","Yui","파트너와 눈을 맞춰 봐. 다 같이, 링크 온!","Look at your partner. Together now, link on!","처음 링크하던 날, 기억나? 한 번 더 해 보자!","Remember our first link? One more time!"), // 기초 링크 수업을 지도하는 유이가 첫 상대가 된다.
        new Rival("FlameStudent",111,218,"열정관 학생","Flame student","페인트폭스, 살짝 장난을 쳐 볼까?","Feint Fox, shall we shake things up?","이번에도 페인트폭스의 장난을 읽어 낼까?","Can you spot Feint Fox’s trick again?"), // 실습전에는 이름을 정하지 않은 아카데미 학생을 사용한다.
        new Rival("NebulaAce",113,224,"성운관 에이스","Nebula ace","탄야가 달려온다! 뒤로 물러설 틈은 있겠지?","Here comes Tanya! Got room to step back?","이번엔 탄야와 내가 네 배치를 읽어 볼게.","This time, Tanya and I will read your plan."), // 성운관의 밀어내기 훈련을 예고한다.
        new Rival("Kai",102,215,"카이","Kai","루미, 우리 같이 연습한 걸 다 보여 주자!","Lumi, let’s show them how hard we trained!","한 판 더 하자! 플레임폭스도 벌써 준비됐대.","One more match? Flame Fox is ready!"), // 단짝 카이와 플레임폭스의 친선 대결을 강조한다.
    };
    public static Rival At(int stage)=>roster[stage-1]; // 경기 번호는 기존 전투와 동일하게 1부터 센다.
}
