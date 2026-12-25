using System.Globalization; // 한국어와 영어에서 같은 소수점 규칙을 쓴다.
using UnityEngine; // 검수 화면에서 게임의 실제 버튼과 프레임을 사용한다.

public sealed partial class Arena // 로비의 별도 단축키로만 밸런스 검수 표를 연다.
{
    BalanceSummary[] balanceRows;int balanceFirstSeed; // 한 번 계산한 기록을 보관해 화면 갱신 시 전투가 되풀이되지 않게 한다.
    const int BalanceSeeds=12; // 시드 열두 개와 전술 세 가지로 각 조건을 서른여섯 번 실행한다.
    void InspectBalance(int firstSeed) // 선택한 시드 구간에서 같은 조건의 두 덱을 대조한다.
    {
        balanceFirstSeed=firstSeed;balanceRows=BalanceSimulator.Summarize(BalanceSimulator.Run(BalanceSeeds,firstSeed)); // 실제 저장이나 사용자 덱을 넘기지 않고 계산한다.
        screen="Balance"; // 검수 표로 전환한다.
    }
    bool BalanceShortcut() // 로비와 검수 표에서만 F8을 처리한다.
    {
        var input=Event.current; // 키 입력이 있는 프레임만 전환을 시도한다.
        if(draft==null && (screen=="Lobby" || screen=="Balance") && prefs.Keys.Matches(ControlAction.Balance,InputKey(input.type,input.button,input.keyCode))) // 설정 중이거나 플레이 중에는 입력을 건드리지 않는다.
        {
            if(screen=="Lobby")InspectBalance(42);else screen="Lobby"; // 처음에는 기준 시드로 열고 다시 누르면 로비로 돌아간다.
            input.Use(); // 같은 입력이 다른 메뉴에 전해지지 않게 한다.
        }
        if(screen!="Balance")return false; // 평소 로비에서는 버튼이나 표를 그리지 않는다.
        ShowBalance();return true; // 기본 메뉴보다 먼저 검수 결과만 표시한다.
    }
    void ShowBalance() // 같은 스테이지의 두 덱을 나란한 행으로 표시한다.
    {
        bool en=prefs.English;var culture=CultureInfo.InvariantCulture; // 번역과 수치 형식을 고정한다.
        Art("Campus",new Rect(0,0,1280,720));Art("Frame/Archive",new Rect(17,0,1246,720)); // 도감과 동일한 바탕과 장식 테두리를 쓴다.
        Label(new Rect(135,36,1010,71),en?"Combat lab   /   Automated matches":"전투 검수   /   자동 경기 비교",28); // 실제 사용자 통계와 구별한다.
        string range=balanceFirstSeed+" – "+(balanceFirstSeed+BalanceSeeds-1); // 현재 시드의 양쪽 경계를 표시한다.
        Ink(new Rect(83,115,1114,45),en?"Seeds "+range+"    ·    3 tactics    ·    36 matches per deck and stage":"난수 시드 "+range+"    ·    배치 전술 3개    ·    경기별 덱당 36판",18); // 표본 규모를 먼저 알린다.
        string[] headers=en?new[]{"Stage","Deck","W / D / L","Win rate","Turns","HP left","Awakened"}:new[]{"경기","편성","승 / 무 / 패","승리 비율","평균 턴","남은 HP","각성 경기"}; // 열마다 같은 수치를 표시한다.
        var left=new[]{72,254,377,580,873,985,1093,1207}; // 열의 왼쪽 경계와 마지막 오른쪽 경계를 한 번만 정한다.
        Fill(new Rect(72,167,1135,43),navy); // 헤더와 결과 영역을 색상으로 구분한다.
        for(int i=0;i<headers.Length;i++)Label(new Rect(left[i],167,left[i+1]-left[i],43),headers[i],17); // 열 이름을 중앙 정렬한다.
        for(int i=0;i<balanceRows.Length;i++) // 일반전 두 곳과 보스의 결과 여섯 줄을 출력한다.
        {
            var row=balanceRows[i];var y=211+i*52; // 같은 경기의 두 편성을 연속 표시한다.
            var color=row.Expanded?new Color(.055f,.47f,.39f):new Color(.10f,.32f,.71f); // 기본 덱과 혼합 덱을 색과 이름으로 구별한다.
            Fill(new Rect(72,y,1135,51),i%2==0?new Color(.82f,.87f,.96f,.52f):new Color(.84f,.93f,.86f,.50f)); // 두 덱의 행에 은은한 바탕색을 둔다.
            string deckName=row.Expanded?(en?"Mixed":"혼합 덱"):(en?"Starter":"기본 덱"); // 영문에 맞는 짧은 문자열을 선택한다.
            string[] values={Match.Names[row.Stage-1],deckName,row.Wins+" / "+row.Draws+" / "+row.Losses,"",row.MeanTurns.ToString("0.0",culture),row.MeanHp.ToString("0.0",culture),row.Stage==4?row.Awakened.ToString():"—"}; // 카이전 외의 각성은 해당 없음으로 둔다.
            for(int col=0;col<values.Length;col++)if(col!=3)Ink(new Rect(left[col],y,left[col+1]-left[col],51),values[col],17); // 승률 이외의 수치를 같은 행 중심에 놓는다.
            Fill(new Rect(593,y+18,176,15),new Color(.12f,.16f,.25f,.13f)); // 100퍼센트 기준 폭을 보인다.
            if(row.Wins>0)Fill(new Rect(593,y+18,(float)(176*row.WinRate/100),15),color); // 승리한 비율만큼만 막대를 채운다.
            Ink(new Rect(771,y,96,51),row.WinRate.ToString("0.0",culture)+"%",17); // 막대에 대응하는 실제 값을 표시한다.
        }
        string note=en?"Mixed deck = 8 starter cards + 12 welcome cards. Simulations use no player saves.":"혼합 덱은 기본 8장과 입학 선물 7종 12장을 사용합니다. 검수 결과는 저장되지 않습니다."; // 두 덱의 차이와 저장 분리를 안내한다.
        Ink(new Rect(72,530,1135,46),note,17); // 결과 표 아래에 사용한 편성 조건을 남긴다.
        if(Button(new Rect(102,596,310,62),"",19))screen="Lobby"; // 기존 버튼으로도 로비에 돌아간다.
        Label(new Rect(147,596,123,62),en?"Lobby":"로비",19); // 단축키 그림을 위한 공간을 남긴다.
        KeyPicture(new Rect(272,606,65,42),prefs.Keys.Get(ControlAction.Balance)); // 새 검수 키를 버튼에 표시한다.
        if(Button(new Rect(482,596,310,62),en?"First sample":"첫 표본",19))InspectBalance(42); // 원래 시드로 동일 결과를 재확인한다.
        if(Button(new Rect(861,596,310,62),en?"Next sample":"다음 표본",19))InspectBalance(balanceFirstSeed+BalanceSeeds); // 중복되지 않는 다음 구간을 계산한다.
    }
}
