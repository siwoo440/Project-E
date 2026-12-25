using System.Collections.Generic; // 확정하지 않은 배치의 사본으로만 첫 동작을 예측한다.
public sealed partial class Combat // 교대와 그 직후의 일반 행동을 구분한다.
{
    public int ActionBase; // 공격 또는 이동 판정을 내린 시점의 출발 칸을 기록한다.
}
public struct FirstAction // 상대 선행, 교대, 전투 조기 종료를 포함한 첫 행동의 예상 결과다.
{
    public enum Outcome { Wait,Move,Attack,Defeated,Finished } // 대기와 차례 도달 전 종료를 구분한다.
    public Outcome Result;public int Start,Before,Origin,End,Hit,Damage; // 배치와 실제 행동 사이의 이동을 각각 보관한다.
    public Unit Target; // 복제한 상대를 원래 미리보기의 소환수에 연결한다.
    public static FirstAction Predict(IList<Unit> view,int selected,bool enemyFirst,bool tide) // 화면에 이미 보이는 배치와 같은 인원으로 계산한다.
    {
        if(selected<0 || selected>=view.Count)throw new System.ArgumentOutOfRangeException(nameof(selected)); // 없는 유닛의 경로를 표시하지 않는다.
        var copies=new Unit[view.Count]; // 원본과 동일한 인덱스로 대상의 정체를 유지한다.
        for(int i=0;i<copies.Length;i++)copies[i]=view[i].Copy(); // 위치와 수치, 능력 사용 여부를 변경 가능한 사본으로 분리한다.
        var actor=copies[selected];var fight=new Combat(copies,enemyFirst){Tide=tide}; // 실제 선행 진영과 회복 효과를 같은 규칙으로 적용한다.
        int cell=actor.Cell;var prediction=new FirstAction{Start=cell,Before=cell,Origin=cell,End=cell,Hit=-1,Result=Outcome.Finished}; // 조기 종료되면 공격이나 이동을 잘못 표시하지 않는다.
        for(int i=0;i<copies.Length && fight.Act();i++) // 첫 행동 주기까지만 보조 전투를 진행한다.
        {
            if(!fight.Units.Contains(actor)){prediction.Result=Outcome.Defeated;return prediction;} // 선택한 소환수가 차례 전에 쓰러졌는지 확인한다.
            if(fight.Acting!=actor)continue; // 먼저 행동한 소환수의 위치 변화와 효과를 그대로 반영한다.
            prediction.Before=fight.From;prediction.Origin=fight.ActionBase;prediction.End=actor.Cell; // 교대 직후의 출발지와 실제 도착 칸을 구분한다.
            if(fight.Victim==null) // 공격 대상이 없는 경우에는 실제 탐색 결과만 사용한다.
            {
                prediction.Result=prediction.End==prediction.Origin?Outcome.Wait:Outcome.Move; // 막혀 있는 경우에는 이동 화살표를 생략한다.
            }
            else // 소환수의 현재 위치가 아닌 타격 시점의 위치를 안내한다.
            {
                prediction.Result=Outcome.Attack;prediction.Hit=fight.Victim.Cell; // 선행 이동으로 비어 있던 칸이 공격 대상이 될 수 있다.
                prediction.Target=view[System.Array.IndexOf(copies,fight.Victim)]; // 동일한 카드가 여러 장일 때에도 실제 공격 대상을 찾는다.
                prediction.Damage=System.Math.Max(0,fight.Loss+System.Math.Min(0,fight.Victim.Hp)); // 초과 피해와 회피를 제외한 체력 감소량을 구한다.
            }
            break; // 본인의 첫 행동을 판정했으므로 다음 순서는 재생하지 않는다.
        }
        return prediction; // 실제 경기나 난수 흐름을 바꾸지 않고 예상 결과만 돌려준다.
    }
}
