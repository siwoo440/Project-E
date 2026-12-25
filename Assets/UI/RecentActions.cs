using UnityEngine; // 관중석의 좁은 여백에 행동과 판정을 표시한다.
public sealed partial class Arena // 전투를 멈추지 않고 양 진영의 직전 행동을 비교할 수 있다.
{
    static string ShortUnit(Unit unit) // 가장 긴 이름이 세로 기록 창에서 줄바꿈되지 않도록 줄인다.
    {
        if(unit.Card.Art=="EX-07")return prefs.English?"Tanya +":"강화 탄야"; // 합체 전후의 이름을 구별한다.
        if(unit.Card.Art=="SSR-01")return prefs.English?"Genesis":"제네시스"; // 열 글자 이름은 소환수의 고유명으로 표시한다.
        return prefs.English?unit.Card.English:unit.Card.Name; // 다른 유닛은 원래 이름을 사용한다.
    }
    void RecentActions() // 턴마다 최신 세 개의 행동만 위에서부터 정렬한다.
    {
        int count=journal.Recent.Count;if(count==0)return; // 아직 아무도 행동하지 않았을 때 빈 패널을 숨긴다.
        bool en=prefs.English;var previous=GUI.contentColor; // 열려 있는 언어와 글자색을 보존한다.
        var frame=new Rect(6,160,116,38+count*78); // 7열 전장 왼쪽의 비어 있는 공간에만 표시한다.
        Fill(frame,gold);Fill(new Rect(frame.x+1,frame.y+1,114,frame.height-2),new Color(.025f,.07f,.18f,.94f)); // 금색 테두리 안쪽에 반투명한 남색 패널을 놓는다.
        GUI.contentColor=gold;Label(new Rect(9,161,110,32),en?"Battle log":"전투 기록",15); // 기록의 제목을 현재 언어로 표시한다.
        for(int i=0;i<count;i++) // 최근 행동부터 세로로 배치한다.
        {
            var entry=journal.Recent[i];float y=195+i*78; // 행동 하나에 세 줄을 사용한다.
            var actor=entry.Actor;var target=entry.Target; // 정산 공격은 행동자가 없다는 점을 구분한다.
            var tone=entry.Final?gold:actor.Enemy?new Color(1,.61f,.56f):new Color(.5f,.87f,1); // 행동자 소속에 따라 좌측 띠와 이름을 맞춘다.
            Fill(new Rect(9,y,110,74),new Color(.28f,.4f,.65f,i==0?.32f:.14f)); // 최신 한 줄을 조금 더 밝게 표시한다.
            Fill(new Rect(9,y,3,74),tone); // 전장 체력 막대와 같은 소속을 나타낸다.
            GUI.contentColor=tone;Label(new Rect(13,y+2,105,22),entry.Final?(en?"End effect":"종료 효과"):ShortUnit(actor),13); // 능력을 실행한 주체를 적는다.
            string verb=entry.Banished?(en?"Banished":"소멸"):entry.Bonus?(en?"Flame trick":"불꽃 장난"):target!=null?(en?"Attack":"공격"):entry.Moved?(en?"Move":"이동"):(en?"Heal":"회복"); // 실제 실행한 행동만 이름을 붙인다.
            if(entry.Bonus && actor.Card.Art=="R-01")verb=en?"Power hit":"강타"; // 블레이즈 워리어의 첫 공격을 퍼피와 구분한다.
            if(entry.Swapped)verb=target!=null?(en?"Swap + hit":"교대 후 공격"):(en?"Swap":"위치 교환"); // 실제 위치 변화가 있으면 교대를 명시한다.
            if(entry.Heal>0)verb=(entry.Recipient==actor?(en?"Heal":"회복"):ShortUnit(entry.Recipient))+"  +"+entry.Heal; // 제삼자 회복은 효과를 받은 소환수의 이름에 회복량을 붙인다.
            GUI.contentColor=entry.Heal>0?new Color(.55f,1,.66f):Color.white;Label(new Rect(13,y+24,105,23),verb,13); // 회복이 일어난 행동을 초록색으로 분리한다.
            string detail=target!=null?ShortUnit(target):entry.Moved || entry.Swapped?"("+Board.X(entry.Cell)+", "+Board.Y(entry.Cell)+")":ShortUnit(entry.Recipient); // 대상 또는 이동 좌표를 구분한다.
            if(target!=null && !entry.Banished)detail+=entry.Damage==0?(en?"  0":"  무효"):"  -"+entry.Damage; // 실제 차감한 양이나 방어된 결과를 드러낸다.
            GUI.contentColor=entry.Defeated?new Color(1,.67f,.54f):Color.white;Label(new Rect(13,y+46,105,24),detail,12); // 쓰러진 대상의 마지막 피해량을 남긴다.
        }
        GUI.contentColor=previous; // 전장과 손패의 기본 글자색을 복구한다.
    }
    void SkillFrame(bool english) // 도발 상태와 자가 회복, 공격이 함께 보이는 실제 대전을 구성한다.
    {
        prefs.English=english;selectedStage=1;OpenGame(); // 두 언어에서 같은 수업 덱을 불러온다.
        if(!game.Place(game.Hand.Held.FindIndex(c=>c.Art=="N-09"),9) || !game.Place(game.Hand.Held.FindIndex(c=>c.Art=="EX-03"),7))throw new System.Exception("스킬 검수 배치 실패"); // 전열에는 토끼를, 후열에는 수호자를 놓는다.
        game.Confirm();journal.Open(game.Fight,Time.time); // 배치 계산과 전투 기록을 실제 경기와 똑같이 연다.
        for(int i=0;i<12 && !game.Fight.Ended;i++) // 자가 회복과 반격이 같은 행동에 나타날 때까지 진행한다.
        {
            journal.Effects.Clear();trace.Visible.Clear();ResolveBeat(); // 건너뛴 행동의 일회성 표시만 제거하고 판정과 기록은 보존한다.
            if(journal.Recent.Count<3 || journal.Recent[0].Heal!=1 || journal.Recent[0].Damage!=2)continue; // 동일한 두 숫자가 함께 나온 프레임을 선택한다.
            if(!game.Fight.Units.Exists(u=>u.Taunt && u.Regen>0) || journal.Effects.Count!=2)throw new System.Exception("도발 또는 동시 효과 누락"); // 상태 아이콘과 두 시트의 동시 노출을 확인한다.
            reviewFight=game.Fight;reviewTime=Time.time+.15f;due=Time.time+30; // 선택한 장면을 검수 화면에 고정한다.
            Debug.Log("Skill review 3 actions, 2 effects, heal +1 and hit -2");return; // 비교에 사용할 동작과 수치를 기록한다.
        }
        throw new System.Exception("스킬 검수 상태 미도달"); // 잘못된 사건을 촬영하는 대신 실패로 보고한다.
    }
}
