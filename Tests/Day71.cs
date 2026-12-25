using System.Linq; // 주기별 소환 순서와 종류별 등장 수를 실제 전투와 대조한다.

public static partial class Check // 경기 선택에서 상대의 반복 편성을 정확하게 보여 주는지 검사한다.
{
    static void Day71() // 실전의 준비 단계부터 반복 편성과 카이 각성까지 검증한다.
    {
        var periods=new[]{2,3,3,4}; // 네 경기의 반복 턴 수를 고정한다.
        var order=new[]{"N-05 N-01","EX-02 N-01","EX-01 N-14 N-03 R-10","EX-02 N-01 EX-06"}; // 기존 상대 편성에서 먼저 등장하는 종류의 순서를 보존한다.
        var counts=new[]{new[]{1,1},new[]{3,4},new[]{3,1,2,1},new[]{3,4,1}}; // 중복 소환을 포함해 각 카드가 한 주기에 등장하는 횟수를 기록한다.
        for(int stage=1;stage<=periods.Length;stage++) // 고정 덱 수업과 두 일반전 및 보스전을 검사한다.
        {
            int index=stage-1;var info=Match.Describe(stage); // 경기 선택 화면과 같은 캐시에서 표시할 자료를 읽는다.
            Expect(info.Lineup.Length==periods[index] && string.Join(" ",info.Opponents.Select(c=>c.Art))==order[index],"상대 반복 주기와 첫 등장 순서 "+stage); // 중복이나 정렬로 기존 목록이 달라지면 실패한다.
            Expect(info.Appearances.SequenceEqual(counts[index]) && info.Total==counts[index].Sum(),"상대 종류별 횟수와 한 주기 합계 "+stage); // 플레이어 덱의 20장을 상대 소환 수로 사용하지 않는다.
            var profile=new Profile{Unlocked=4};var match=Match.Create(profile,stage); // 미리보기와 별개로 실제 전투를 한 번 연다.
            Expect(match.EnemyHp==info.EnemyHealth && match.Deck.Length==20,"경기 초기 체력과 플레이어 덱 분리 "+stage); // 적의 한 주기와 아군의 전체 편성을 혼동하지 않는다.
            match.AllyHp=100; // 검사용 소환사만 오래 버티게 해 20턴까지 모든 실제 준비 단계를 거친다.
            for(int turn=1;turn<=20;turn++) // 최대 마나 도달 전후의 모든 반복과 마지막 턴까지 대조한다.
            {
                var row=info.Lineup[(turn-1)%periods[index]]; // 첫 턴을 배열의 첫 번째 항목과 대응시킨다.
                var actual=match.Plans.Where(u=>u.Enemy).ToArray(); // 공개된 실제 적을 배치 순서대로 읽는다.
                Expect(match.Turn==turn && row.SequenceEqual(actual.Select(u=>u.Card)),"실제 적 소환 순서 "+stage+"경기 "+turn+"턴"); // 한 턴의 같은 카드 두 장도 서로 구별한다.
                Expect(row.Sum(c=>c.Cost)<=match.MaxMp,"턴별 상대 마나 한도 "+stage+"경기 "+turn+"턴"); // 다음 턴의 마나를 미리 사용하지 않는다.
                bool awake=stage==4 && turn>periods[index]; // 카이는 두 번째 주기에 들어갈 때만 각성하도록 준비한다.
                Expect(match.Enraged==awake && actual.All(u=>u.Attack==u.Card.Attack+(awake && Board.X(u.Cell)==5?1:0)),"각성 전열과 원본 카드 분리 "+stage+"경기 "+turn+"턴"); // 각성은 전열의 공격력만 올리고 원본과 배치를 유지한다.
                if(turn==20)break; // 마지막 턴에는 새로운 배치가 없으므로 검사를 마친다.
                if(stage==4 && turn==periods[index])match.EnemyHp=3; // 첫 주기 마지막에 각성 조건을 만족시켜 다음 준비 단계로 넘긴다.
                match.Confirm();match.Next(); // 아군은 배치하지 않고 기존 정산과 다음 턴의 소환 처리를 그대로 호출한다.
            }
            Expect(profile.Settled.Length==0 && profile.Gold==0 && profile.Seals==0,"편성 조회 중 지급 없음 "+stage); // 화면을 열거나 턴을 넘긴 것만으로 상대 보상이 지급되지 않는다.
        }
    }
}
