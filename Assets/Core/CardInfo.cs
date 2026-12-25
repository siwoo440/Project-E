public static class CardInfo // 실제로 발동하는 능력을 전장과 덱 편성에 동일하게 표시한다.
{
    public static string Element(Card c,bool en) // 소속 진영과 별개인 소환수 속성을 읽는다.
    {
        switch(c.Art) // 기본 카드와 특수 카드의 속성을 구분한다.
        {
            case "EX-01":case "EX-07":return en?"Wind":"바람"; // 탄야와 강화형은 같은 속성을 쓴다.
            case "EX-02":return en?"Light":"빛"; // 페인트폭스의 속성을 표시한다.
            case "EX-03":case "N-05":case "R-08":return en?"Water":"물"; // 수호자와 슬라임을 구분한다.
            case "N-09":return en?"Grass":"풀"; // 그로우래빗의 속성을 표시한다.
            default:return en?"Fire":"불"; // 불꽃 계열 소환수이다.
        }
    }
    public static string Skill(Card c,bool en) // 스킬의 실제 범위와 발동 조건을 두 언어로 설명한다.
    {
        switch(c.Art) // 카드별 배치 판정과 공격 순서에 맞춘다.
        {
            case "N-01":return en?"On deploy: adjacent allies gain +1 ATK.":"배치 시 인접한 아군의 공격력 +1"; // 플레임폭스의 함성이다.
            case "N-02":return en?"The first attack deals 1 extra damage.":"첫 공격에 추가 피해 1"; // 블레이즈퍼피의 공격이다.
            case "N-03":return en?"First action: swap with an adjacent ally.":"첫 행동에 인접 아군 한 기와 위치 교환"; // 파이어스파크의 이동이다.
            case "N-05":return en?"On deploy: gain 1 HP and 1 max HP.":"배치 시 자신의 현재·최대 체력 +1"; // 아쿠아슬라임의 보호다.
            case "N-09":return en?"Restore 1 HP before each action.":"행동 직전에 자신의 체력 1 회복"; // 그로우래빗의 회복이다.
            case "R-01":return en?"The first attack deals 2 extra damage.":"첫 공격에 추가 피해 2"; // 블레이즈 워리어의 일격이다.
            case "R-08":return en?"Adjacent allies gain 2 HP and 2 max HP.":"배치 시 인접 아군의 현재·최대 체력 +2"; // 오션 가디언의 보호다.
            case "SSR-01":return en?"All allies gain +3 ATK on deploy.":"배치 시 아군 전체의 공격력 +3"; // 인페르노 제네시스의 강화다.
            case "EX-01":return en?"Push within 2 cells. Blocked: 2 damage.\nFuse two adjacent Tanyas.":"정면 2칸 안의 적을 밀고 막히면 피해 2\n탄야 두 기를 붙이면 합체 가능"; // 탄야의 사거리와 조건을 안내한다.
            case "EX-02":return en?"Displace the nearest foe in this row.":"같은 행에서 가장 가까운 적 한 기 교란"; // 페인트폭스가 위치를 바꾼다.
            case "EX-03":return en?"Taunt adjacent foes. Regeneration +1.":"인접한 적의 공격을 유도하고 재생 +1"; // 웨이브 가디언의 역할을 안내한다.
            case "EX-06":return en?"Displace all foes. Banish the weakest\nremaining foe after combat.":"적 전체 교란 후 전투 종료 시\n남은 적 중 체력이 가장 낮은 한 기 제거"; // 블레이즈 에이스의 두 효과다.
            case "EX-07":return en?"Push within 3 cells. Blocked: 2 damage.":"정면 3칸 안의 적을 밀고 막히면 피해 2"; // 강화형의 늘어난 사거리다.
            default:return ""; // 설명이 빠진 경우 데이터 검증으로 찾는다.
        }
    }
}
