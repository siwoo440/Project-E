using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 13일차 기능을 검증한다.
{
    static void Day13() // 턴 피해와 스테이지 승패 분리 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),1);h.Start();var m=new Match(h);m.Enemies();m.Confirm();m.Settle();m.Settle(); // 동일 결과를 다시 정산한다.
        Expect(!m.Finished && m.AllyHp==9,"중복"); // 아군은 한 번만 체력을 잃는다.
        m.Next();m.Turn=20;m.Confirm();m.Settle();Expect(m.Result==1 && m.Finished,"턴 제한"); // 체력 우세를 판정한다.
    }
}
