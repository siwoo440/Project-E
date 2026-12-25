using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 15일차 기능을 검증한다.
{
    static void Day15() // 새 게임과 이어하기 흐름 연결 결과를 확인한다.
    {
        var p=new Profile(); // 첫 승리와 패배 및 재도전을 재현한다.
        foreach(bool win in new[]{false,true,true}) // 고의 패배 후 같은 스테이지를 두 번 이긴다.
        {
            var hand=new Hand(Hand.Starter(),8);hand.Start();var m=new Match(hand);m.Enemies(); // 매번 새 도전으로 생성한다.
            while(!m.Finished) // 승패가 결정될 때까지 진행한다.
            {
                if(win) foreach(int cell in new[]{9,16,2,23,8}) // 전방부터 가능한 카드를 놓는다.
                {
                    int i=hand.Held.FindIndex(c=>c.Cost<=m.Mp);if(i>=0) m.Place(i,cell); // 마나를 넘지 않는 카드만 배치한다.
                }
                m.Confirm();while(m.Fight.Act()){} m.Settle();m.Next(); // 전투 결과와 다음 턴을 연결한다.
            }
            Expect(m.Result==(win?1:-1),"실전 결과");p.Award(m.Attempt,m.Result,1); // 도전별 정산을 확인한다.
        }
        Expect(p.Gold==110 && p.FirstCards==1,"반복 승리"); // 첫 보상은 한 번만 지급한다.
    }
}
