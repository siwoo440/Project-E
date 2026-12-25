using System.Linq; // 실제 사용한 카드 순서와 화면에 나타난 퇴장을 대조한다.

public static partial class Check // 사망 연출이 전투 상태와 묘지 순서를 바꾸지 않는지 검사한다.
{
    static void Day69() // 배치 충돌과 실제 행동, 부활과 소멸, 턴 정산을 차례로 확인한다.
    {
        var falls=new DefeatTrace();var hp=new HealthTrace(); // 여러 전투가 화면의 기록 객체를 함께 사용하는 경우를 재현한다.
        var tanya=Card.Get("EX-01"); // 합체 전 원본 카드 두 장을 구분한다.
        Match PairBattle(bool fuse,bool blocked) // 배치만 다르게 한 전투에서 탄야 두 장의 실제 손패 이동을 사용한다.
        {
            var deck=Hand.Starter();deck.RemoveAt(deck.LastIndexOf(tanya));deck.Insert(0,tanya); // 이미 있던 두 번째 탄야를 첫 손패로 옮긴다.
            var m=new Match(new Hand(deck,69));m.Hand.Start(); // 검사용 학습 덱에서 배치 비용도 실제로 차감한다.
            m.Plans.Add(new Unit(blocked?tanya:Card.Get("N-05"),11,true)); // 충돌 검사에서는 상대 탄야가 아군 전열을 먼저 민다.
            Expect(m.Place(0,9) && m.Place(1,16),"인접한 두 탄야 배치"); // 같은 원화가 서로 다른 배치 번호를 갖게 한다.
            if(blocked)Expect(m.Place(1,8),"밀려날 자리 점유"); // 아군 슬라임이 뒤를 막아 벽 충돌 피해를 유발한다.
            m.Fuse=fuse;return m; // 합체 여부만 바꿔 같은 배치의 결과를 비교한다.
        }
        foreach(bool fuse in new[]{false,true}) // 일반 탄야 한 장과 강화형 두 장의 충돌 사망을 모두 확인한다.
        {
            var m=PairBattle(fuse,true);var cards=m.Plans.Where(p=>!p.Enemy).Select(p=>p.Card).ToArray(); // 턴 종료 시 묘지에 들어갈 원래 순서를 보존한다.
            m.Preview();falls.Open(m); // 확정 전에는 미리보기에서 제거되더라도 연출하지 않는다.
            Expect(falls.Fight==null && falls.Arrivals==0 && falls.Latest.Count==0,"배치 예측 제외"); // 이전 전투의 누적 수도 노출하지 않는다.
            m.Confirm();falls.Open(m);int count=fuse?2:1; // 실제 밀기 피해가 반영된 순간을 기록한다.
            Expect(falls.Fight==m.Fight && falls.Arrivals==count && falls.Latest.Count==count,"배치 충돌 장수"); // 강화형만 원본 두 장을 표시한다.
            Expect(falls.Latest.All(f=>!f.Enemy && f.Card==tanya && f.Cell==9),"배치 충돌 원본과 출발 칸"); // 아래쪽 탄야가 생존한 경우까지 같은 카드명으로 합산하지 않는다.
            falls.Open(m);Expect(falls.Latest.Count==0 && falls.Arrivals==count && m.Hand.Grave.Count==0,"배치 퇴장 중복 차단"); // 화면 갱신이 실물 카드나 표시 장수를 중복 변경하지 않아야 한다.
            var enemy=m.Fight.Units.Single(u=>u.Enemy);hp.Before(m.Fight);m.Fight.Hit(enemy,99);hp.After(1);falls.Observe(m,hp); // 적의 마지막 칸과 원본을 관찰한다.
            var fall=falls.Latest.Single();Expect(fall.Enemy && fall.Card==tanya && fall.Cell==enemy.Cell && falls.Arrivals==count,"적 퇴장 한 건"); // 적은 화면에만 표시하고 아군 장수는 그대로 둔다.
            falls.Observe(m,hp);Expect(falls.Latest.Count==0 && m.Hand.Grave.Count==0,"동일 체력 기록 반복 차단"); // 같은 치명타가 두 번 표시되면 안 된다.
            m.Next();Expect(m.Turn==2 && m.Hand.Grave.SequenceEqual(cards),"생존자 포함 원본 일괄 정산"); // 원래 정산 한 번만으로 배치 순서대로 묘지가 채워져야 한다.
            m.Confirm();falls.Open(m);falls.Observe(m,hp); // 다음 턴에서 이전 체력 기록까지 잘못 전달한 경우를 검사한다.
            Expect(falls.Fight==m.Fight && falls.Arrivals==0 && falls.Latest.Count==0,"다음 전투의 표시 초기화"); // 이전 적의 사망을 다시 표시하지 않는다.
        }
        var corner=new Match(new Hand(Hand.Starter(),69));corner.Hand.Start(); // 밀린 뒤 막힌 자리에서 사망하는 배치를 준비한다.
        corner.Plans.Add(new Unit(tanya,11,true));corner.Plans.Add(new Unit(tanya,10,true)); // 같은 행의 두 소환수가 순서대로 밀어낸다.
        Expect(corner.Place(1,9) && corner.Place(0,7),"아군 사망 충돌 배치"); // 두 번째 이동을 막는 벽을 둔다.
        corner.Confirm();falls.Open(corner); // 미리보기와 다른 실제 퇴장만 기록한다.
        Expect(falls.Latest.Count==1 && falls.Latest[0].Cell==8 && falls.Latest[0].Card==tanya,"밀려난 뒤 실제 충돌 칸"); // 최초 배치 칸으로 되돌아가지 않는다.
        var combined=PairBattle(true,false);combined.Confirm();falls.Open(combined); // 적은 밀려 이동하고 두 탄야는 한 기가 된다.
        var powered=combined.Fight.Units.Single(u=>!u.Enemy); // 원본 두 명령을 대체한 실제 전투 인스턴스를 찾는다.
        Expect(powered.Card.Art=="EX-07" && falls.Latest.Count==0 && falls.Arrivals==0,"합체 재료와 밀려난 생존자 제외"); // 재료 한 장이 사라져도 쓰러진 것이 아니다.
        hp.Before(combined.Fight);combined.Fight.Act();hp.After(2);falls.Observe(combined,hp); // 원래 있던 칸에서 벗어나도록 전진한다.
        Expect(powered.Cell!=powered.DeployedAt && falls.Latest.Count==0,"생존 이동 제외"); // 밀기 이후의 실제 이동만 일으킨다.
        hp.Before(combined.Fight);combined.Fight.Hit(powered,99);hp.After(3);falls.Observe(combined,hp); // 이동한 강화형의 마지막 체력만 차감한다.
        Expect(falls.Arrivals==2 && falls.Latest.Count==2 && falls.Latest.All(f=>f.Card==tanya && f.Form==powered.Card && !f.Enemy && f.Cell==powered.Cell),"강화 탄야 퇴장 위치와 두 원본"); // 이동 전 칸과 강화형 자체를 묘지에 표시하지 않는다.
        falls.Observe(combined,hp);Expect(falls.Arrivals==2 && falls.Latest.Count==0,"강화형 사망 중복 차단"); // 쌍으로 반환한 원본도 다시 처리되지 않는다.
        var splash=new Match(new Hand(Hand.Starter(),69)){Turn=2};splash.Hand.Start(); // 적 선공에서 첫 광역 공격을 실행한다.
        splash.Plans.Add(new Unit(Card.Get("SR-16"),10,true)); // 첫 타격 후 맞은편 전체에 추가 피해를 준다.
        splash.Plans.Add(new Unit(Card.Get("N-09"),9){PlanId=5,Hp=1}); // 정면에서 쓰러질 아군을 둔다.
        splash.Plans.Add(new Unit(Card.Get("N-09"),16){PlanId=7,Hp=1}); // 같은 종류의 다른 아군도 광역 피해에 쓰러지게 한다.
        splash.Plans.Add(new Unit(Card.Get("SR-02"),8){PlanId=8,Hp=1}); // 체력은 같지만 부활하는 피닉스도 함께 둔다.
        splash.Confirm();falls.Open(splash);hp.Before(splash.Fight);splash.Fight.Act();hp.After(4);falls.Observe(splash,hp); // 한 행동의 다중 사망과 부활을 함께 처리한다.
        Expect(falls.Arrivals==2 && falls.Latest.Select(f=>f.Cell).OrderBy(cell=>cell).SequenceEqual(new[]{9,16}),"광역 피해와 중복 카드 구분"); // 원화가 같아도 각각의 최종 위치에 한 번씩만 표시한다.
        var bird=splash.Fight.Units.Single(u=>!u.Enemy);Expect(!bird.Revive && bird.Hp==4,"부활 퇴장 제외"); // 피닉스가 다시 살아난 상황임을 실제 수치로 확인한다.
        splash.Fight.Units.Add(new Unit(Card.Get("EX-06"),13,true));hp.Before(splash.Fight);splash.Fight.Banish();hp.After(5);falls.Observe(splash,hp); // 체력을 빼지 않고 생존 피닉스를 소멸시킨다.
        Expect(!splash.Fight.Units.Contains(bird) && bird.Hp>0 && falls.Latest.Count==0 && falls.Arrivals==2 && splash.Hand.Grave.Count==0,"소멸과 사망 분리"); // 묘지 정산 전에 실제 카드 목록은 변하지 않는다.
    }
}
