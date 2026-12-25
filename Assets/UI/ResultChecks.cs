using UnityEngine; // 게임 내부 전용 결과 화면 검수 로그를 출력한다.
public sealed partial class Arena // 플레이어의 실제 저장에 접근하지 않고 보상 처리를 검증한다.
{
    void ResultCapture(string key) // 승리 외의 결과와 재저장 상황을 별도로 확인한다.
    {
        if(key!="ResultLoss" && key!="ResultDraw" && key!="ResultAgain" && key!="ResultRare" && key!="ResultTrial" && key!="ResultBossLoss" && key!="ResultEN" && key!="ResultSave" && key!="ResultTurn")return; // 기존 검수 장면을 보존한다.
        screen="Battle";prefs.English=key=="ResultEN"; // 같은 결과 패널의 영어 환경도 확인한다.
        selectedStage=key=="ResultRare"?3:key=="ResultTrial"?2:key=="ResultBossLoss" || key=="ResultEN"?4:1; // 지정 보상과 보스의 무보상 패배를 나눠 본다.
        profile=new Profile(); // 개인 진행과 분리된 프로필에서 경기별 해금을 재현한다.
        int prior=key=="ResultAgain"?1:selectedStage-1; // 재승 화면에서만 현재 경기의 첫 승리를 먼저 기록한다.
        for(int i=1;i<=prior;i++) // 실제로 이전 경기를 차례대로 이긴 뒤 보상을 지급한다.
        {
            var cleared=ReviewPath.Play(profile,i);cleared.SetRewards(profile); // 실제 게임의 지급 함수를 적용한다.
        }
        if(key=="ResultDraw") // 20턴 동점은 별도의 경계 조건 데이터로 시험한다.
        {
            game=Match.Create(profile,1);game.Turn=20;game.AllyHp=game.EnemyHp;game.Plans.Clear(); // 양쪽의 체력과 생존 수가 같은 마지막 턴을 만든다.
            game.Confirm();game.Settle(); // 무승부 판정과 무보상 조건을 검증한다.
        }
        else if(key=="ResultLoss" || key=="ResultBossLoss" || key=="ResultTurn") // 빈 전장을 확정하면 상대가 살아남아 소환사 체력을 깎는다.
        {
            game=Match.Create(profile,selectedStage); // 실제 적군 배치로 패배할 때까지 플레이한다.
            while(!game.Finished) // 턴 상한과 체력에 따라 정상적으로 종료한다.
            {
                game.Confirm();while(game.Fight.Act()){}game.Settle(); // 남은 소환수가 없는 실제 턴을 정산한다.
                if(key=="ResultTurn"){if(game.Finished || game.Delta>=0)throw new System.InvalidOperationException("중간 턴 결과 오류");return;} // 중간 턴 검수에서는 보상 기록을 호출하지 않는다.
                if(!game.Finished)game.Next(); // 종료한 경기는 추가 턴으로 넘기지 않는다.
            }
        }
        else game=ReviewPath.Play(profile,selectedStage); // 승리는 기존 실전 경로로만 재현한다.
        if(!game.Finished || !Record())throw new System.InvalidOperationException("경기 종료 또는 기록 실패"); // 정산되지 않은 경기의 허위 보상 표시를 막는다.
        int beforeGold=profile.Gold,beforeSeals=profile.Seals,beforeCards=profile.Cards.Length,settled=profile.Settled.Length; // 최초 지급 뒤 자산을 기록한다.
        game.Saved=false; // 보상을 계산한 뒤 저장만 다시 시도하는 상황을 재현한다.
        if(!Record() || profile.Gold!=beforeGold || profile.Seals!=beforeSeals || profile.Cards.Length!=beforeCards || profile.Settled.Length!=settled)throw new System.InvalidOperationException("경기 보상 중복 지급"); // 재저장으로 자산과 시도 횟수가 바뀌지 않아야 한다.
        int expected=key=="ResultLoss"?10:key=="ResultTrial"?100:key=="ResultEN"?225:key=="ResultAgain" || key=="ResultSave"?50:0; // 경기별 첫 승리, 재승, 패배, 무승부의 실제 금액을 비교한다.
        if(game.Gain!=expected || game.AddedSeals!=(key=="ResultTrial" || key=="ResultEN"?1:0))throw new System.InvalidOperationException("경기 재화 불일치"); // 화면에 표시하는 지급액을 검증한다.
        if((game.AddedCard==null?"":game.AddedCard.Art)!=(key=="ResultRare"?"R-01":key=="ResultSave"?"N-03":""))throw new System.InvalidOperationException("경기 지정 카드 불일치"); // 재승에서 첫 카드를 반복 지급하지 않는지 확인한다.
        if(key=="ResultSave"){game.Saved=false;saveError="저장 실패 · 다시 시도";} // 실패 안내 화면만 별도로 재현하고 실제 저장 장치는 건드리지 않는다.
        Debug.Log("Result OK "+key+" gain "+game.Gain+" seals "+game.AddedSeals+" first "+game.FirstClear+" retry unchanged"); // 검수한 보상 수치와 재시도 검사를 로그로 남긴다.
    }
}
