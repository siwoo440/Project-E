using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 11일차 기능을 검증한다.
{
    static void Day11() // 인접 강화와 회복 적용 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),1); h.Start();var m=new Match(h); // 첫 턴을 준비한다.
        m.Place(0,0);m.Place(1,1);var u=m.Preview()[1];u.Heal(20); // 인접한 슬라임을 회복한다.
        Expect(u.Attack==3 && u.Hp==6 && u.MaxHp==6,"한도"); // 최대 체력을 초과하지 않는다.
        m.Undo(0);Expect(m.Preview()[0].Attack==2 && u.Card.Hp==5,"강화 취소"); // 카드 본체에 임시 수치가 남지 않는다.
    }
}
