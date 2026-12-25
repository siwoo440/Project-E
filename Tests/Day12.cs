using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 12일차 기능을 검증한다.
{
    static void Day12() // 소환학 개론과 적 배치 공개 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),1); h.Start();var m=new Match(h){Training=true};m.Enemies(); // 고정 편성을 생성한다.
        Expect(m.Plans[0].Cell==11 && m.Plans[0].Card.Art=="N-05","첫 배치"); // 5열 2행을 확인한다.
        m.Confirm();m.Next();Expect(m.Mp==6 && m.Plans[0].Cell==18 && m.Plans[0].Card.Art=="N-01","둘째 배치"); // 다음 턴의 마나와 폭스를 확인한다.
        m.Place(1,16);Expect(m.Preview()[0].Cell==19 && m.Mp==4,"탄야 수업"); // 6열 3행으로 밀어낸다.
    }
}
