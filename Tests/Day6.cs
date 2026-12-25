using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 6일차 기능을 검증한다.
{
    static void Day6() // 카드 드래그와 배치 취소 구현 결과를 확인한다.
    {
        var hand=new Hand(Hand.Starter(),1); hand.Start(); var m=new Match(hand); // 초기 마나 5로 시작한다.
        Expect(!m.Place(0,Board.Cell(4,4)) && m.Mp==5,"경계"); // 중립에는 배치할 수 없다.
        Expect(m.Place(0,0) && !m.Place(0,0) && m.Mp==3,"점유"); // 같은 칸에 두 번 놓지 않는다.
        Expect(m.Undo(0) && m.Mp==5 && hand.Held[0].Art=="N-01" && !m.Undo(0),"취소"); // 중복 환급을 차단한다.
    }
}
