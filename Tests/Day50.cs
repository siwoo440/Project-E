using System; // 반복 측정의 시드 수와 출력 선택을 읽는다.
using System.IO; // 사용자가 지정한 새 CSV와 메모리 출력을 구별한다.
using System.Linq; // 두 편성의 실험 조건을 비교한다.
using System.Globalization; // 콘솔 수치에 일정한 소수점을 사용한다.
public static partial class Check // 같은 입력과 덱으로 독립 실행을 재현한다.
{
    static void Day50() // 덱과 시드 경계 및 CSV 형식을 확인한다.
    {
        var initial=new Profile();var regular=BalanceSimulator.TestDeck(false);var mixed=BalanceSimulator.TestDeck(true); // 사용자 진행을 읽지 않고 비교 대상을 준비한다.
        Expect(regular.ValidDeck && initial.Deck.SequenceEqual(regular.Deck) && mixed.ValidDeck && mixed.Deck.Distinct().Count()==15 && mixed.TraitCount(SummonTrait.Control)==2 && mixed.Tier(SummonTrait.Assault)==2,"기본 덱과 15종 혼합 덱"); // 두 가지 유효 덱만 허용한다.
        Expect(initial.Cards.Length==32 && initial.Cards.Distinct().Count()==15 && Card.All.All(c=>initial.Owned(c)<=Profile.Limit(c)) && !initial.Cards.Any(id=>Card.Get(id).Rarity=="SR"),"입학 보유 한도와 미보유 5종"); // 등급을 바꾸지 않고 초기 제공 목록만 검증한다.
        int dodges=0; // 첫 공격에서 회피와 명중을 모두 확인한다.
        for(int seed=42;seed<142;seed++) // 전투마다 다른 난수의 첫 번째 판정을 비교한다.
        {
            var fightUnits=new[]{new Unit(Card.Get("N-01"),2),new Unit(Card.Get("N-05"),3,true){Evade=true}}; // 회피 특성을 지닌 적을 공격한다.
            var hint=FirstAction.Predict(fightUnits,0,false,false,seed);var combat=new Combat(fightUnits,false,seed);combat.Act(); // 동일한 시드로 예고와 실제 공격을 재현한다.
            Expect(hint.Damage==combat.Loss && hint.Target==combat.Victim,"회피 예고와 실제 대상");if(combat.Loss==0)dodges++; // 회피 여부까지 일치해야 한다.
        }
        Expect(dodges>0 && dodges<100,"명중과 회피 모두 발생"); // 항상 동일한 첫 난수로 회피하지 못하는 회귀를 막는다.
        var legacy=new Profile{Gold=375,Seals=2,Cards=Hand.Starter().Select(c=>c.Id).ToArray()};legacy.SwitchDeck(1);legacy.Change(Card.Get("N-01"),-1);legacy.SwitchDeck(2); // 진행과 슬롯에 서로 다른 초안을 보존한다.
        var priorDeck=legacy.Deck.ToArray();legacy.CompleteCollection();legacy.CompleteCollection(); // 여러 번 복원해도 신규 지급은 한 번이다.
        Expect(legacy.Cards.Length==32 && legacy.ActiveSlot==2 && legacy.Gold==375 && legacy.Seals==2 && legacy.Deck.SequenceEqual(priorDeck) && legacy.ValidSlots(),"기존 프로필 초안 보존"); // 추가 카드가 기존 덱에 들어가면 안 된다.
        var previous=Hand.Starter().Concat(Card.All.Where(c=>c.EnrollmentGift || c.Rarity=="SR")).Select(c=>c.Id).ToArray();legacy.Cards=previous.ToArray();legacy.CompleteCollection(); // 49일차에 이미 받은 모든 카드를 복원한다.
        Expect(legacy.Cards.SequenceEqual(previous),"기지급 고등급 카드 유지"); // 이미 가진 다섯 종류를 제거하거나 환산하지 않는다.
        var one=BalanceSimulator.Play(4,true,49,2);var two=BalanceSimulator.Play(4,true,49,2); // 똑같은 조건으로 두 번 시뮬레이션한다.
        Expect(one.Csv()==two.Csv(),"시드 재현"); // 새로운 도전 ID와 무관하게 전투 결과를 재현한다.
        var file=Environment.GetEnvironmentVariable("PROJECT_E_BALANCE_CSV");int samples=4; // 평소 검사에서는 파일을 만들지 않는다.
        if(!string.IsNullOrWhiteSpace(file)) // 심층 검사 실행에서만 표를 내보낸다.
        {
            string requested=Environment.GetEnvironmentVariable("PROJECT_E_BALANCE_SEEDS"); // 반복할 시드 수를 읽는다.
            if(string.IsNullOrWhiteSpace(requested))samples=100; // 심층 검사의 기본 시드 수를 정한다.
            else if(!int.TryParse(requested,out samples) || samples<1 || samples>1000)throw new ArgumentOutOfRangeException("PROJECT_E_BALANCE_SEEDS"); // 비정상적인 입력은 실행 전에 알린다.
        }
        var rows=BalanceSimulator.Run(samples).ToArray();var stats=BalanceSimulator.Summarize(rows); // 동일한 결과에서 집계와 원본 행을 함께 만든다.
        Expect(rows.Length==samples*18 && stats.Length==6,"3경기와 두 편성 및 세 전술"); // 모든 경우의 수가 한 번씩 포함되는지 확인한다.
        Expect(rows.GroupBy(r=>new{r.Stage,r.Seed,r.Policy}).All(g=>g.Count()==2 && g.Count(r=>r.Expanded)==1),"시드와 전술별 짝 비교"); // 같은 조건의 두 덱이 항상 함께 있는지 확인한다.
        Expect(rows.All(r=>r.Turns>=1 && r.Turns<=20 && r.Placements>=1 && r.AllyHp>=0 && r.EnemyHp>=0 && r.Result==r.AllyHp.CompareTo(r.EnemyHp)),"턴 제한과 승패"); // 실제 승패와 정산 상태를 비교한다.
        Expect(rows.All(r=>r.Awakening==0 || r.Stage==4 && r.Awakening>1 && r.Awakening<=r.Turns),"보스 각성 시점"); // 카이전 외의 각성을 차단한다.
        foreach(var summary in stats) // 승패 합계와 경기별 평균을 간결하게 남긴다.
        {
            Expect(summary.Games==samples*3 && summary.Games==summary.Wins+summary.Draws+summary.Losses,"집계 일치"); // 전체와 부분이 정확히 일치하는지 확인한다.
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture,"SIM {0} {1} W/D/L {2}/{3}/{4} turns {5:F2} hp {6:F2} rage {7} stalls {8}",summary.Stage,summary.Expanded?"mixed":"starter",summary.Wins,summary.Draws,summary.Losses,summary.MeanTurns,summary.MeanHp,summary.Awakened,summary.Stalls)); // 동일한 통계 항목을 콘솔에서도 출력한다.
        }
        using(var memory=new StringWriter(CultureInfo.InvariantCulture)) // 파일을 지정하지 않아도 표의 구조를 확인한다.
        {
            BalanceSimulator.WriteCsv(memory,rows.Take(2));var lines=memory.ToString().Trim().Split('\n'); // 두 결과와 머리글을 직렬화한다.
            Expect(lines.Length==3 && lines.All(line=>line.Split(',').Length==11),"CSV 열 구성"); // 헤더와 데이터의 열 수를 확인한다.
        }
        if(string.IsNullOrWhiteSpace(file))return; // 기본 프로젝트 검사는 여기서 마친다.
        using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write)) // 기존 파일을 덮어쓰지 않고 새 경로에서만 출력한다.
        using(var writer=new StreamWriter(stream))BalanceSimulator.WriteCsv(writer,rows); // 통계에 사용한 동일 원본만 파일에 기록한다.
    }
}
