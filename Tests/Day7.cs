using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 7일차 기능을 검증한다.
{
    static void Day7() // 양측 상태와 편성 슬롯 표시 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),6);var m=new Match(h);h.Start(); // 시험 덱을 사용한다.
        Expect(m.Slots(0).Length==4 && m.Slots(1).Length==4 && m.Slots(2).Length==0,"슬롯"); // 여덟 종을 네 칸씩 두 번 표시한다.
        m.Place(0,0);Expect(m.InDeck(Card.Get("N-01"))==3 && m.OnBoard(Card.Get("N-01"))==1,"편성"); // 아군 수량을 대조한다.
    }
}
