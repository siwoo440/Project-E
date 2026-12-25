using System.Linq; // 편성 종류와 수량을 셈한다.
public sealed partial class Match // 덱 순서에 맞춘 편성 정보를 계산한다.
{
    public Card[] Deck {get;private set;} // 전투 시작 당시의 편성을 고정한다.
    public Card[] Slots(int page) => Deck.Distinct().OrderByDescending(c=>OnBoard(c)>0).Skip(page*4).Take(4).ToArray(); // 한 화면에 네 종씩 보여 준다.
    public int InDeck(Card card) => Deck.Count(c=>c==card); // 편성한 장수를 센다.
    public int OnBoard(Card card) => (Locked?Fight.Units:Plans).Count(u=>!u.Enemy && (u.Card==card || (card.Art=="EX-01" && u.Card.Art=="EX-07"))); // 아군 배치 수만 센다.
}
