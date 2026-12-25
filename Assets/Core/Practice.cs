public sealed partial class Match // 첫 세 경기를 연결한다.
{
    public static readonly string[] Names={"소환학 개론","열정관 실습전","성운관 모의전","카이 보스전"}; // 스테이지 이름을 등록한다.
    static readonly string[][] Patterns={ // 적의 관리 ID 뒤에 배치할 열과 행을 적는다.
        new[]{"N-05@52","N-01@53"}, // 첫 훈련의 두 턴이다.
        new[]{"EX-02@52 N-01@62","N-01@51 EX-02@54","EX-02@52 N-01@53 N-01@63"}, // 열정관은 교란을 중심으로 사용한다.
        new[]{"EX-01@52 EX-01@63","EX-01@51 N-03@53","EX-01@53 EX-01@54 N-03@64"}, // 성운관은 밀어내기를 소개한다.
        new[]{"EX-02@51 N-01@53","N-01@51 N-01@61 N-01@54","EX-02@51 N-01@54 N-01@64","EX-06@52"}, // 카이의 네 턴 패턴을 등록한다.
    };
    public static Match NewGame(Profile p,int stage) => Create(p,stage,true,System.Guid.NewGuid().GetHashCode()); // 일반 플레이에서는 도전마다 새로운 섞기 순서를 고른다.
    public static Match Create(Profile p,int stage,bool exchange=false,int seed=42) // 해당 스테이지의 새 경기를 준비한다.
    {
        if(stage<1 || stage>Names.Length || stage>p.Unlocked || !p.ValidDeck) throw new System.InvalidOperationException("출전 조건"); // 잠긴 경기를 차단한다.
        var deck=stage==1?Hand.Starter():new System.Collections.Generic.List<Card>(System.Array.ConvertAll(p.Deck,Card.Get)); // 학습 전투는 규정 덱을 유지한다.
        var m=new Match(new Hand(deck,stage==1?42:seed,stage>1)){Stage=stage,Training=stage==1,EnemyHp=stage==1?3:stage==2?5:stage==3?6:6}; // 일반전 초기 체력을 적용한다.
        m.Mp+=m.ManaBonus;if(stage==1 || !exchange)m.Hand.Start();m.Enemies();return m; // 고정된 덱으로 계산한 효과를 적용한다.
    }
}
