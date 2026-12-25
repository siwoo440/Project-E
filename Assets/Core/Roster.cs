using System.Linq; // 편성 종류와 수량을 셈한다.
public sealed partial class Match // 덱 순서에 맞춘 편성 정보를 계산한다.
{
    public Card[] Deck {get;private set;} // 전투 시작 당시의 편성을 고정한다.
    public int TraitCount(SummonTrait trait) => Deck.Count(c=>c.Trait==trait); // 손패와 무덤으로 이동해도 입장 시 구성만 집계한다.
    public int InDeck(Card card) => Deck.Count(c=>c==card); // 편성한 장수를 센다.
    public int OnBoard(Card card) => (Locked?Fight.Units:Plans).Count(u=>!u.Enemy && (u.Card==card || (card.Art=="EX-01" && u.Card.Art=="EX-07"))); // 아군 배치 수만 센다.
}
