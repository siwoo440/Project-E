using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 20일차 기능을 검증한다.
{
    static void Day20() // 탄야 합체와 컷인 건너뛰기 구현 결과를 확인한다.
    {
        var m=new Match(new Hand(Hand.Starter(),7));m.Hand.Start();m.Plans.Add(new Unit(Card.Get("EX-01"),16));m.Plans.Add(new Unit(Card.Get("EX-01"),15)); // 두 재료를 인접시킨다.
        m.Fuse=true;m.Confirm();m.Confirm();var result=m.Fight.Units.Single(); // 중복 명령으로 재생성을 시도한다.
        Expect(result.Cell==16 && result.Attack==3 && result.Hp==2 && m.Plans.Count==2,"합체"); // 강화형 한 기와 원래 두 카드를 확인한다.
    }
}
