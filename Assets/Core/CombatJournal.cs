using System.Collections.Generic; // 최근 세 행동과 진행 중인 시각 효과만 보관한다.
public sealed partial class Unit // 배치 효과가 적용되기 전의 위치를 표시용으로 기억한다.
{
    public int DeployedAt=-1; // 교란이나 밀기로 바뀐 칸을 실제 이동과 구별한다.
    public int ShoveMark=-1; // 밀기를 받지 않음, 한 칸 이동과 벽 충돌의 세 가지 경우를 구분한다.
}
public sealed class CombatJournal // 실제 처리 결과를 읽어 전투 요약과 일회성 효과를 구성한다.
{
    public struct Record // 언어를 바꿔도 현재 행동을 두 언어로 즉시 표시할 수 있다.
    {
        public Unit Actor,Target,Recipient; public int Cell,Damage,Heal; // 대상과 실제 감소량 및 회복량을 기록한다.
        public bool Moved,Final,Bonus,Defeated,Banished,Swapped; // 이동, 스킬, 소멸과 쓰러짐을 서로 구분한다.
    }
    public struct Burst // 시트 행과 재생 시각을 전투 규칙과 분리한다.
    {
        public int Cell,Sheet,Row,Fps;public float Time; // 8프레임 이미지의 한 행을 정해진 칸에서 한 번 재생한다.
    }
    public readonly List<Record> Recent=new List<Record>(); // 가장 최근 세 행동을 역순으로 유지한다.
    public readonly List<Burst> Effects=new List<Burst>(); // 짧은 효과는 다음 행동과 겹칠 수 있다.
    public Combat Fight {get;private set;} // 이전 턴의 상태를 구분한다.
    readonly List<Unit> before=new List<Unit>(); // 사망으로 목록에서 사라진 대상도 판별한다.
    readonly HashSet<Unit> ready=new HashSet<Unit>(); // 아직 사용하지 않은 최초 공격을 기억한다.
    void Add(Record note) // 오래된 기록을 잘라 목록 길이를 일정하게 유지한다.
    {
        Recent.Insert(0,note);if(Recent.Count>3)Recent.RemoveAt(3); // 최근 행동을 맨 위에 보여 준다.
    }
    void Play(int cell,int sheet,int row,int fps,float time) // 현재 전투에서 발생한 시각 효과 하나를 쌓는다.
    {
        Effects.Add(new Burst{Cell=cell,Sheet=sheet,Row=row,Fps=fps,Time=time}); // 칸 번호를 저장해 사망 후에도 타격 지점을 유지한다.
    }
    public void Open(Combat fight,float time) // 배치 확정 시점에 실제 적용된 효과를 보여 준다.
    {
        Fight=fight;Recent.Clear();Effects.Clear(); // 지난 턴의 공격 기록은 새 전투에 노출하지 않는다.
        foreach(var unit in fight.Units) // 확정된 사본만 사용해 손패를 끄는 동안의 반복 발동을 방지한다.
        {
            if(unit.ShoveMark>=0)Play(unit.Cell,9,unit.ShoveMark,20,time); // 밀어내기와 벽 충돌의 서로 다른 효과를 재생한다.
            else if(unit.DeployedAt>=0 && unit.DeployedAt!=unit.Cell)Play(unit.Cell,8,0,15,time); // 교란의 최종 칸을 별빛으로 표시한다.
            else if(unit.Taunt)Play(unit.Cell,11,0,10,time); // 도발 상태가 된 웨이브 가디언을 강조한다.
            else if(unit.MaxHp>unit.Card.Hp || unit.Attack>unit.Card.Attack)Play(unit.Cell,13,0,16,time); // 카드 원본을 초과한 실제 능력치만 강조한다.
        }
    }
    public void Before(Combat fight) // 전투 판정을 한 번 실행하기 직전에 호출한다.
    {
        if(Fight!=fight)Open(fight,float.NegativeInfinity); // 정산만 따로 검수할 때에도 이전 턴 기록을 비운다.
        before.Clear();ready.Clear(); // 직전 행동의 선행 조건만 보관한다.
        foreach(var unit in fight.Units) // 실제 전투 인스턴스의 참조를 사용한다.
        {
            before.Add(unit); // 피해 없이 사라진 경우를 구분하기 위해 저장한다.
            if(!unit.Used && (unit.Card.Art=="N-02" || unit.Card.Art=="R-01"))ready.Add(unit); // 두 종류의 최초 공격 강화만 판별한다.
        }
    }
    public void After(HealthTrace trace,bool final,float now) // 체력 표시와 같은 판정 자료를 사용한다.
    {
        for(int i=Effects.Count-1;i>=0;i--)if((now-Effects[i].Time)*Effects[i].Fps>=8)Effects.RemoveAt(i); // 수명이 지난 연출을 버린다.
        if(final)foreach(var removed in before) // 소멸은 피해도 사망도 아닌 독립 효과이다.
        {
            if(removed.Hp<=0 || Fight.Units.Contains(removed))continue; // 타격 사망이나 생존은 소멸로 세지 않는다.
            Add(new Record{Target=removed,Banished=true,Final=true});Play(removed.Cell,12,0,12,now); // 제외된 카드와 자리를 표시한다.
        }
        var actor=final?null:Fight.Acting; // 마지막 공격자를 정산 효과의 주체로 잘못 기록하지 않는다.
        if(!final && (actor==null || !before.Contains(actor)))return; // 이미 사망해 차례가 건너뛰어진 소환수를 무시한다.
        var note=new Record{Actor=actor,Target=final?null:Fight.Victim,Final=final}; // 피격이 무효화된 경우에도 원래 대상을 기록한다.
        if(actor!=null){note.Cell=actor.Cell;note.Moved=actor.Cell!=Fight.From;note.Bonus=ready.Contains(actor) && actor.Used;} // 이동과 첫 스킬 사용을 실제 플래그로 구분한다.
        if(actor!=null && Fight.ActionBase!=Fight.From){note.Swapped=true;Play(Fight.ActionBase,14,0,18,now);} // 실제로 교대한 경우에만 위치 교환 시트를 재생한다.
        foreach(var delta in trace.Latest) // 한 행동의 회복과 타격을 같은 묶음으로 유지한다.
        {
            if(delta.Delta>0) // 받은 회복량만 적용한다.
            {
                note.Recipient=delta.Target;note.Heal=delta.Delta;Play(delta.Cell,7,0,13,now); // 초록색 십자 효과를 대상에게 표시한다.
            }
            else // 초과 피해를 뺀 수치를 기록한다.
            {
                if(note.Target==null || note.Target==delta.Target){note.Target=delta.Target;note.Damage=-delta.Delta;note.Defeated=!Fight.Units.Contains(delta.Target);} // 실제 제거된 대상만 쓰러짐으로 처리한다.
                if(note.Bonus)Play(delta.Cell,5,0,16,now); // 추가 피해가 포함된 첫 공격에 불꽃 파동을 재생한다.
                else if(actor!=null && actor.Pierce)Play(delta.Cell,10,0,26,now); // 관통 공격은 별도 찌르기 표시를 사용한다.
                else Play(delta.Cell,2,1,24,now); // 일반 타격이나 정산 피해에는 반짝이는 충격파를 표시한다.
            }
        }
        if(note.Target==null && !note.Moved && !note.Swapped && note.Heal==0)return; // 대기와 중복 정산은 세 줄 기록을 밀어내지 않는다.
        if(note.Target!=null && note.Damage==0)Play(note.Target.Cell,12,1,12,now); // 공격을 피하거나 전부 막아 체력 변화가 없는 경우를 구분한다.
        Add(note); // 표시할 사건을 하나만 등록한다.
    }
}
