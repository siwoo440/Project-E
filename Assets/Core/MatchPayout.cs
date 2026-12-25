public sealed partial class Match // 경기당 실제 지급한 보상을 저장 재시도와 분리해 보관한다.
{
    public bool Paid {get;private set;} // 무승부도 보상 판정을 한 번만 실행한다.
    public bool FirstClear {get;private set;} // 승리 직전의 해금 상태를 기억한다.
    public int AddedSeals {get;private set;} // 이번 경기에 늘어난 인장 개수다.
    public Card AddedCard {get;private set;} // 보유 수량이 실제로 늘어난 지정 카드만 표시한다.
    public void SetRewards(Profile player) // 최초와 재도전 및 무승부의 보상 산출을 한곳에서 처리한다.
    {
        if(!Finished || Paid)return; // 진행 중인 경기나 이미 계산한 경기에서는 재화를 지급하지 않는다.
        int gold=player.Gold,seals=player.Seals,count=player.Cards.Length,unlocked=player.Unlocked; // 지급 전의 자산과 진행도를 기억한다.
        player.Award(Attempt,Result,Stage); // 기존 지급 제한과 시도 식별자 검사를 그대로 적용한다.
        Gain=player.Gold-gold;AddedSeals=player.Seals-seals; // 보유 한도 초과로 자동 환산된 골드도 포함한다.
        if(player.Cards.Length>count)AddedCard=Card.Get(player.Cards[count]); // 덱에 지급된 새 카드의 실제 이름을 조회한다.
        FirstClear=player.Unlocked>unlocked; // 다음 경기가 처음 열린 경우만 첫 승리로 표시한다.
        Extra=AddedCard!=null?AddedCard.Name+" +1":AddedSeals>0?"인장 +"+AddedSeals:""; // 보조 화면에서 쓸 추가 보상도 실제 값에 맞춘다.
        Paid=true; // 저장이 실패해도 다시 보상 계산을 요청하지 않게 한다.
    }
}
