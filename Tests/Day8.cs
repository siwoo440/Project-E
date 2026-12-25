using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 8일차 기능을 검증한다.
{
    static void Day8() // 양측 교대 행동과 최단 경로 이동 결과를 확인한다.
    {
        var c=Card.Get("N-01");var a=new Unit(c,2);var e=new Unit(c,4,true);var r=new Unit(c,0); // 아군 두 기와 적 한 기를 놓는다.
        var b=new Combat(new[]{r,a,e});Expect(b.Order().SequenceEqual(new[]{a,e,r}),"교대"); // 순서가 교대하는지 확인한다.
        Expect(b.Step(a) && a.Cell==3 && !b.Step(a),"중립"); // 중립에 진입하면 적과 인접한다.
        r.Cell=2;Expect(b.Step(r) && r.Cell==9,"우회"); // 정면이 막히면 아래쪽으로 이동한다.
    }
}
