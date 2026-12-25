using System.Linq; // 같은 카드의 수량을 검사한다.
public sealed partial class Profile // 보유량과 덱에 넣은 수량을 분리한다.
{
    public string[] Deck=Hand.Starter().Select(c=>c.Id).ToArray(); // 초기에 20장 편성을 지급한다.
    public static int Limit(Card c) => c.Rarity=="SSR"?1:c.Rarity=="SR"?2:3; // 희귀도별 한도를 계산한다.
    public int Count(Card c) => Deck.Count(id=>id==c.Id); // 같은 카드가 몇 장인지 센다.
    public bool ValidDeck => Deck.Length==20 && Card.Valid(Card.All) && Card.All.Sum(Count)==20 && Card.All.All(c=>Count(c)<=Limit(c) && Count(c)<=Owned(c)); // 실제 보유량과 한도를 확인한다.
    public bool Change(Card c,int delta) // 한 번에 한 장씩 편성을 조정한다.
    {
        var list=Deck.ToList(); // 변경 전 저장값을 보존한다.
        if(delta>0 && list.Count<20 && Count(c)<Limit(c) && Count(c)<Owned(c))list.Add(c.Id); // 보유량 이내로 추가한다.
        else if(delta<0 && list.Contains(c.Id))list.RemoveAt(list.LastIndexOf(c.Id)); // 선택한 카드를 한 장 뺀다.
        else return false; // 허용되지 않은 명령을 거부한다.
        Deck=list.ToArray();return true; // 편집 결과를 적용한다.
    }
}
