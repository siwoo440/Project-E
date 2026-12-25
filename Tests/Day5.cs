using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 5일차 기능을 검증한다.
{
    static void Day5() // 손패 제한과 묘지 재구성 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),42);h.Start(); // 첫 턴을 연다.
        Expect(h.Draw(2)==0 && h.Discard(1) && !h.Discard(0),"한도"); // 여섯 장과 한 번 버리기를 검사한다.
        h.Held.Clear(); h.DrawPile.RemoveRange(1,h.DrawPile.Count-1); // 덱과 묘지에 한 장씩을 남긴다.
        Expect(h.Draw(3)==2 && h.Empty && h.Held.Count==2,"재구성"); // 뽑은 두 장을 보존한다.
        h.NewTurn();Expect(h.Empty && !h.Discarded,"빈 덱"); // 다음 턴도 진행할 수 있다.
    }
}
