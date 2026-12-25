using System.Linq; // 카드 목록을 검색하고 검사한다.

public sealed class Card // 변하지 않는 카드 정의를 보관한다.
{
    public readonly string Id,Art,Name,English,Rarity,Faction; // 식별자·표시명·등급·진영을 보관한다.
    public readonly int Cost,Attack,Hp; // 전투의 기본 비용과 능력치를 기록한다.
    public Card(string id,string art,string name,string english,string rarity,string faction,int cost,int attack,int hp) // 데이터 한 행을 카드로 만든다.
    {
        Id=id; Art=art; Name=name; English=english; Rarity=rarity; Faction=faction; // 표시 정보와 데이터 키를 연결한다.
        Cost=cost; Attack=attack; Hp=hp; // 기본 수치를 저장한다.
    }
    public static readonly Card[] All={ // 기획서의 시험 덱을 구성할 여덟 종류를 정의한다.
        new Card("CARD_N_001","N-01","플레임폭스","Flame Fox","N","열정관",2,3,4), // 플레임폭스의 기초 수치를 등록한다.
        new Card("CARD_N_002","N-02","블레이즈퍼피","Blaze Pup","N","해류관",1,2,3), // 블레이즈퍼피의 기초 수치를 등록한다.
        new Card("CARD_N_005","N-05","아쿠아슬라임","Aqua Slime","N","해류관",1,2,5), // 아쿠아슬라임의 기초 수치를 등록한다.
        new Card("CARD_N_009","N-09","그로우래빗","Grow Rabbit","N","성운관",1,2,3), // 그로우래빗의 기초 수치를 등록한다.
        new Card("CARD_R_008","R-08","오션 가디언","Ocean Guardian","R","해류관",4,5,6), // 오션 가디언의 기초 수치를 등록한다.
        new Card("EX-01","EX-01","탄야","Tanya","N","성운관",2,2,1), // 탄야의 기초 수치를 등록한다.
        new Card("EX-02","EX-02","페인트폭스","Feint Fox","R","열정관",3,3,2), // 페인트폭스의 기초 수치를 등록한다.
        new Card("EX-03","EX-03","웨이브 가디언","Wave Guardian","R","해류관",3,2,4), // 웨이브 가디언의 기초 수치를 등록한다.
        new Card("CARD_N_003","N-03","파이어스파크","Fire Spark","N","성운관",2,4,3), // 파이어스파크의 기초 수치를 등록한다.
        new Card("CARD_R_001","R-01","블레이즈 워리어","Blaze Warrior","R","유산관",4,5,5), // 블레이즈 워리어의 기초 수치를 등록한다.
        new Card("CARD_SSR_001","SSR-01","인페르노 제네시스","Inferno Genesis","SSR","유산관",7,9,8), // 인페르노 제네시스의 기초 수치를 등록한다.
        new Card("EX-06","EX-06","블레이즈 에이스","Blaze Ace","SSR","열정관",8,8,8), // 블레이즈 에이스의 기초 수치를 등록한다.
    };
    public static Card Get(string key) => All.First(c=>c.Art==key || c.Id==key); // 관리 번호와 게임 ID를 모두 지원한다.
    public static bool Valid(Card[] list) => list.Select(c=>c.Id).Distinct().Count()==list.Length && list.All(c=>c.Cost>=0 && c.Hp>0 && c.Attack>=0 && !string.IsNullOrEmpty(c.Faction)); // 중복 카드와 잘못된 수치를 차단한다.
}
