using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 4일차 기능을 검증한다.
{
    static void Day4() // 20장 덱과 첫 손패 교환 결과를 확인한다.
    {
        var hand=new Hand(Hand.Starter(),7); // 학습 순서를 불러온다.
        Expect(hand.Held.Count==5 && hand.Start(2) && !hand.Start(),"첫 교환"); // 첫 교환은 한 번만 허용한다.
        Expect(hand.Held[2].Art=="N-02" && hand.Held.Count==6 && hand.DrawPile.Count==14,"장수"); // 재분배를 확인한다.
    }
}
