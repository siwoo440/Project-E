using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 9일차 기능을 검증한다.
{
    static void Day9() // 공격 대상 재탐색과 전투 종료 판정 결과를 확인한다.
    {
        var c=Card.Get("N-01");var a=new Unit(c,2);var b=new Unit(c,3,true){Hp=1};var e=new Unit(c,9,true); // 정면 적과 측면 적을 만든다.
        var fight=new Combat(new[]{a,b,e});fight.Act();Expect(fight.Target(a)==e,"재탐색"); // 정면 적이 쓰러지면 측면을 선택한다.
        a.Defense=e.Defense=99;while(fight.Act()){} // 피해가 없는 전투를 반복한다.
        Expect(fight.Score==0 && fight.Idle==3,"교착"); // 세 주기 이상 정지하면 무승부다.
        Expect(!new Combat(new Unit[0]).Act(),"빈 전투"); // 양측이 비면 바로 끝난다.
    }
}
