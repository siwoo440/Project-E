using System; // 검증용 전투 경로의 예외를 보고한다.
public static class ReviewPath // 캡처와 회귀 검사에서 동일한 합법 배치 순서를 재현한다.
{
    static readonly string[][] route={ // 고정 셔플의 네 경기에서 실제 성공한 수순을 쓴다.
        new[]{"N-05:1 N-09:2 N-02:3 N-01:4"}, // 첫 훈련에서 마나 5를 사용한다.
        new[]{"N-02:1 N-01:3 EX-01:4","N-02:1 EX-01:3 EX-03:4","EX-03:1 R-08:3","N-05:1","N-02:1","N-01:1","R-08:1"}, // 열정관에서는 2행을 비운다.
        new[]{"N-02:1 N-01:2 EX-01:3","N-02:1 EX-01:2 EX-03:3","EX-03:1 R-08:2","N-05:1"}, // 성운관의 밀어내기에 대응한다.
        new[]{"N-02:4 N-01:2 EX-03:3","N-02:4 R-08:2 EX-01:3","EX-03:4 EX-01:2","N-05:4","N-02:4","N-01:4","R-08:4"} // 각성 뒤에도 보스 체력을 소진하는 경로를 사용한다.
    };
    public static Match Play(Profile p,int stage) // 기존의 공개 배치·정산 메서드만 사용한다.
    {
        var m=Match.Create(p,stage,true);if(!m.Hand.Ready)m.Hand.Start(); // 첫 교환을 생략하고 기본 드로우를 받는다.
        foreach(var turn in route[stage-1]) // 한 턴씩 차례대로 수행한다.
        {
            foreach(var action in turn.Split(' ')) // 카드별 배치를 요청한다.
            {
                var spec=action.Split(':');int i=m.Hand.Held.FindIndex(c=>c.Art==spec[0]); // 손에 있는 카드를 찾는다.
                if(!m.Place(i,Board.Cell(3,int.Parse(spec[1]))))throw new InvalidOperationException("배치 불가 "+action); // 잘못된 배치나 마나 초과는 검증 실패다.
            }
            m.Confirm();while(m.Fight.Act()){}m.Settle(); // 자동 전투와 결과 판정을 처리한다.
            if(m.Finished)break;m.Next(); // 종료되지 않았을 때만 새 턴에 진입한다.
        }
        if(m.Result<=0)throw new InvalidOperationException("경기 승리 실패 "+stage+" "+m.Turn+" "+m.AllyHp+"/"+m.EnemyHp); // 경로가 무효화되면 곧바로 보고한다.
        return m; // 결과 화면과 저장 검수에서 정산을 한 번 수행하도록 반환한다.
    }
}
