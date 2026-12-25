using System.Linq; // 원화 속성과 전투 등록 상태를 확인한다.
public static partial class Check // 확정한 EX 속성이 기존 카드 시스템과 일치하는지 검사한다.
{
    static void Day60() // 카드 부족이나 중복으로 속성이 어긋나지 않게 한다.
    {
        var expected=new[]{"Wind","Light","Water","Light","Fire","Fire","Wind","Water","Fire","Light","Lightning","Dark"}; // 추가형 열두 종의 확정 순서다.
        var extra=SummonArt.All.Where(a=>a.Key.StartsWith("EX-")).ToArray(); // 관리 번호에 맞는 원화만 읽는다.
        Expect(extra.Select(x=>x.Element).SequenceEqual(expected),"EX 원화 속성"); // 스파크 위스프와 두 합체형도 검사한다.
        Expect(SummonArt.All.Select(a=>a.Element).Distinct().Count()==7,"일곱 가지 속성 보석"); // 등록된 속성을 합산한다.
        foreach(var key in new[]{"EX-04","EX-05","EX-08","EX-09","EX-11"}) // 추가형은 획득과 판매 여부를 바꾸지 않는다.
        {
            Expect(extra.Single(x=>x.Key==key).Playable==null,"원화 전용 유지 "+key); // 실제 덱에 임의로 풀리지 않게 한다.
        }
    }
}
