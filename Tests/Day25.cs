using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 25일차 기능을 검증한다.
{
    static void Day25() // 입학 실습 일곱 단계와 학습 업적 분리 결과를 확인한다.
    {
        var s=new School(); var p=new Profile(); // 수료 전의 프로필을 만든다.
        Expect(!s.Accept(4,p),"단계 건너뛰기 방지"); // 틀린 동작을 거부한다.
        for(int i=0;i<5;i++)Expect(s.Accept(i,p),"첫 두 턴"); // 처음 다섯 입력을 재현한다.
        Expect(s.Duel.Preview().Single(u=>u.Enemy).Cell==Board.Cell(6,3),"밀기 실습"); // 두 번째 턴의 실제 결과를 확인한다.
        for(int i=5;i<10;i++)Expect(s.Accept(i,p),"마나·시너지 실습"); // 비용 초과와 덱 보너스를 확인한다.
        Expect(p.Learned && !p.TutorialDone && s.Accept(10,p) && p.TutorialDone && !s.Accept(10,p),"수료 분리"); // 학습 업적이 수료보다 앞서는지 확인한다.
    }
}
