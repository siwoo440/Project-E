using System.Collections.Generic; // 계산한 경로와 전장 배치를 재사용한다.
using UnityEngine; // 실제 타일 좌표에 따라 진행 방향과 목표를 표시한다.
public sealed partial class Arena // 우선 순위와 교란까지 반영한 첫 행동을 안내한다.
{
    int routeTest=-1; // 검수 화면에서만 사용할 타일 번호를 구분한다.
    List<Unit> priorView;int priorIndex,priorTurn;Match priorGame;FirstAction prediction; // 같은 배치 위에 커서가 머물면 계산 결과를 재사용한다.
    bool SameFormation(List<Unit> view,int index) // 전투 중 변할 수 있는 카드 위치와 능력치만 확인한다.
    {
        if(game!=priorGame || game.Turn!=priorTurn || priorView==null || view.Count!=priorView.Count || index!=priorIndex)return false; // 새 경기나 다른 유닛을 가리키면 다시 계산한다.
        for(int i=0;i<view.Count;i++) // 같은 장수의 배치에서도 카드의 교체와 순서를 판별한다.
        {
            var a=view[i];var b=priorView[i]; // 각 사본의 실제 배치 상태를 대조한다.
            if(a.Card!=b.Card || a.Enemy!=b.Enemy || a.Cell!=b.Cell || a.PlanId!=b.PlanId)return false; // 유닛이나 위치가 바뀐 경우를 확인한다.
            if(a.Hp!=b.Hp || a.MaxHp!=b.MaxHp || a.Attack!=b.Attack || a.Defense!=b.Defense)return false; // 체력 보호와 공격 강화도 다시 반영한다.
            if(a.Taunt!=b.Taunt || a.Hidden!=b.Hidden || a.Evade!=b.Evade || a.Revive!=b.Revive || a.Used!=b.Used || a.Pierce!=b.Pierce || a.DeathBuff!=b.DeathBuff)return false; // 대상과 피해에 관여하는 특수 상태를 확인한다.
        }
        return true; // 이전에 구한 첫 행동을 재사용한다.
    }
    static void RouteCorners(int cell,Color hue) // 색과 모양으로 출발지와 예상 도착지를 강조한다.
    {
        var box=Tile(cell); // 한 칸을 벗어나지 않게 표시한다.
        for(int i=0;i<4;i++) // 네 모퉁이에 두 획으로 된 표시를 하나씩 놓는다.
        {
            float x=i%2==0?box.x+3:box.xMax-20,y=i<2?box.y+3:box.yMax-16; // 인접한 두 칸의 표식이 겹치지 않게 한다.
            float left=i%2==0?x:x+13,top=i<2?y:y+9; // 가로와 세로가 모서리에서 맞닿게 한다.
            Fill(new Rect(x-1,top-1,19,6),navy);Fill(new Rect(left-1,y-1,6,15),navy); // 중립 타일에서도 구별되도록 외곽선을 그린다.
            Fill(new Rect(x,top,17,4),hue);Fill(new Rect(left,y,4,13),hue); // 착지 칸의 안쪽은 비워 유닛이 보이게 한다.
        }
    }
    static void RouteArrow(int from,int to,Color hue) // 서로 맞닿은 두 칸 사이에 짧은 화살표를 놓는다.
    {
        if(from==to || Board.Distance(from,to)!=1)return; // 대기하거나 교대 때문에 멀어진 칸을 직선으로 잇지 않는다.
        var a=Tile(from).center;var b=Tile(to).center;var delta=b-a; // 방향과 중간 지점을 얻는다.
        var pivot=(a+b)*.5f+(delta.x==0?new Vector2(-49,0):new Vector2(0,-9)); // 세로 이동은 공격력 숫자를 비켜 왼쪽으로 보낸다.
        var saved=GUI.matrix; // 현재 창의 해상도 변환을 유지한다.
        GUI.matrix=saved*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one); // 진영과 관계없이 목적지 쪽을 가리킨다.
        var rect=new Rect(-30,-30,60,60);PushArrow(rect,navy,10);PushArrow(rect,hue,5); // 어두운 테두리와 색상을 겹쳐 방향을 분명히 한다.
        GUI.matrix=saved; // 손패와 도움말이 함께 기울어지지 않도록 복원한다.
    }
    static string Square(int cell)=>Board.X(cell)+", "+Board.Y(cell); // 기획서의 열과 행을 모두 1부터 표시한다.
    void PathHint(List<Unit> view,Unit ghost) // 배치 중 아군이나 적을 가리키거나 유효한 칸에 카드를 끌 때만 표시한다.
    {
        if(Event.current.type!=EventType.Repaint || InFlight || game.Locked || draft!=null || drag>=0 && ghost==null)return; // 전투 재생, 정지, 불법 배치에서는 잘못된 예고를 생략한다.
        var mouse=BattlePointer;int index=-1; // 가리킨 소환수를 찾아 배치 사본의 인덱스를 구한다.
        for(int i=0;i<view.Count;i++) // 교란된 가상 배치도 칸 대신 고유 번호로 추적한다.
        {
            if(ghost==null?Tile(view[i].Cell).Contains(mouse):!view[i].Enemy && view[i].PlanId==ghost.PlanId){index=i;break;} // 첫 일치 대상 하나만 사용한다.
        }
        if(index<0)return; // 빈칸과 배치 시 제거된 소환수에는 경로가 없다.
        if(!SameFormation(view,index)) // 배치가 바뀔 때에만 가상의 전투를 첫 한 주기 이내로 실행한다.
        {
            prediction=FirstAction.Predict(view,index,game.Turn%2==0,game.Tier(SummonTrait.Guard)==2,game.EvadeSeed); // 실제 선행 진영과 재생 조건을 동일하게 전달한다.
            priorGame=game;priorTurn=game.Turn;priorView=view;priorIndex=index; // 다음 프레임에서 비교할 상태를 저장한다.
        }
        var p=prediction;bool attack=p.Result==FirstAction.Outcome.Attack,moving=p.Result==FirstAction.Outcome.Move; // 예측 종류에 맞는 그림과 문구를 선택한다.
        var hue=attack?new Color(1,.4f,.28f):new Color(.3f,1,.81f); // 공격은 주홍색, 이동은 민트색으로 통일한다.
        RouteCorners(p.Start,gold); // 선택한 소환수의 배치 칸을 나타낸다.
        bool swap=p.Start!=p.Before || p.Before!=p.Origin; // 이전 차례나 자신의 스킬로 위치 교환이 일어나는지 확인한다.
        if(swap){RouteCorners(p.Origin,gold);RouteArrow(p.Start,p.Before,gold);RouteArrow(p.Before,p.Origin,gold);} // 교대 경로와 이후 행동을 다른 색으로 그린다.
        if(attack || moving) // 공격 대상이나 유효한 한 칸 이동을 표시한다.
        {
            int goal=attack?p.Hit:p.End;RouteCorners(goal,hue);RouteArrow(p.Origin,goal,hue); // 판정 시점의 실제 대상 칸까지 연결한다.
            if(attack)Art("Icon/Attack",new Rect(Tile(goal).center.x-12,Tile(goal).y+8,24,24),ScaleMode.ScaleToFit); // 색상 외에 검 아이콘으로 공격을 구별한다.
        }
        bool en=prefs.English;float x=mouse.x<640?6:1158; // 카드 상세 패널 반대쪽 관중석 여백에 안내한다.
        var panel=new Rect(x,186,116,166);Fill(panel,gold); // 제한된 공간에서 전장을 가리지 않는 금테를 만든다.
        Fill(new Rect(x+1,187,114,164),new Color(.024f,.065f,.17f,.96f)); // 밝은 관중석에서도 읽기 쉬운 남색을 사용한다.
        var previous=GUI.contentColor;GUI.contentColor=gold;Label(new Rect(x+3,190,110,26),en?"First action":"첫 행동 예측",14); // 전체 전투를 예측하는 안내가 아님을 알린다.
        GUI.contentColor=Color.white;Label(new Rect(x+4,219,108,24),ShortUnit(view[index]),13); // 실제 연출과 같은 카드 명칭을 쓴다.
        string action=attack?(en?"Attack":"공격"):moving?(en?"Move":"이동"):p.Result==FirstAction.Outcome.Defeated?(en?"Defeated":"행동 전 쓰러짐"):p.Result==FirstAction.Outcome.Finished?(en?"Battle ends":"전투 종료"):(en?"Wait":"대기"); // 이동할 수 없는 경우도 구분한다.
        GUI.contentColor=attack || moving?hue:gold;Label(new Rect(x+3,246,110,28),action,15); // 화살표와 같은 색으로 행동을 안내한다.
        GUI.contentColor=Color.white;string detail=attack?ShortUnit(p.Target):swap?(en?"Swap":"위치 교환"):moving?(en?"One tile":"한 칸 이동"):(en?"No route":"이동 없음"); // 공격은 실제 대상 이름을 함께 표시한다.
        Label(new Rect(x+3,273,110,24),detail,13); // 원래 위치에서 옮겨갈 대상도 구분한다.
        Label(new Rect(x+2,297,112,25),attack?(prefs.English?"HP  -":"체력  -")+p.Damage:swap?"("+Square(p.Origin)+")":"("+Square(p.Start)+")",14); // 초과분을 뺀 피해량이나 행동 시점의 시작 좌표를 표시한다.
        string dest=attack || moving?(en?"At ":"목표 ")+"("+Square(attack?p.Hit:p.End)+")":""; // 타격과 이동이 실제로 발생하는 칸을 기록한다.
        Label(new Rect(x+3,322,110,23),dest,12);GUI.contentColor=previous; // 이후 다른 창의 글자색을 보존한다.
    }
}
