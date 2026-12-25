using System; // 검증에서 발견한 중복 및 누락 항목을 표시한다.
using System.Collections.Generic; // 저장 ID와 원화 키를 같은 카드 정의에 연결한다.
using System.Linq; // 비어 있는 문자열과 카드별 수치를 확인한다.

internal static class CardCatalog // 원본 카드의 이름과 전투 수치 및 설명을 함께 관리한다.
{
    internal static readonly string[] Teams={"열정관","성운관","해류관","유산관"}; // 덱 편성, 상점, 검증에 같은 순서를 적용한다.
    internal static readonly string[] Grades={"N","R","SR","SSR"}; // 카드 등급과 상점 가중치를 같은 순서로 고정한다.
    internal static Card[] Create() // 저장 데이터와의 호환을 위해 기존 카드의 순서를 유지한다.
    {
        return new Card[] // 편성할 수 있는 소환수만 반환한다.
        {
            new Card("CARD_N_001","N-01","플레임폭스","Flame Fox","N","열정관",SummonTrait.Support,2,3,4,"불","Fire","배치 시 인접한 아군의 공격력 +1","On deploy: adjacent allies gain +1 ATK."), // 플레임폭스의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_N_002","N-02","블레이즈퍼피","Blaze Pup","N","해류관",SummonTrait.Assault,1,2,3,"불","Fire","첫 공격에 추가 피해 1","The first attack deals 1 extra damage."), // 블레이즈퍼피의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_N_005","N-05","아쿠아슬라임","Aqua Slime","N","해류관",SummonTrait.Guard,1,2,5,"물","Water","배치 시 자신의 현재·최대 체력 +1","On deploy: gain 1 HP and 1 max HP."), // 아쿠아슬라임의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_N_009","N-09","그로우래빗","Grow Rabbit","N","성운관",SummonTrait.Guard,1,2,3,"풀","Grass","행동 직전에 자신의 체력 1 회복","Restore 1 HP before each action."), // 그로우래빗의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_R_008","R-08","오션 가디언","Ocean Guardian","R","해류관",SummonTrait.Support,4,5,6,"물","Water","배치 시 인접 아군의 현재·최대 체력 +2","Adjacent allies gain 2 HP and 2 max HP."), // 오션 가디언의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("EX-01","EX-01","탄야","Tanya","N","성운관",SummonTrait.Control,2,2,1,"바람","Wind","정면 2칸 안의 적을 밀고 막히면 피해 2\n탄야 두 기를 붙이면 합체 가능","Push within 2 cells. Blocked: 2 damage.\nFuse two adjacent Tanyas."), // 탄야의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("EX-02","EX-02","페인트폭스","Feint Fox","R","열정관",SummonTrait.Control,3,3,2,"빛","Light","같은 행에서 가장 가까운 적 한 기 교란","Displace the nearest foe in this row."), // 페인트폭스의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("EX-03","EX-03","웨이브 가디언","Wave Guardian","R","해류관",SummonTrait.Guard,3,2,4,"물","Water","인접한 적의 공격을 유도하고 재생 +1","Taunt adjacent foes. Regeneration +1."), // 웨이브 가디언의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_N_003","N-03","파이어스파크","Fire Spark","N","성운관",SummonTrait.Control,2,4,3,"불","Fire","첫 행동에 인접 아군 한 기와 위치 교환","First action: swap with an adjacent ally."), // 파이어스파크의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_R_001","R-01","블레이즈 워리어","Blaze Warrior","R","유산관",SummonTrait.Assault,4,5,5,"불","Fire","첫 공격에 추가 피해 2","The first attack deals 2 extra damage."), // 블레이즈 워리어의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_SSR_001","SSR-01","인페르노 제네시스","Inferno Genesis","SSR","유산관",SummonTrait.Support,7,9,8,"불","Fire","배치 시 아군 전체의 공격력 +3","All allies gain +3 ATK on deploy."), // 인페르노 제네시스의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("EX-06","EX-06","블레이즈 에이스","Blaze Ace","SSR","열정관",SummonTrait.Control,8,8,8,"불","Fire","적 전체 교란 후 전투 종료 시\n남은 적 중 체력이 가장 낮은 한 기 제거","Displace all foes. Banish the weakest\nremaining foe after combat."), // 블레이즈 에이스의 수치와 속성, 표시 문구를 한 행으로 등록한다.
            new Card("CARD_N_007","N-07","미스트드롭","Mist Drop","N","열정관",SummonTrait.Support,1,2,4,"물","Water","안개 보호 · 인접 아군 체력 +1","Mist Guard · Adjacent allies gain 1 HP.",2), // 미스트드롭의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_R_004","R-04","플레임 위저드","Flame Wizard","R","열정관",SummonTrait.Support,3,4,4,"불","Fire","불꽃 마법 · 인접 아군 공격력 +2","Flame Magic · Adjacent allies gain 2 ATK.",1), // 플레임 위저드의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_SR_016","SR-16","라이트 아크 드래곤","Light Archdragon","SR","열정관",SummonTrait.Assault,6,8,7,"빛","Light","빛의 브레스 · 첫 공격 후 적 전체 피해 1","Light Breath · First hit deals 1 to all foes.",0), // 라이트 아크 드래곤의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_N_014","N-14","스파클윙","Sparklewing","N","성운관",SummonTrait.Support,2,3,3,"빛","Light","반짝임 · 인접 아군 공격력 +1","Sparkle · Adjacent allies gain 1 ATK.",3), // 스파클윙의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_R_010","R-10","비네스 드래곤","Vines Dragon","R","성운관",SummonTrait.Assault,5,6,5,"풀","Grass","덩굴 브레스 · 첫 공격에 피해 2 추가\n자신의 체력 1 회복","Vine Breath · First hit deals 2 extra.\nRestore 1 HP to self.",1), // 비네스 드래곤의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_SR_004","SR-04","플레임 아크 위저드","Flame Archmage","SR","성운관",SummonTrait.Assault,5,6,6,"불","Fire","대화염 마법 · 첫 공격 후\n인접한 적 최대 2기에게 피해 3","Fire Burst · After the first hit, deal 3\nto up to 2 adjacent enemies.",0), // 플레임 아크 위저드의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_N_016","N-16","프리즘베이비","Prism Baby","N","해류관",SummonTrait.Support,3,4,4,"빛","Light","무지개 빛 · 인접 아군 공격력·체력 +1","Prism Light · Adjacent allies gain\n1 ATK and 1 HP.",1), // 프리즘베이비의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_SR_001","SR-01","인페르노 팔라딘","Inferno Paladin","SR","해류관",SummonTrait.Support,5,7,6,"불","Fire","불꽃의 맹세 · 아군 전체 공격력 +2","Flame Oath · All allies gain 2 ATK.",0), // 인페르노 팔라딘의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_R_005","R-05","아쿠아 나이트","Aqua Knight","R","유산관",SummonTrait.Guard,4,4,6,"물","Water","물의 방패 · 자신의 체력 +2","Water Shield · Gain 2 HP.",2), // 아쿠아 나이트의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_R_012","R-12","플라워 드래곤","Flower Dragon","R","유산관",SummonTrait.Assault,5,5,6,"풀","Grass","꽃잎 폭풍 · 첫 공격에 피해 2 추가\n아군 전체 체력 1 회복","Petal Storm · First hit deals 2 extra.\nRestore 1 HP to all allies.",2), // 플라워 드래곤의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_SR_002","SR-02","블레이징 피닉스","Blazing Phoenix","SR","유산관",SummonTrait.Guard,6,8,5,"불","Fire","불사조의 재탄생 · 사망 시 한 번\n체력 4로 부활","Rebirth · Revive once with 4 HP.",0), // 블레이징 피닉스의 원본 수치와 입학 지급 수량를 등록한다.
            new Card("CARD_SR_013","SR-13","솔라 세인트","Solar Saint","SR","유산관",SummonTrait.Support,5,6,7,"빛","Light","태양의 축복 · 아군 전체 공격력·체력 +1","Sun Blessing · All allies gain\n1 ATK and 1 HP.",0), // 솔라 세인트의 원본 수치와 입학 지급 수량를 등록한다.
        };
    }
    internal static Card AscendedTanya() => new Card("EX-07","EX-07","탄야 (강화형)","Tanya Ascended","N","성운관",SummonTrait.Control,0,3,2,"바람","Wind","정면 3칸 안의 적을 밀고 막히면 피해 2","Push within 3 cells. Blocked: 2 damage."); // 합체 전용 카드를 판매와 편성에서 분리한다.
    internal static bool IsValid(Card[] rows) // 불완전한 데이터가 저장과 구매에 쓰이지 않도록 검사한다.
    {
        if(rows==null || rows.Length==0)return false; // 비어 있는 카드 목록을 거절한다.
        var keys=new HashSet<string>(StringComparer.Ordinal); // 대소문자를 구분하는 키 집합을 만든다.
        foreach(var c in rows) // 각 카드의 필수 정보와 두 식별자를 검증한다.
        {
            if(c==null || c.EnrollmentCopies<0 || c.EnrollmentCopies>Profile.Limit(c) || c.Cost<0 || c.Cost>10 || c.Hp<=0 || c.Attack<0)return false; // 기본 수치 범위를 확인한다.
            if(!Enum.IsDefined(typeof(SummonTrait),c.Trait) || !Teams.Contains(c.Faction) || !Grades.Contains(c.Rarity))return false; // 등록되지 않은 진영과 등급을 차단한다.
            if(new[]{c.Id,c.Art,c.Name,c.English,c.ElementKo,c.ElementEn,c.SkillKo,c.SkillEn}.Any(string.IsNullOrWhiteSpace))return false; // 한국어와 영어 표시 정보 누락을 검사한다.
            if(!keys.Add(c.Id) || (c.Art!=c.Id && !keys.Add(c.Art)))return false; // 저장 ID와 다른 원화 키 사이의 충돌도 차단한다.
        }
        return true; // 같은 카드가 두 이름을 사용하는 특수 ID도 허용한다.
    }
    internal static Dictionary<string,Card> Index(Card[] rows) // 플레이 중 전체 목록을 반복 검색하지 않도록 한다.
    {
        if(!IsValid(rows))throw new InvalidOperationException("카드 데이터의 ID, 능력치, 진영 또는 설명을 확인하세요."); // 이상이 있으면 첫 조회 시점에 보고한다.
        var byKey=new Dictionary<string,Card>(StringComparer.Ordinal); // 원화 파일 키와 저장 키를 함께 등록한다.
        foreach(var card in rows){byKey[card.Id]=card;byKey[card.Art]=card;} // 두 방식의 조회가 같은 참조를 돌려주게 한다.
        return byKey; // 저장 복원과 UI가 동일한 원본을 사용한다.
    }
}
