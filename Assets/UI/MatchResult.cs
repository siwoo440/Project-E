using UnityEngine; // 턴과 경기의 결과를 구별해 표시한다.
public sealed partial class Arena // 경기 정산과 이후 이동을 한 패널에서 처리한다.
{
    void ShowTurnSummary(Rect next) // 게임이 끝나지 않은 턴에는 소환사의 피해만 알려 준다.
    {
        bool en=prefs.English; // 현재 메뉴에 적용된 언어를 사용한다.
        string damage=game.Delta==0?(en?"No damage":"체력 변화 없음"):(game.Delta>0?(en?"Enemy HP":"상대 체력"):(en?"Ally HP":"아군 체력"))+"  −"+Mathf.Abs(game.Delta); // 동점인 턴을 아군 피해 0으로 표시하지 않는다.
        Art("Control/Tab",new Rect(310,459,660,48)); // 전장과 손패 사이의 안내 띠를 유지한다.
        Label(new Rect(320,462,612,40),"턴 결과   ·   "+damage,18); // 최종 정산 전에는 골드 보상을 노출하지 않는다.
        if(Button(next,"다음 턴"))NextWithDraw(); // 턴을 넘긴 뒤 실제로 늘어난 손패만 뒤집어 보여 준다.
    }
    void FinalSide(Rect box,string name,int hp,bool right) // 양쪽 소환사의 초상과 최종 체력을 비교한다.
    {
        Art("Control/ListRow",box); // 체력 표시가 배경에 묻히지 않도록 한다.
        float iconX=right?box.xMax-99:box.x+6,center=right?box.center.x-40:box.center.x+40; // 좌우 대칭으로 얼굴과 정보를 정렬한다.
        var icon=new Rect(iconX,box.y+4,94,94);if(right)RivalFace(game.Stage,icon);else Art("Portrait/Lumi",icon,ScaleMode.ScaleToFit); // 전투 중 사용했던 소환사 초상을 재사용한다.
        Ink(new Rect(center-99,box.y+11,198,38),name,17); // 긴 상대 이름도 숫자와 분리해 표시한다.
        Art("Icon/HP",new Rect(center-42,box.y+56,29,29)); // 소환사 체력 하트를 그린다.
        Ink(new Rect(center-12,box.y+48,58,44),hp.ToString(),24); // 정산이 끝난 뒤의 남은 체력을 표시한다.
    }
    string OutcomeHint() // 결과에 따라 다음 진행 방법을 설명한다.
    {
        bool en=prefs.English; // 경기 메뉴 언어를 판별한다.
        if(game.FirstClear && game.Stage==Match.Names.Length)return en?"Act 1 cleared   ·   All matches won":"1막 완료   ·   모든 경기에서 승리했습니다."; // 최종 보스의 첫 승리로 완료 상태를 알린다.
        if(game.FirstClear)return (en?"Unlocked   ·   ":"다음 경기 해금   ·   ")+Match.Names[game.Stage]; // 해금한 실제 경기 이름을 표시한다.
        if(game.Result==0)return en?"Draw   ·   No rewards":"동점으로 종료   ·   지급되는 보상이 없습니다."; // 무승부 보상 규칙을 구분한다.
        if(game.Result<0)return en?"Adjust your deck or try again.":"덱을 다시 편성하거나 같은 경기에 재도전하세요."; // 패배 시 가능한 다음 동작을 설명한다.
        return en?"Repeat victory   ·   First-win bonuses already claimed":"재승   ·   첫 승리 보상은 이미 받았습니다."; // 재승과 첫 보상을 구분한다.
    }
    void ShowFinalRewards() // 기존 보상 기록 함수로 정확히 한 번 저장한 뒤 이동할 수 있게 한다.
    {
        if(!game.Saved && saveError=="")Record(); // 첫 결과 진입 시에만 자동 저장을 시도한다.
        bool en=prefs.English; // 현재 적용한 언어로 표시한다.
        Fill(new Rect(0,0,1280,720),new Color(.018f,.045f,.14f,.72f)); // 전장과 결과판의 대비를 높인다.
        Art("Frame/Archive",new Rect(230,36,820,648)); // 화면 중앙에 전투를 마무리하는 패널을 놓는다.
        string result=game.Result==0?"무승부":game.Result<0?"패배":game.FirstClear?(en?"First victory":"첫 승리"):"승리"; // 첫 승리인 경우만 별도 제목을 붙인다.
        Label(new Rect(334,67,612,60),result+"      ·      TURN "+game.Turn,29); // 승패와 총 진행 턴 수를 확인한다.
        FinalSide(new Rect(279,162,332,104),"루미",game.AllyHp,false); // 플레이어의 최종 체력을 표시한다.
        FinalSide(new Rect(669,162,332,104),Match.Names[game.Stage-1],game.EnemyHp,true); // 현재 경기의 상대 소환사 체력을 표시한다.
        Ink(new Rect(611,179,58,69),"VS",18); // 두 진영을 구분한다.
        Ink(new Rect(283,268,714,53),OutcomeHint(),19); // 해금과 패배, 재승 안내를 표시한다.
        Fill(new Rect(287,324,706,2),new Color(.74f,.55f,.27f,.62f)); // 경기 정보와 보상 정보를 분리한다.
        Art("Control/ListRow",new Rect(280,345,720,88)); // 획득한 재화를 보유량과 구분한다.
        Art("Control/Tab",new Rect(291,356,196,65)); // 실제 지급 내역의 제목을 강조한다.
        Label(new Rect(292,356,179,65),en?"Rewards":"획득 보상",19); // 현 경기에서 지급된 내역만 표시한다.
        if(game.AddedCard!=null)Art("Units/"+game.AddedCard.Art,new Rect(490,350,85,77),ScaleMode.ScaleToFit); // 지정 카드는 이름 옆에 원화를 함께 보여 준다.
        float x=game.AddedCard!=null?574:488; // 원화가 없는 경우 금액을 가운데에 둔다.
        RewardLine(new Rect(x,354,983-x,70),game.Gain,game.AddedSeals,game.AddedCard,21); // 실제 늘어난 골드·인장·지정 카드만 표시한다.
        Ink(new Rect(376,441,162,59),en?"Balance":"현재 보유",19); // 지급 내역과 누적 보유량을 구분한다.
        RewardEntry(557,new Rect(0,441,0,59),184,"Gold",profile.Gold.ToString(),20); // 잔액이 0이어도 보유량을 표시한다.
        RewardEntry(763,new Rect(0,441,0,59),141,"Seal",profile.Seals.ToString(),20); // 인장 잔액도 같은 기준으로 표시한다.
        if(!game.Saved) // 저장 실패 시 결과를 유지하고 다음 화면으로 보내지 않는다.
        {
            Ink(new Rect(284,501,712,46),en?"Save failed. Retry to keep these rewards.":"저장하지 못했습니다. 보상을 유지하려면 다시 저장하세요.",17); // 재시도에 보상 중복이 없음을 안내한다.
            if(Button(new Rect(482,556,316,76),en?"Retry save":"다시 저장",21))Record(); // 이미 계산된 지급 내역으로 다시 저장한다.
            return; // 저장 성공 전에는 재도전과 로비 이동을 제한한다.
        }
        Ink(new Rect(462,497,356,42),en?"Saved":"저장 완료",16); // 현재 결과가 저장되었음을 알린다.
        bool next=game.Result>0 && CanEnterStage(game.Stage+1); // 다음 스테이지와 출전용 덱을 모두 검사한다.
        float width=next?173:220,left=next?274:294; // 다음 경기 버튼이 없을 때 나머지 세 개를 가운데 맞춘다.
        if(Button(new Rect(left,553,width,76),"로비",18)){screen="Lobby";previewStage=0;return;} // 결과를 저장한 뒤 로비로 복귀한다.
        if(Button(new Rect(left+width+13,553,width,76),"덱 편성",18)){selectedStage=game.Stage;screen="Deck";return;} // 직전 경기의 덱을 보완한다.
        if(Button(new Rect(left+2*(width+13),553,width,76),"재도전",18)){selectedStage=game.Stage;OpenGame();return;} // 새 시도로 재시작한다.
        if(next && Button(new Rect(left+3*(width+13),553,width,76),"다음 경기",18)){selectedStage=game.Stage+1;OpenGame();} // 해당 스테이지의 실제 해금 여부를 재검사하고 이동한다.
    }
}
