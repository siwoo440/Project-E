using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 28일차 기능을 검증한다.
{
    static void Day28() // 첫 손패 교환과 두 해상도의 전투 조작 검증 결과를 확인한다.
    {
        foreach(var id in "N-01 N-02 N-03 R-01 EX-06".Split(' '))Expect(Unit.Mirror(id,false) && !Unit.Mirror(id,true),"왼쪽 원화 "+id); // 아군만 반전한다.
        foreach(var id in "N-05 N-09 R-08 EX-01 EX-02 EX-03 EX-07 SSR-01".Split(' '))Expect(!Unit.Mirror(id,false) && Unit.Mirror(id,true),"오른쪽 원화 "+id); // 적군만 반전한다.
        var p=new Profile{Unlocked=4};Expect(Match.Create(p,1,true).Hand.Ready,"학습전 예외"); // 실습 덱의 첫 기본 드로우를 확인한다.
        for(int stage=2;stage<=4;stage++) // 일반전과 보스전의 교환을 검사한다.
        {
            var match=Match.Create(p,stage,true);var h=match.Hand; // 최초 선택 창을 연다.
            Expect(h.Held.Count==5 && !match.Place(0,0) && !h.Start(6),"교환 전 입력 제한"); // 허용하지 않은 배치나 인덱스 접근을 차단한다.
            Expect(h.Start(0,3) && h.Held.Count==6 && h.DrawPile.Count==14 && !h.Start(),"1회 교환"); // 교체 후 추가 드로우를 확인한다.
            Expect(h.Held.Concat(h.DrawPile).OrderBy(c=>c.Id).SequenceEqual(match.Deck.OrderBy(c=>c.Id)),"수량 보존"); // 교환 후 카드 총수를 보존한다.
            var skip=Match.Create(p,stage,true);Expect(skip.Hand.Start() && skip.Hand.Held.Count==6,"교환 생략"); // 기본 드로우만 하는 경로를 검사한다.
        }
    }
}
