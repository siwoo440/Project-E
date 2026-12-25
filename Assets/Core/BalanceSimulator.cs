using System; // 시드가 같은 자동 경기를 구성한다.
using System.Collections.Generic; // 한 경기씩 순차적으로 결과를 전달한다.
using System.Linq; // 카드 우선순위와 통계를 계산한다.
using System.IO; // 호출자가 선택한 출력에 결과를 기록한다.
using System.Globalization; // 실행 환경과 무관한 CSV 숫자 형식을 지정한다.

public sealed class BalanceRun // 같은 덱과 시드로 재현할 수 있는 한 경기의 요약이다.
{
    public readonly bool Expanded; // 기본 덱과 신규 소환수 혼합 덱을 구별한다.
    public readonly int Stage,Seed,Policy,Turns,Result,AllyHp,EnemyHp,Awakening,Stalls,Placements; // 승패와 진영별 잔여 체력 및 특수 상황을 기록한다.
    internal BalanceRun(Match match,bool expanded,int seed,int policy,int stalls,int placements) // 최종 상태만 보관해 반복 실행의 메모리 사용을 줄인다.
    {
        Expanded=expanded;Stage=match.Stage;Seed=seed;Policy=policy; // 재현 조건을 실제 저장 대신 기록한다.
        Turns=match.Turn;Result=match.Result;AllyHp=match.AllyHp;EnemyHp=match.EnemyHp; // 최종 판정을 다시 계산하지 않고 그대로 가져온다.
        Awakening=match.Transition;Stalls=stalls;Placements=placements; // 카이의 첫 각성 턴과 교착, 카드 사용량을 남긴다.
    }
    public string Csv() => string.Format(CultureInfo.InvariantCulture,"{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}",Stage,Expanded?"mixed":"starter",Seed,Policy,Result,Turns,AllyHp,EnemyHp,Awakening,Stalls,Placements); // 각 실행의 재현 조건과 결과를 한 행에 담는다.
}
public sealed class BalanceSummary // 동일한 경기와 덱 조합을 한 줄로 모은다.
{
    public readonly int Stage,Games,Wins,Draws,Losses,Awakened,Stalls; // 전체 경기 수와 승패 및 특수 사건을 구별한다.
    public readonly bool Expanded; // 두 편성을 혼합한 통계를 만들지 않는다.
    public readonly double MeanTurns,MeanHp,WinRate; // 승패에 관계없이 평균 지표를 구한다.
    internal BalanceSummary(BalanceRun[] rows) // 하나 이상의 결과를 받은 묶음만 사용한다.
    {
        Stage=rows[0].Stage;Expanded=rows[0].Expanded;Games=rows.Length; // 단계와 덱을 확인한다.
        Wins=rows.Count(r=>r.Result>0);Draws=rows.Count(r=>r.Result==0);Losses=Games-Wins-Draws; // 무승부를 승리나 패배에 넣지 않는다.
        MeanTurns=rows.Average(r=>r.Turns);MeanHp=rows.Average(r=>r.AllyHp);WinRate=100.0*Wins/Games; // 총 경기 수를 분모로 유지한다.
        Awakened=rows.Count(r=>r.Awakening>0);Stalls=rows.Sum(r=>r.Stalls); // 각성한 경기 수와 정지된 턴 수를 분리해 센다.
    }
}
public static class BalanceSimulator // 실제 승패와 비용 규칙을 사용하는 독립 시뮬레이터다.
{
    public const int Policies=3; // 저비용, 공격력, 비용 대비 능력치의 세 전술을 실행한다.
    public static Profile TestDeck(bool expanded) => expanded?Profile.MixedReviewDeck():new Profile{Unlocked=4}; // 보유량 검사를 마친 15종 혼합 덱과 규정 덱을 구분한다.
    static int Rank(Card c,int policy) => policy==0?c.Cost:policy==1?-c.Attack:-(c.Attack+c.Hp)*100/Math.Max(1,c.Cost); // 같은 점수에서는 원래 손패의 순서를 유지한다.
    public static BalanceRun Play(int stage,bool expanded,int seed,int policy) // 특정 한 경기만 다시 실행할 수도 있다.
    {
        if(stage<2 || stage>4 || policy<0 || policy>=Policies)throw new ArgumentOutOfRangeException(); // 고정 덱을 사용하는 학습 경기와 없는 전술을 제외한다.
        var m=Match.Create(TestDeck(expanded),stage,true,seed); // 자동 교환 처리 전에 실제 5장과 드로우 순서를 고정한다.
        if(!m.Hand.Start())throw new InvalidOperationException("첫 손패 유지 실패"); // 모든 덱에 동일하게 교환 없는 전술을 사용한다.
        var order=new Random(unchecked(seed^0x2D1786));int stalls=0,placements=0; // 카드 섞기와 별도로 배치 순서 난수를 준비한다.
        while(!m.Finished) // 조건에 따라 마지막 정산까지 진행한다.
        {
            int turn=m.Turn;var rows=Enumerable.Range(1,4).OrderBy(r=>order.Next()).ToArray(); // 덱이 달라도 같은 시드는 같은 행 순서를 쓴다.
            foreach(int cell in Enumerable.Range(1,3).SelectMany(col=>rows.Select(row=>Board.Cell(4-col,row)))) // 3열부터 1열까지 한 칸에 한 장씩 놓는다.
            {
                var card=m.Hand.Held.Where(c=>c.Cost<=m.Mp).OrderBy(c=>Rank(c,policy)).FirstOrDefault(); // 마나 안에서 우선순위가 높은 카드를 선택한다.
                if(card==null)break; // 더 낼 수 없으면 배치를 확정한다.
                if(!m.Place(m.Hand.Held.IndexOf(card),cell))throw new InvalidOperationException("실험 배치 오류"); // 비용과 배치는 실제 게임 코드를 통과해야 한다.
                placements++; // 유효한 명령만 센다.
            }
            m.Confirm();int actions=0; // 전투를 한 번만 확정한다.
            while(m.Fight.Act())if(++actions>30*Board.Count)throw new InvalidOperationException("행동 한도 초과"); // 정지 조건이 깨지면 즉시 알린다.
            if(m.Fight.Idle>=3 || m.Fight.Cycles>=30)stalls++; // 양쪽이 살아남은 채 멈추는 사례를 구분한다.
            m.Settle();if(m.Finished)break; // 최종 결과 이후에는 정산을 반복하지 않는다.
            m.Next();if(m.Turn!=turn+1 || m.Turn>20)throw new InvalidOperationException("턴 전환 오류"); // 다음 준비 단계로 넘어갔는지 확인한다.
        }
        return new BalanceRun(m,expanded,seed,policy,stalls,placements); // 재화를 정산하거나 저장 파일을 만들지 않는다.
    }
    public static IEnumerable<BalanceRun> Run(int seeds,int firstSeed=42) // 단계와 편성에 동일한 시드 구간을 배정한다.
    {
        if(seeds<1 || seeds>1000)throw new ArgumentOutOfRangeException("seeds"); // 의도하지 않은 무한 작업을 방지한다.
        for(int stage=2;stage<=4;stage++) // 두 일반전과 카이전에 같은 조건을 적용한다.
        for(int i=0;i<seeds;i++) // 연속 시드의 각 첫 손패를 기록한다.
        for(int policy=0;policy<Policies;policy++) // 배치 기준을 한 가지씩 바꾼다.
        for(int deck=0;deck<2;deck++)yield return Play(stage,deck==1,unchecked(firstSeed+i),policy); // 각 조건에서 기본과 혼합 덱을 번갈아 측정한다.
    }
    public static BalanceSummary[] Summarize(IEnumerable<BalanceRun> rows) => rows.GroupBy(r=>r.Stage*2+(r.Expanded?1:0)).OrderBy(g=>g.Key).Select(g=>new BalanceSummary(g.ToArray())).ToArray(); // 단계별로 기본 덱을 먼저 표시한다.
    public static void WriteCsv(TextWriter output,IEnumerable<BalanceRun> runs) // 한번 계산한 경기를 표로 보관한다.
    {
        output.WriteLine("stage,deck,seed,policy,result,turns,ally_hp,enemy_hp,awakened_turn,stalled_turns,placements"); // 열 제목을 고정해 빌드별 비교를 돕는다.
        foreach(var row in runs)output.WriteLine(row.Csv()); // 요청한 결과만 출력한다.
    }
}
