using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 3일차 기능을 검증한다.
{
    static void Day3() // 시험 카드 8종 등록 결과를 확인한다.
    {
        Expect(Card.All.Length>=8 && Card.Valid(Card.All),"시험 카드"); // 모든 정의가 올바른지 확인한다.
        Expect(!Card.Valid(new[]{Card.All[0],Card.All[0]}),"중복"); // 같은 ID를 두 번 등록할 수 없다.
        Expect(Card.Get("EX-01").Cost==2,"탄야"); // 배치 비용을 확인한다.
    }
}
