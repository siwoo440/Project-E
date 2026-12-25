public sealed partial class Match // 자동 전투 결과와 경기 결과를 구분한다.
{
    public bool Scored; public int Delta; // 턴마다 한 번만 적용할 피해를 기록한다.
    public bool Finished => Scored && (AllyHp<=0 || EnemyHp<=0 || Turn>=20); // 한쪽이 쓰러지거나 턴 제한에 도달하면 종료한다.
    public int Result => Finished ? AllyHp.CompareTo(EnemyHp) : 0; // 최종 체력 차이로 승패를 정한다.
    public void Settle() // 생존 수만큼 소환사 체력을 감소시킨다.
    {
        if(Scored || !Locked || !Fight.Ended) return; // 끝나지 않았거나 이미 처리한 턴을 제외한다.
        bool draw=Fight.Idle>=3 || Fight.Cycles>=30;Fight.Banish(); // 교착이면 종료 효과와 무관하게 소환사 피해를 막는다.
        if(Tier(SummonTrait.Assault)>0) Fight.FinishHit(); // 정산 직전 가장 강한 생존 적을 공격한다.
        Delta=draw?0:Fight.Score;Scored=true; // 적용할 결과를 고정한다.
        AllyHp=System.Math.Max(0,AllyHp+System.Math.Min(Delta,0)); // 아군 패배 시에만 차감한다.
        EnemyHp=System.Math.Max(0,EnemyHp-System.Math.Max(Delta,0)); // 적 패배 시에만 차감한다.
    }
}
