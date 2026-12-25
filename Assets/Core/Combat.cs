using System.Collections.Generic; // 탐색할 빈칸을 순서대로 보관한다.
using System.Linq; // 전방 유닛부터 순서를 계산한다.
public sealed partial class Combat // 자동 전투 한 턴의 진행을 관리한다.
{
    public readonly List<Unit> Units; // 이번 턴에 사용할 유닛을 보관한다.
    public bool EnemyFirst; public Combat(IEnumerable<Unit> units,bool enemyFirst=false,int evadeSeed=325){Units=units.ToList();EnemyFirst=enemyFirst;random=new System.Random(evadeSeed);} // 준비 단계에서 만든 상태를 받는다.
    public IEnumerable<Unit> Order() // 한 주기 동안의 행동 순서를 고정한다.
    {
        var teams=Units.OrderBy(u=>u.Enemy?Board.X(u.Cell):-Board.X(u.Cell)).ThenBy(u=>Board.Y(u.Cell)).ToLookup(u=>u.Enemy); // 각 진영의 전방과 행 순서로 정렬한다.
        var a=teams[EnemyFirst].ToArray(); var b=teams[!EnemyFirst].ToArray(); // 사망으로 인한 순서 변경을 막는다.
        for(int i=0;i<a.Length || i<b.Length;i++) // 각 진영에서 한 기씩 번갈아 선택한다.
        {
            if(i<a.Length) yield return a[i]; // 선행 진영을 선택한다.
            if(i<b.Length) yield return b[i]; // 후행 진영을 선택한다.
        }
    }
    public static IEnumerable<int> Neighbors(int cell,bool enemy) // 앞·위·아래·뒤의 우선순위를 유지한다.
    {
        int x=Board.X(cell),y=Board.Y(cell),d=enemy?-1:1; // 진영별 정면 방향을 구한다.
        return new[]{Board.Cell(x+d,y),Board.Cell(x,y-1),Board.Cell(x,y+1),Board.Cell(x-d,y)}.Where(p=>p>=0); // 전장 바깥을 제외한다.
    }
    public bool Step(Unit actor) // 가장 가까운 공격 가능한 칸으로 한 칸 이동한다.
    {
        var visited=new HashSet<int>(Units.Select(u=>u.Cell)); // 점유 칸을 통과하지 못하게 한다.
        var queue=new Queue<int>(); int[] first=new int[Board.Count]; // 경로별 첫 이동을 저장한다.
        queue.Enqueue(actor.Cell); // 현재 칸부터 거리 순으로 탐색한다.
        while(queue.Count>0) // 갈 수 있는 칸이 남아 있는지 확인한다.
        {
            int at=queue.Dequeue(); // 최단 거리 후보를 가져온다.
            if(Units.Any(u=>u.Enemy!=actor.Enemy && !u.Hidden && Board.Distance(at,u.Cell)<=1)) // 공격 가능한 위치인지 검사한다.
            {
                if(at==actor.Cell) return false; // 이미 적과 인접했다면 멈춘다.
                actor.Cell=first[at]; return true; // 첫 칸까지만 전진한다.
            }
            foreach(int next in Neighbors(at,actor.Enemy)) // 가까운 이웃부터 확인한다.
            {
                if(!visited.Add(next)) continue; // 이미 지나간 곳을 제외한다.
                first[next]=at==actor.Cell?next:first[at]; queue.Enqueue(next); // 첫 방향을 유지한 채 경로를 늘린다.
            }
        }
        return false; // 경로가 없으면 제자리에 머문다.
    }
}
