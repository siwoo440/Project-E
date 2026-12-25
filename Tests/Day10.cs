using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 10일차 기능을 검증한다.
{
    static void Day10() // 탄야 밀어내기 예측과 배치 확정 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),1);h.Start();var m=new Match(h); // 첫 턴을 준비한다.
        m.Plans.Add(new Unit(Card.Get("N-01"),18,true));m.Place(1,16); // 세 번째 행에 탄야를 놓는다.
        Expect(m.Preview()[0].Cell==19 && m.Plans[0].Cell==18,"미리보기"); // 원본 좌표는 그대로 남는다.
        m.Plans.Add(new Unit(Card.Get("N-05"),19,true));m.Confirm();m.Confirm(); // 도착 칸을 막은 뒤 반복 확정한다.
        Expect(m.Fight.Units[0].Hp==2 && m.Fight.Units[0].Cell==18,"충돌"); // 피해가 한 번만 발생한다.
    }
}
