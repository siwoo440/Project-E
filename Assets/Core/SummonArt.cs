public sealed class SummonArt // 전투 수치와 무관하게 기획서의 관리 번호로 두 원화를 연결한다.
{
    public readonly string Key,Ko,En,Element; // 같은 이름인 소환수는 관리 번호로 구별한다.
    public readonly Card Playable; // 미채택 후보를 편성이나 상점에 등록하지 않는다.
    SummonArt(string key,string ko,string en,string element="") // 문서와 실제 게임의 이름을 함께 관리한다.
    {
        Key=key; // 같은 이름으로 카드와 투명 소환 이미지를 찾는다.
        Card.TryGet(key,out var card);Playable=card; // 등록된 카드만 현재 전투에서 쓸 수 있다.
        Element=card?.ElementEn??element; // 편성 카드에는 게임 속성을 쓰고 원화 후보는 명시된 속성만 표시한다.
        Ko=card?.Name??ko;En=card?.English??en; // 정식 카드 이름에는 기존 번역을 그대로 쓴다.
    }
    public static readonly string[] Groups={"N","R","SR","SSR","EX"}; // 추가 후보와 특수 형태는 별도 탭에 둔다.
    public static readonly SummonArt[] All={ // 원화 순서와 문서의 관리 번호를 맞춘다.
        new SummonArt("N-01","플레임폭스","Flame Fox"), // 플레임폭스의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-02","블레이즈퍼피","Blaze Puppy"), // 블레이즈퍼피의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-03","파이어스파크","Fire Spark"), // 파이어스파크의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-04","인페르킷","Inferkit","Fire"), // 인페르킷의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-05","아쿠아슬라임","Aqua Slime"), // 아쿠아슬라임의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-06","버블핑","Bubble Ping","Water"), // 버블핑의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-07","미스트드롭","Mist Drop"), // 미스트드롭의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-08","웨이브퍼피","Wave Puppy","Water"), // 웨이브퍼피의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-09","그로우래빗","Grow Rabbit"), // 그로우래빗의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-10","리프스프라우트","Leaf Sprout","Grass"), // 리프스프라우트의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-11","플라워킷","Flower Kit","Grass"), // 플라워킷의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-12","그린캣","Green Cat","Grass"), // 그린캣의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-13","루미비","Lumi Bee","Light"), // 루미비의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-14","스파클윙","Spark Wing"), // 스파클윙의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-15","글로우펫","Glow Pet","Light"), // 글로우펫의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-16","프리즘베이비","Prism Baby"), // 프리즘베이비의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-17","섀도우킷","Shadow Kit","Dark"), // 섀도우킷의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-18","나이트퍼프","Night Puff","Dark"), // 나이트퍼프의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-19","문라이트래빗","Moonlight Rabbit","Dark"), // 문라이트래빗의 카드와 소환 이미지를 연결한다.
        new SummonArt("N-20","다크위스프","Dark Wisp","Dark"), // 다크위스프의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-01","블레이즈 워리어","Blaze Warrior"), // 블레이즈 워리어의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-02","인페르노 드래곤","Inferno Dragon","Fire"), // 인페르노 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-03","볼케이노 골렘","Volcano Golem","Fire"), // 볼케이노 골렘의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-04","플레임 위저드","Flame Wizard"), // 플레임 위저드의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-05","아쿠아 나이트","Aqua Knight"), // 아쿠아 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-06","타이달 드래곤","Tidal Dragon","Water"), // 타이달 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-07","미스트 위저드","Mist Wizard","Water"), // 미스트 위저드의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-08","오션 가디언","Ocean Guardian"), // 오션 가디언의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-09","포레스트 나이트","Forest Knight","Grass"), // 포레스트 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-10","비네스 드래곤","Vines Dragon"), // 비네스 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-11","가이아 나이트","Gaia Knight","Grass"), // 가이아 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-12","플라워 드래곤","Flower Dragon"), // 플라워 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-13","솔라 팔라딘","Solar Paladin","Light"), // 솔라 팔라딘의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-14","프리즘 엔젤","Prism Angel","Light"), // 프리즘 엔젤의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-15","라이트 위저드","Light Wizard","Light"), // 라이트 위저드의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-16","글로리 나이트","Glory Knight","Light"), // 글로리 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-17","섀도우 어쌔신","Shadow Assassin","Dark"), // 섀도우 어쌔신의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-18","이클립스 나이트","Eclipse Knight","Dark"), // 이클립스 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-19","다크 위저드","Dark Wizard","Dark"), // 다크 위저드의 카드와 소환 이미지를 연결한다.
        new SummonArt("R-20","나이트 블레이드","Night Blade","Dark"), // 나이트 블레이드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-01","인페르노 팔라딘","Inferno Paladin"), // 인페르노 팔라딘의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-02","블레이징 피닉스","Blazing Phoenix"), // 블레이징 피닉스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-03","볼케이노 타이탄","Volcano Titan","Fire"), // 볼케이노 타이탄의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-04","플레임 아크 위저드","Flame Archwizard"), // 플레임 아크 위저드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-05","타이달 로드","Tidal Lord","Water"), // 타이달 로드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-06","오션 드래곤","Ocean Dragon","Water"), // 오션 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-07","크리스탈 가디언","Crystal Guardian","Water"), // 크리스탈 가디언의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-08","아쿠아 엠프레스","Aqua Empress","Water"), // 아쿠아 엠프레스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-09","가이아 로드","Gaia Lord","Grass"), // 가이아 로드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-10","플라워 드래곤","Flower Dragon","Grass"), // 플라워 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-11","비네스 가디언","Vines Guardian","Grass"), // 비네스 가디언의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-12","그린 아크 드래곤","Green Archdragon","Grass"), // 그린 아크 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-13","솔라 세인트","Solar Saint"), // 솔라 세인트의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-14","루미나 엔젤","Lumina Angel","Light"), // 루미나 엔젤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-15","프리즘 홀리 나이트","Prism Holy Knight","Light"), // 프리즘 홀리 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-16","라이트 아크 드래곤","Light Archdragon"), // 라이트 아크 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-17","섀도우 오버로드","Shadow Overlord","Dark"), // 섀도우 오버로드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-18","이클립스 드래곤","Eclipse Dragon","Dark"), // 이클립스 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-19","다크 아크 위저드","Dark Archwizard","Dark"), // 다크 아크 위저드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SR-20","나이트 블레이드 마스터","Night Blade Master","Dark"), // 나이트 블레이드 마스터의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-01","인페르노 제네시스","Inferno Genesis"), // 인페르노 제네시스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-02","블레이징 엠퍼러","Blazing Emperor","Fire"), // 블레이징 엠퍼러의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-03","볼케이노 이터니티","Volcano Eternity","Fire"), // 볼케이노 이터니티의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-04","프라임 플레임 드래곤","Prime Flame Dragon","Fire"), // 프라임 플레임 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-05","오션 이터니티","Ocean Eternity","Water"), // 오션 이터니티의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-06","타이달 엠프레스","Tidal Empress","Water"), // 타이달 엠프레스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-07","크리스탈 오션 로드","Crystal Ocean Lord","Water"), // 크리스탈 오션 로드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-08","아쿠아 제네시스","Aqua Genesis","Water"), // 아쿠아 제네시스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-09","가이아 이터니티","Gaia Eternity","Grass"), // 가이아 이터니티의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-10","블루밍 드래곤","Blooming Dragon","Grass"), // 블루밍 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-11","월드 트리 가디언","World Tree Guardian","Grass"), // 월드 트리 가디언의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-12","가이아 제네시스","Gaia Genesis","Grass"), // 가이아 제네시스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-13","루미나 제네시스","Lumina Genesis","Light"), // 루미나 제네시스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-14","솔라 엠퍼러","Solar Emperor","Light"), // 솔라 엠퍼러의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-15","프리즘 세인트","Prism Saint","Light"), // 프리즘 세인트의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-16","루미나 드래곤","Lumina Dragon","Light"), // 루미나 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-17","섀도우 오버로드","Shadow Overlord","Dark"), // 섀도우 오버로드의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-18","이클립스 드래곤","Eclipse Dragon","Dark"), // 이클립스 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-19","다크니스 제네시스","Darkness Genesis","Dark"), // 다크니스 제네시스의 카드와 소환 이미지를 연결한다.
        new SummonArt("SSR-20","이터널 나이트","Eternal Knight","Dark"), // 이터널 나이트의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-01","탄야","Tanya"), // 탄야의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-02","페인트폭스","Paint Fox"), // 페인트폭스의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-03","웨이브 가디언","Wave Guardian"), // 웨이브 가디언의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-04","코치 벤","Coach Ben","Light"), // 별 문양과 아군 전체의 공격력을 높이는 응원 효과를 빛으로 표현한다.
        new SummonArt("EX-05","블레이즈 서포터","Blaze Supporter","Fire"), // 지팡이의 불꽃과 아군에게 힘을 넘기는 효과를 불로 표현한다.
        new SummonArt("EX-06","블레이즈 에이스","Blaze Ace"), // 블레이즈 에이스의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-07","탄야 (강화형)","Tanya (Ascended)","Wind"), // 탄야 (강화형)의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-08","웨이브 로드","Wave Lord","Water"), // 웨이브 가디언 두 기가 합체해 물 속성과 재생 능력을 이어받는다.
        new SummonArt("EX-09","링크업 블레이즈 에이스","Link-Up Blaze Ace","Fire"), // 블레이즈 서포터와 블레이즈 에이스가 합체해 불 속성을 이어받는다.
        new SummonArt("EX-10","아크 드래곤","Arc Dragon","Light"), // 아크 드래곤의 카드와 소환 이미지를 연결한다.
        new SummonArt("EX-11","스파크 위스프","Spark Wisp","Lightning"), // 번개 정령의 빠른 공격과 방전 연출을 번개로 표현한다.
        new SummonArt("EX-12","쉐도우 나이트","Shadow Knight","Dark"), // 쉐도우 나이트의 카드와 소환 이미지를 연결한다.
    };
}
