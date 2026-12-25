using UnityEngine; // 체력 막대와 음영이 있는 숫자를 전장 위에 그린다.
public sealed partial class Arena // 체력 표시는 실제 판정과 같은 배속을 따른다.
{
    readonly HealthTrace trace=new HealthTrace(); // 전투에서 실제로 바뀐 체력만 추적한다.
    Combat reviewFight; float reviewTime; // 화면 검수 때 선택한 한 행동의 표시 시각을 보존한다.
    float BattleClock=>capturing && reviewFight!=null && reviewFight==game.Fight?reviewTime:Time.time; // 일반 플레이에서는 일시정지와 배속에 맞춰 진행한다.
    void ResolveBeat(bool settle=false) // 행동과 경기 후 추가 피해를 같은 방법으로 관찰한다.
    {
        journal.Before(game.Fight); // 첫 스킬과 전투 종료 시 소멸의 조건을 기록한다.
        trace.Before(game.Fight); // 전장에서 제거될 수 있는 대상의 이전 값을 기억한다.
        if(settle)game.Settle();else game.Fight.Act(); // 기존 전투 계산을 한 번만 호출한다.
        trace.After(Time.time); // 체력 변화를 판정 직후 수집한다.
        defeats.Observe(game,trace);QueueSouls(); // 사망으로 퇴장한 각 카드의 이동을 등록한다.
        journal.After(trace,settle,Time.time); // 같은 행동의 체력 비교 결과로만 로그와 시각 효과를 만든다.
    }
    void HealthBar(Unit u,Rect at) // 이동하거나 공격할 때에도 원화 아래의 동일한 자리를 따른다.
    {
        var bar=new Rect(at.center.x-39,at.y+55,78,7); // 아래쪽의 공격력과 하트 표시는 가리지 않는다.
        Fill(bar,new Color(.03f,.06f,.14f,.95f)); // 어떤 진영의 칸에서도 보이는 어두운 테두리를 그린다.
        var body=new Rect(bar.x+1,bar.y+1,76,5); // 가느다란 안쪽 막대의 전체 크기이다.
        Fill(body,new Color(.24f,.18f,.24f)); // 소모한 체력은 어두운 색으로 비운다.
        float ratio=Mathf.Clamp01((float)u.Hp/Mathf.Max(1,u.MaxHp)); // 보호나 최대 체력 강화까지 적용한 비율을 쓴다.
        if(game.Locked && trace.Fight==game.Fight)foreach(var change in trace.Visible) // 최근 피해의 크기를 잠시 남긴다.
        {
            if(change.Target!=u || change.Delta>=0)continue; // 해당 소환수가 방금 받은 피해만 표시한다.
            float t=Mathf.Clamp01((BattleClock-change.Time)/.48f); // 숫자가 사라지기 전에 잔상이 따라잡도록 한다.
            float width=Mathf.Lerp(Mathf.Clamp01((float)change.Before/u.MaxHp),ratio,t*t); // 빈 부분에서 실제 남은 체력까지 줄인다.
            Fill(new Rect(body.x,body.y,body.width*width,body.height),new Color(1,.85f,.58f)); // 피해 직후 줄어든 부분을 황금빛으로 강조한다.
        }
        body.width*=ratio; // 회복과 피해에 맞춰 남은 영역을 정한다.
        Fill(body,u.Enemy?new Color(1,.22f,.22f):new Color(.04f,.65f,1f)); // 진영색을 사용해 서로 뒤섞여도 소속을 구분한다.
        Fill(new Rect(body.x,body.y,body.width,1.5f),new Color(1,1,1,.52f)); // 상단에 얇은 반사광을 넣는다.
    }
    static void OutlinedText(Rect area,string text,Color tint,int size) // 밝은 바닥이나 캐릭터 위에서도 기호와 수치를 읽게 한다.
    {
        var previous=GUI.contentColor; // 다른 전투 메뉴의 기본 글자색을 보존한다.
        GUI.contentColor=new Color(.025f,.045f,.14f,tint.a); // 주어진 불투명도를 따르는 짙은 외곽선을 만든다.
        for(int i=0;i<4;i++) // 두 픽셀씩 네 방향으로 윤곽을 두른다.
        {
            var edge=area;edge.x+=i==0?-2:i==1?2:0;edge.y+=i==2?-2:i==3?2:0; // 글자의 본래 정렬과 크기를 유지한다.
            Label(edge,text,size); // 외곽선에도 본문과 같은 숫자 서체를 사용한다.
        }
        GUI.contentColor=tint;Label(area,text,size);GUI.contentColor=previous; // 본문을 한 번 표기한 뒤 기존 글자색을 복원한다.
    }
    void HealthNumbers() // 캐릭터를 모두 그린 뒤 치명타와 회복량을 맨 위에 표시한다.
    {
        if(!game.Locked || trace.Fight!=game.Fight || Event.current.type!=EventType.Repaint)return; // 이전 턴이나 입력 처리 중에는 표시하지 않는다.
        foreach(var hit in trace.Visible) // 사라진 소환수도 마지막 위치에 피해량을 남긴다.
        {
            float age=(BattleClock-hit.Time)/HealthTrace.Duration; // 시간 배율과 정지 상태를 반영한다.
            if(age<0 || age>=1)continue; // 수명이 지난 숫자를 그리지 않는다.
            float opacity=Mathf.Clamp01((1-age)*3.5f); // 일정 시간 읽을 수 있게 유지한 다음 사라지게 한다.
            var tile=Tile(hit.Cell);bool heal=hit.Delta>0; // 체력 회복과 피해를 부호로 구별한다.
            var area=new Rect(tile.center.x-37,tile.y+17-24*age,74,33); // 첫 행의 이름표 영역을 침범하지 않도록 상승 폭을 제한한다.
            if(!heal && hit.Before+hit.Delta<=0)area.x+=hit.Target.Enemy?49:-49; // 결정타 숫자는 빛의 구체를 가리지 않도록 바깥쪽으로 옮긴다.
            var tint=heal?new Color(.44f,1,.58f,opacity):new Color(1,.47f,.32f,opacity); // 초록 회복과 주홍 피해에 서로 다른 부호도 붙인다.
            OutlinedText(area,(heal?"+":"")+hit.Delta,tint,age<.18f?27:23); // 최초 타격 시에는 수치를 약간 크게 보여 준다.
        }
    }
    void HealthFrame(bool healing) // 첫 전투에서 그로우래빗의 피격과 다음 행동의 자연 회복을 재현한다.
    {
        selectedStage=1;OpenGame(); // 검수 프로필의 실제 첫 덱과 상대를 사용한다.
        if(!game.Place(game.Hand.Held.FindIndex(c=>c.Art=="N-09"),9))throw new System.Exception("회복 검사 배치 실패"); // 슬라임과 한 칸 간격으로 배치한다.
        game.Confirm(); // 원래 규칙대로 자동 전투에 진입한다.
        for(int i=0;i<12 && !game.Fight.Ended;i++) // 행동 전후의 실제 체력 변화를 검사한다.
        {
            journal.Effects.Clear();ResolveBeat(); // 검수에서만 건너뛴 이전 이펙트를 제외하고 해당 행동을 실행한다.
            if(!trace.Latest.Exists(c=>c.Target.Card.Art=="N-09" && c.Delta==(healing?1:-2)))continue; // 원하는 피격 또는 회복 장면을 찾는다.
            reviewFight=game.Fight;reviewTime=Time.time+.16f;due=Time.time+30; // 하나의 검수용 정지 화면에서만 그 장면을 유지한다.
            Debug.Log("Health "+(healing?"+1":"-2")+" cells "+trace.Latest.Count);return; // 실제 변경 대상 수와 기대값을 남긴다.
        }
        throw new System.Exception("그로우래빗의 체력 변화 확인 실패"); // 회복이나 타격이 일어나지 않았다면 검수 실패로 처리한다.
    }
}
