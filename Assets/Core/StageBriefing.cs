using System.Linq; // 스테이지에서 등장하는 소환수를 중복 없이 찾는다.
public sealed partial class Match // 실제 경기의 적 편성과 보상 규칙에서 상세 정보를 읽는다.
{
    public sealed class Briefing // 한 경기의 입장 전 표시값을 한 번만 계산한다.
    {
        public readonly int EnemyHealth,FirstGold,ReplayGold,FirstSeals,ReplaySeals; // 상대 체력과 첫 승리 및 재승 보상을 구별한다.
        public readonly Card[] Opponents; // 해당 경기에서 등장 가능한 소환수 종류를 순서대로 보관한다.
        public readonly Card FirstCard; // 최초 승리 시 받을 지정 카드가 있는 경우에만 표시한다.
        public Briefing(int stage) // 플레이어 기록과 분리한 임시 프로필로 보상을 계산한다.
        {
            var sample=new Profile{Unlocked=stage}; // 이번 경기가 아직 미완료인 시험 데이터를 만든다.
            EnemyHealth=Create(sample,stage).EnemyHp; // 실제 매치의 상대 시작 체력을 사용한다.
            Opponents=Patterns[stage-1].SelectMany(row=>row.Split(' ')).Select(entry=>entry.Split('@')[0]).Distinct().Select(Card.Get).ToArray(); // 모든 턴의 편성에서 고유한 적 종류를 모은다.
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
