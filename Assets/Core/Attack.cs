using System.Collections.Generic; // 행동 주기의 대기열을 사용한다.
using System.Linq; // 대상과 생존 수를 조회한다.
public sealed partial class Combat // 행동을 한 번에 하나씩 수행한다.
{
    readonly Queue<Unit> actions=new Queue<Unit>(); // 현재 주기에서 남은 유닛을 보관한다.
    public int Cycles,Idle; bool changed; // 진행한 주기와 무변화 횟수를 저장한다.
    public bool Ended => Idle>=3 || Cycles>=30 || !Units.Any(u=>u.Enemy) || !Units.Any(u=>!u.Enemy); // 전멸과 교착을 판정한다.
    public int Score => Units.Any(u=>u.Enemy) && Units.Any(u=>!u.Enemy)?0:Units.Sum(u=>u.Enemy?-1:1); // 아군 승리는 양수로, 적 승리는 음수로 센다.
    public Unit Target(Unit actor) => Units.Where(u=>!u.Hidden && actor.Enemy!=u.Enemy && Board.Distance(actor.Cell,u.Cell)==1).OrderByDescending(u=>u.Taunt).ThenByDescending(u=>Board.X(u.Cell)-Board.X(actor.Cell)==(actor.Enemy?-1:1)).ThenBy(u=>Board.Y(u.Cell)).ThenBy(u=>Board.X(u.Cell)).FirstOrDefault(); // 살아 있는 인접 적 중 정면을 우선한다.
    public Unit Acting,Victim; public int From,Loss; // 직전 행동의 출발지와 피해를 연출에 전달한다.
    public bool Act() // 자동 전투를 한 행동 진행한다.
    {
        if(Ended) return false; // 종료 판정 뒤의 입력을 차단한다.
        if(actions.Count==0) foreach(var unit in Order()) actions.Enqueue(unit); // 새 주기의 행동 순서를 고정한다.
        var actor=actions.Dequeue();Acting=actor;From=actor.Cell;Victim=null;Loss=0; // 다음 순서의 유닛을 꺼낸다.
        if(Units.Contains(actor)) // 이미 사망한 유닛은 행동하지 않는다.
        {
            if(actor.Card.Art=="N-09") actor.Heal(1); // 그로우래빗의 회복을 적용한다.
            if(actor.Card.Art=="N-03" && !actor.Used) // 첫 행동 직전에 빈틈을 메우도록 인접 아군과 교대한다.
            {
                actor.Used=true;var partner=Units.FirstOrDefault(u=>u.Enemy==actor.Enemy && Board.Distance(u.Cell,actor.Cell)==1); // 발동은 한 번만 허용한다.
                if(partner!=null){int cell=partner.Cell;partner.Cell=actor.Cell;actor.Cell=cell;changed=true;} // 점유 칸을 두 기가 함께 교체한다.
            }
            ActionBase=actor.Cell; // 교대 효과 이후의 실제 행동 출발지를 기록한다.
            var target=Target(actor); // 행동 직전 공격 대상을 다시 찾는다.
            if(target==null) changed|=Step(actor); // 공격할 대상이 없으면 이동한다.
            else // 공격 대상을 찾았다면 한 번만 타격한다.
            {
                Victim=target;int before=target.Hp; // 피해가 들어가기 전 수치를 기억한다.
                int extra=actor.Used?0:actor.Card.Art=="R-01"?2:actor.Card.Art=="N-02"?1:0; actor.Used=true; // 불꽃 장난은 한 턴에 한 번만 사용한다.
                if(!target.Evade || random.Next(10)!=0) Hit(target,System.Math.Max(0,actor.Attack-(actor.Pierce?0:target.Defense))+extra);Loss=before-target.Hp; // 방어 관통과 회피를 적용한다.
            }
        }
        if(actions.Count==0){Cycles++; Idle=changed?0:Idle+1; changed=false;} // 주기 끝에 교착 여부를 갱신한다.
        return true; // 한 번의 행동을 완료했다.
    }
}
