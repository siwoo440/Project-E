using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 16일차 기능을 검증한다.
{
    static void Day16() // 덱 편성과 초안 저장 추가 결과를 확인한다.
    {
        var p=new Profile();var c=Card.Get("N-01");Expect(p.ValidDeck && !p.Change(c,1),"20장"); // 초과 추가를 차단한다.
        Expect(p.Change(c,-1) && !p.ValidDeck && p.Change(c,1) && p.ValidDeck,"초안"); // 19장과 20장을 구분한다.
    }
}
