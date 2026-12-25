using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 21일차 기능을 검증한다.
{
    static void Day21() // 열정관과 성운관 실습전 추가 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),1);h.Start();h.Discard(5);var q=new Match(h);q.Enemies();q.Confirm();q.Next(); // 두 번째 턴에 페인트폭스를 받는다.
        q.Place(5,15);int cell=q.Preview()[0].Cell;q.Place(1,16);Expect(q.Preview()[0].Cell==cell,"먼저 교란한 대상"); // 다른 행으로 보낸 적은 밀리지 않는다.
        var p=new Profile();p.Award("A",1,1);var m=Match.Create(p,2); // 첫 승리 후 실습전을 연다.
        Expect(m.Plans.Count==2 && m.Mp==6 && m.Plans.All(u=>u.Cell%7>=4),"실습전"); // 아군 보너스와 적 진영을 확인한다.
        m.Confirm();m.Next();Expect(m.Mp==7,"성운관 마나"); // 2턴에 기본 6과 보너스 1을 받는다.
        p.Award("B",1,2);Expect(p.Seals==1 && Match.Create(p,3).Plans.Count==2,"순차 해금"); // 다음 경기를 확인한다.
    }
}
