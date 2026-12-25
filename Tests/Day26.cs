using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 26일차 기능을 검증한다.
{
    static void Day26() // 학원 경기장과 편성 화면의 원화 및 전투 연출 결과를 확인한다.
    {
        var g=Match.Create(new Profile(),1); // 첫 턴에서 그림과 동일한 배치를 시험한다.
        Expect(g.Place(0,9) && g.Place(1,8) && g.Place(1,16) && g.Place(2,2),"배치 검증"); // 합계 비용 5의 배치를 확인한다.
        g.Confirm();while(g.Fight.Act()){}g.Settle(); // 전투 연출과 같은 행동 판정을 쓴다.
        Expect(g.Result>0 && g.Fight.Acting!=null,"첫 승리 연출"); // 재생에 필요한 행동을 기록하는지 확인한다.
    }
}
