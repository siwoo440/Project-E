using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 22일차 기능을 검증한다.
{
    static void Day22() // 카이 보스전과 체력 절반 전환 결과를 확인한다.
    {
        var m=Match.Create(new Profile{Unlocked=4},4);Expect(!m.Enraged && m.EnemyHp==8,"첫 단계"); // 원래 체력을 확인한다.
        m.Plans.Clear();m.EnemyHp=4;m.Turn=2;m.Enemies();m.Enemies();Expect(m.Enraged && m.Transition==2 && m.Plans[0].Attack==4,"한 번 강화"); // 보너스가 중첩되지 않는다.
        m.Turn=3;m.Plans.Clear();m.Enemies();Expect(m.Transition==2 && m.Plans.Last().Attack==3,"후열 제외"); // 이후 턴에는 다시 전환하지 않는다.
    }
}
