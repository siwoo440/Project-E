public static partial class Check // 수동 학습에서는 올바른 손동작을 선행해야 한다.
{
    static void Day44() // 실제 손패의 카드 수와 소비 마나를 검증한다.
    {
        var p=new Profile();var s=new School{Manual=true}; // 사용자 계정과 분리된 연습 상태를 만든다.
        Expect(s.Accept(0,p) && !s.Accept(1,p),"자동 배치 차단"); // 설명만 넘겨서는 단계를 건너뛰지 못한다.
        Expect(!s.Drop(1,s.Target) && !s.Drop(0,Board.Cell(4,2)) && s.Duel.Mp==5,"무효 입력 보호"); // 잘못된 카드나 칸에 비용을 쓰지 않는다.
        Expect(s.Drop(0,s.Target) && s.Placed==1 && !s.Accept(1,p),"두 번째 소환수 필요"); // 한 장으로 턴을 끝내지 않는다.
        Expect(s.Drop(1,s.Target) && s.Placed==2 && s.Accept(1,p) && s.Duel.Mp==2,"첫 턴 두 기와 비용"); // 첫 수업의 2마나와 1마나 카드를 함께 쓴다.
        Expect(s.Accept(2,p) && s.Accept(3,p) && s.Drop(0,s.Target) && s.Accept(4,p) && s.Accept(5,p),"탄야 밀기"); // 두 번째 턴을 실제로 재생한다.
        Expect(s.Drop(1,s.Target) && s.Accept(6,p) && s.Drop(0,s.Target) && !s.Accept(7,p),"마나 초과와 취소 대기"); // 비용 초과 안내와 실제 환급을 구분한다.
        Expect(s.Refund(s.Target) && s.Accept(7,p) && s.AddSample(2) && s.AddSample(3) && s.Accept(8,p),"환급 및 두 단계 시너지"); // 세부 입력이 맞을 때만 다음 수업을 연다.
    }
}
