using System.Linq; // 행동 직전의 체력과 위치를 대조한다.
public static partial class Check // 첫 행동 미리보기와 실제 전투의 판정 일치를 검증한다.
{
    static void Day41() // 두 진영의 선공 순서와 이동 및 피격을 비교한다.
    {
        foreach(bool enemyFirst in new[]{false,true})foreach(int gap in new[]{1,2,3}) // 인접 공격과 사거리 밖의 이동을 구분한다.
        {
            var ally=new Unit(Card.Get("N-01"),2);var foe=new Unit(Card.Get("N-05"),2+gap,true); // 세 가지 거리에 적을 둔다.
            var combat=new Combat(new[]{ally,foe},enemyFirst); // 실제로 실행할 전장이다.
            var before=FirstAction.Predict(combat.Units,0,enemyFirst,false); // 같은 전장을 복사해서 예측한다.
            Expect(ally.Cell==2 && foe.Cell==2+gap && !ally.Used && foe.Hp==5,"미리보기 원본 유지"); // 예측 시의 상태를 보존한다.
            var log=new HealthTrace(); // 피격 수치와 표시된 예상 피해를 비교한다.
            do{log.Before(combat);Expect(combat.Act(),"행동 발생");log.After(0f);}while(combat.Acting!=ally); // 적이 먼저 움직인 경우도 포함한다.
            Expect(before.End==ally.Cell && before.Target==combat.Victim,"예측 칸과 공격 대상"); // 실제 대상이 없는 경우도 서로 같아야 한다.
            if(combat.Victim!=null)Expect(before.Damage==-log.Latest.Single().Delta,"실제 피해량"); // 대상을 넘는 초과 피해를 제외한다.
        }
    }
}
