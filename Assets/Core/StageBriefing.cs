using System.Linq; // 스테이지에서 등장하는 소환수를 중복 없이 찾는다.
public sealed partial class Match // 실제 경기의 적 편성과 보상 규칙에서 상세 정보를 읽는다.
{
    public sealed class Briefing // 한 경기의 입장 전 표시값을 한 번만 계산한다.
    {
        public readonly int EnemyHealth,FirstGold,ReplayGold,FirstSeals,ReplaySeals; // 상대 체력과 첫 승리 및 재승 보상을 구별한다.
        public readonly Card[] Opponents; // 해당 경기에서 등장 가능한 소환수 종류를 순서대로 보관한다.
        public readonly Card[][] Lineup; // 1턴부터 한 주기 동안의 실제 소환 순서를 같은 카드의 중복까지 포함해 기록한다.
        public readonly int[] Appearances; // 상대 종류별 한 주기 출현 횟수를 Opponents와 같은 순서로 보관한다.
        public readonly int Total; // 플레이어의 덱 장수와 별개로 한 주기의 소환 횟수만 집계한다.
        public readonly Card FirstCard; // 최초 승리 시 받을 지정 카드가 있는 경우에만 표시한다.
        public Briefing(int stage) // 플레이어 기록과 분리한 임시 프로필로 보상을 계산한다.
        {
            var sample=new Profile{Unlocked=stage}; // 이번 경기가 아직 미완료인 시험 데이터를 만든다.
            var battle=Create(sample,stage); // 임시 경기의 첫 턴에 실제 마나와 배치 규칙을 적용한다.
            EnemyHealth=battle.EnemyHp; // 실제 매치의 상대 시작 체력을 사용한다.
            Lineup=new Card[Patterns[stage-1].Length][]; // 스테이지별 반복 길이만 읽고 카드 해석은 실제 소환 처리에 맡긴다.
            for(int i=0;i<Lineup.Length;i++) // 매 턴 플레이어의 배치 전 공개되는 적을 확인한다.
            {
                if(i>0) // 첫 턴은 경기 생성 시 이미 공개한 편성을 그대로 사용한다.
                {
                    battle.Plans.Clear(); // 이전 턴의 적이 새 턴의 배치를 막지 않게 한다.
                    battle.Turn=i+1; // 해당 턴의 마나 상한과 편성 순번을 맞춘다.
                    battle.Enemies(); // 실제 전투와 같은 비용과 배치 가능 판정을 거친다.
                }
                Lineup[i]=battle.Plans.Where(unit=>unit.Enemy).Select(unit=>unit.Card).ToArray(); // 적의 소환 순서를 유지하고 같은 카드도 각각 한 번씩 기록한다.
            }
            var groups=Lineup.SelectMany(row=>row).GroupBy(card=>card).ToArray(); // 첫 등장 순으로 카드 종류를 묶는다.
            Opponents=groups.Select(group=>group.Key).ToArray(); // 기존 상대 편성 목록의 순서와 원본 참조를 유지한다.
            Appearances=groups.Select(group=>group.Count()).ToArray(); // 한 턴에서 두 번 소환된 경우도 빠뜨리지 않는다.
            Total=Appearances.Sum(); // 한 주기 전체의 실제 소환 횟수를 계산한다.
            int before=sample.Cards.Length; // 지정 카드 지급 여부를 구분한다.
            FirstGold=sample.Award("preview-first",1,stage);FirstSeals=sample.Seals; // 첫 승리와 같은 계산 함수를 적용한다.
            if(sample.Cards.Length>before)FirstCard=Card.Get(sample.Cards.Last()); // 이번 경기에 지정된 보상 카드를 찾는다.
            ReplayGold=sample.Award("preview-again",1,stage);ReplaySeals=sample.Seals-FirstSeals; // 재승 계산에 첫 승리 보상을 다시 더하지 않는다.
        }
    }
    static class Briefings // 경기 상세 패널을 열 때만 미리보기를 준비한다.
    {
        internal static readonly Briefing[] List=Enumerable.Range(1,Names.Length).Select(stage=>new Briefing(stage)).ToArray(); // 프레임마다 전투와 임시 프로필을 만들지 않는다.
    }
    public static Briefing Describe(int stage) => Briefings.List[stage-1]; // 선택한 경기의 상세 정보를 반환한다.
}
