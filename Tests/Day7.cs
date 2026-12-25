using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 7일차 기능을 검증한다.
{
    static void Day7() // 양측 상태와 더미의 첫 장수를 확인한다.
    {
        var h=new Hand(Hand.Starter(),6);var m=new Match(h);h.Start(); // 시험 덱을 사용한다.
        Expect(m.Deck.Distinct().Count()==8 && h.Held.Count==6 && h.DrawPile.Count==14 && h.Grave.Count==0,"첫 손패와 더미"); // 입장 시점의 카드 분배를 검사한다.
        m.Place(0,0);Expect(m.InDeck(Card.Get("N-01"))==3 && m.OnBoard(Card.Get("N-01"))==1,"편성"); // 아군 수량을 대조한다.
    }
}
