using System.Linq; // 보유량을 집계한다.
public sealed partial class Profile // 새로 얻은 중복 카드를 관리한다.
{
    public string[] Cards=StartingCollection(); // 20장 규정 덱을 유지하면서 신규 소환수 열두 기를 한 장씩 보유한다.
    public bool ConvertExtras=true; // 신규 초과 카드의 기본 환산을 활성화한다.
    public int Owned(Card c) => Cards.Count(id=>id==c.Id); // 실제 보유 수량을 센다.
    public void Acquire(Card c) // 보관하거나 환산한다.
    {
        if(ConvertExtras && Owned(c)>=Limit(c)) Gold+=c.Rarity=="SSR"?150:c.Rarity=="SR"?60:c.Rarity=="R"?25:10; // 이번에 들어온 초과분만 환산한다.
        else Cards=Cards.Concat(new[]{c.Id}).ToArray(); // 기존 보유량은 그대로 둔다.
    }
}
