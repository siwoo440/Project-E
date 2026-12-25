using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 23일차 기능을 검증한다.
{
    static void Day23() // 일반전과 보스 진행 및 저장 복구 검증 결과를 확인한다.
    {
        var p=new Profile();p.Award("A",1,1);p.Award("B",1,1);Expect(p.Award("A",1,1)==0 && p.Gold==100,"지급 재호출"); // 직전 이외의 정산도 거부한다.
        p=new Profile(); // 새 슬롯에서 모든 경기를 시작한다.
        for(int stage=1;stage<=4;stage++) // 각 스테이지의 전투 흐름을 확인한다.
        {
            if(stage==4){p.Change(Card.Get("N-02"),-1);p.Change(Card.Get("N-03"),1);p.Change(Card.Get("EX-02"),-1);p.Change(Card.Get("R-01"),1);} // 보스로 가기 전 얻은 두 장을 사용한다.
            var rng=new System.Random(42); // 배치 전략을 반복 재현한다.
            Match m=null; // 위쪽과 아래쪽 전방을 번갈아 공략한다.
            for(int style=0;style<160;style++) // 여러 정상 배치로 클리어 가능한지 확인한다.
            {
            m=Match.Create(p,stage); // 해금된 스테이지를 시작한다.
            while(!m.Finished) // 한 경기의 모든 턴을 처리한다.
            {
                var positions=new[]{2,9,16,23}.OrderBy(x=>rng.Next()).ToArray(); // 각 배치의 우선 행을 결정한다.
                foreach(int cell in positions.Concat(positions.Select(x=>x-1))) // 앞쪽 빈칸부터 카드를 낸다.
                {
                    int i=m.Hand.Held.IndexOf(m.Hand.Held.Where(c=>c.Cost<=m.Mp).OrderBy(c=>style%4==0?c.Cost:style%4==1?-c.Attack:style%4==2?0:rng.Next()).FirstOrDefault());if(i>=0)m.Place(i,cell); // 낼 수 있는 카드가 있을 때만 사용한다.
                }
                m.Confirm();while(m.Fight.Act()){}m.Next(); // 전투 종료와 정산을 반복한다.
            }
            if(m.Result==1)break; // 승리 가능한 배치를 찾으면 종료한다.
            }
            System.Console.WriteLine("Stage "+stage+" turn "+m.Turn+" HP "+m.AllyHp+"/"+m.EnemyHp); // 스테이지 난이도 점검용 결과를 남긴다.
            Expect(m.Result==1,"단계별 승리 "+stage);p.Award(m.Attempt,m.Result,stage); // 이긴 뒤에만 다음 스테이지로 넘어간다.
        }
        p.Change(Card.Get("R-01"),-1);p.Change(Card.Get("EX-02"),1);Expect(Match.Create(p,2).Deck.Any(c=>c.Art=="N-03"),"덱 변경"); // 변경한 편성으로 재도전한다.
    }
}
