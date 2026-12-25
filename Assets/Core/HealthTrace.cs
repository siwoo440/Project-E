using System; // 수치의 실제 감소량을 계산한다.
using System.Collections.Generic; // 유닛별 행동 직전의 체력과 최근 변화를 저장한다.
public sealed class HealthTrace // 판정을 건드리지 않고 한 행동의 실제 체력 변화만 기록한다.
{
    public struct Change // 쓰러진 유닛도 마지막 칸에 수치를 표시할 수 있게 한다.
    {
        public Unit Target; public int Cell,Delta,Before; public float Time; // 변경 대상과 변화량을 행동 당시의 값으로 보관한다.
    }
    public const float Duration=.74f; // 연속 공격에서도 약 두 동작 이내로 지난 표시를 지운다.
    public Combat Fight {get;private set;} // 턴이 바뀔 때 이전 기록을 구분한다.
    public readonly List<Change> Visible=new List<Change>(); // 현재 화면이 필요로 하는 짧은 기록만 남긴다.
    public readonly List<Change> Latest=new List<Change>(); // 한 번의 행동으로 여러 기가 회복하거나 피해를 받을 수 있다.
    readonly Dictionary<Unit,int> health=new Dictionary<Unit,int>(); // 참조가 같은 유닛의 이동 전후를 이어 준다.
    public void Before(Combat fight) // 행동이나 최종 정산을 실행하기 직전의 값을 복사한다.
    {
        if(Fight!=fight){Fight=fight;Visible.Clear();} // 새로운 전투로 이전 피해량이 넘어가지 않도록 한다.
        health.Clear();Latest.Clear(); // 현재 행동 이전의 비교 자료를 비운다.
        foreach(var unit in fight.Units)health[unit]=unit.Hp; // 사망으로 전장에서 제거될 대상도 기록한다.
    }
    public void After(float now) // 처리 전후의 차이만 실제 수치로 돌려준다.
    {
        for(int i=Visible.Count-1;i>=0;i--)if(now-Visible[i].Time>=Duration)Visible.RemoveAt(i); // 지난 변화를 메모리에서 지운다.
        foreach(var entry in health) // 대상이 살아 있는지와 무관하게 이전 체력과 대조한다.
        {
            var unit=entry.Key;int difference=Math.Max(0,unit.Hp)-entry.Value; // 남은 체력보다 큰 공격은 잃은 체력까지만 표시한다.
            if(difference==0)continue; // 회피와 최대 체력 회복은 변화를 만들지 않는다.
            var change=new Change{Target=unit,Cell=unit.Cell,Delta=difference,Before=entry.Value,Time=now}; // 행동 완료 칸에서 숫자가 떠오르게 한다.
            for(int i=Visible.Count-1;i>=0;i--)if(Visible[i].Cell==unit.Cell || Visible[i].Target==unit)Visible.RemoveAt(i); // 같은 칸의 연속 타격이나 회복은 최신 수치를 강조한다.
            Visible.Add(change);Latest.Add(change); // 화면과 전투 기록이 같은 값을 사용한다.
        }
    }
}
