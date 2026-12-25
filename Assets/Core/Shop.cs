using System; // 팩의 확률 추첨과 인수 검사를 수행한다.
using System.Linq; // 현재 진영과 등급에 맞는 소환수를 찾는다.
using System.IO; // 구매 저장 실패를 처리한다.
using System.Globalization; // 표시 언어와 관계없이 동일한 소수점 기호를 쓴다.

public enum ShopGoods { Normal, Rare, Pack, TeamPack, Seal, SuperRare, Legendary } // 단품과 팩 및 인장 교환을 분리한다.
public sealed class ShopOffer // 구매를 검토할 당시의 상품과 가격을 고정한다.
{
    static readonly string[] Grades=CardCatalog.Grades; // 카드 검사와 추첨에 같은 등급 순서를 사용한다.
    static readonly int[] Weights={60,25,12,3}; // 기획서의 기본 카드 추첨 가중치를 사용한다.
    readonly Card[][] pool; // 등급별 후보를 한 번만 나눈다.
    readonly int weight; // 실제 후보가 있는 등급의 합산 가중치를 기록한다.
    readonly string owner; // 다른 프로필의 미확정 주문을 차단한다.
    readonly int serial,cycle; // 이전 결제와 이전 진열 상품을 구별한다.
    public readonly ShopGoods Goods; // 화면에서 선택한 상품 종류를 기록한다.
    public readonly Card Single; // 한 장을 확정 지급하는 경우에만 대상을 표시한다.
    public readonly int Gold,Seals; // 골드와 인장을 각각 별도 통화로 관리한다.
    public readonly string Faction,Odds; // 팩의 실제 후보와 확률을 화면에 제공한다.
    public string OddsAt(int i)=>pool[i].Length==0?null:(100.0*Weights[i]/weight).ToString("0.##",CultureInfo.InvariantCulture)+"%"; // 사용 가능한 등급의 실제 추첨 비율을 한곳에서 계산한다.
    public bool Team => Goods==ShopGoods.TeamPack || Goods==ShopGoods.Seal; // 선택한 진영에 따라 내용이 달라지는 상품을 구별한다.
    public int Quantity => Single==null?3:1; // 팩 한 개에는 세 장을 각각 추첨한다.
    public ShopOffer(Profile p,ShopGoods goods,int team=0) // 현재 선수의 진행에 맞춰 진열 상품을 만든다.
    {
        if(p==null || !Enum.IsDefined(typeof(ShopGoods),goods) || team<0 || team>=Profile.Factions.Length)throw new ArgumentException("상품 정보 오류"); // 비정상 분류와 인덱스를 거부한다.
        Goods=goods;owner=p.Id;serial=p.ShopOrders;cycle=p.ShopCycle; // 구매할 수 있는 진열 주기와 차례를 기록한다.
        Gold=goods==ShopGoods.Normal?50:goods==ShopGoods.Rare?120:(goods==ShopGoods.Pack || goods==ShopGoods.SuperRare)?300:goods==ShopGoods.TeamPack?500:0; // 일반 카드와 팩 가격표를 적용한다.
        Seals=goods==ShopGoods.Seal?1:goods==ShopGoods.Legendary?3:0;Faction=Team?Profile.Factions[team]:""; // 인장 전용 교환은 골드를 받지 않는다.
        var cards=Card.All.Where(c=>!Team || c.Faction==Faction).ToArray(); // 진영 팩과 교환품은 선택한 진영에서만 추린다.
        pool=Grades.Select(g=>cards.Where(c=>c.Rarity==g).ToArray()).ToArray(); // 현재 구현된 등급별 후보를 준비한다.
        weight=Enumerable.Range(0,Grades.Length).Sum(i=>pool[i].Length>0?Weights[i]:0); // 비어 있는 등급에는 추첨 확률을 할당하지 않는다.
        if(weight==0)throw new InvalidOperationException("상품 후보 없음"); // 빈 상품을 결제할 수 없도록 차단한다.
        if(goods!=ShopGoods.Pack && goods!=ShopGoods.TeamPack) // 확정 카드와 진영 교환품의 순환을 계산한다.
        {
            var picks=goods==ShopGoods.Normal?pool[0]:goods==ShopGoods.Rare?pool[1]:goods==ShopGoods.SuperRare?pool[2]:goods==ShopGoods.Legendary?pool[3]:cards.Where(c=>c.Rarity=="R" || c.Rarity=="N").ToArray(); // 인장 상품은 각 진영의 일반과 레어를 순환한다.
            if(picks.Length==0)throw new InvalidOperationException("단품 후보 없음"); // 후보가 없을 때 임의의 다른 등급을 판매하지 않는다.
            Single=picks[cycle%picks.Length]; // 세 경기씩 정산하면 다음 상품으로 교체한다.
        }
        Odds=string.Join("   ",Enumerable.Range(0,Grades.Length).Where(i=>pool[i].Length>0).Select(i=>Grades[i]+" "+OddsAt(i))); // 화면에 표시한 확률과 추첨 가중치를 일치시킨다.
    }
    public static ShopGoods[] Stock() => ((ShopGoods[])Enum.GetValues(typeof(ShopGoods))).Where(g=>g!=ShopGoods.SuperRare || Card.All.Any(c=>c.Rarity=="SR")).ToArray(); // 현재 데이터에 있는 등급만 진열한다.
    public bool Locked(Profile p) => (Team && p.Unlocked<3) || (Goods==ShopGoods.Legendary && p.Unlocked<5); // 열정관 실습전 후 진영 상품을 열고 카이전 승리 후 전설을 연다.
    public bool CanBuy(Profile p) => p.Id==owner && p.ShopOrders==serial && p.ShopCycle==cycle && serial<int.MaxValue && !Locked(p) && p.Gold>=Gold && p.Seals>=Seals; // 구버전 주문과 재화 부족을 모두 차단한다.
    internal Card Roll(Random random) // 결제가 허용된 상품에서 카드 한 장을 고른다.
    {
        if(Single!=null)return Single; // 단품에는 추첨을 사용하지 않는다.
        int number=random.Next(weight); // 유효한 가중치 범위에서 난수를 선택한다.
        for(int i=0;i<Grades.Length;i++) // 등급별 구간을 차례대로 검사한다.
        {
            if(pool[i].Length==0)continue; // 미구현 등급은 중복 추첨 없이 제외한다.
            number-=Weights[i]; // 검사한 등급의 구간 폭을 뺀다.
            if(number<0)return pool[i][random.Next(pool[i].Length)]; // 선택한 등급의 모든 카드에 균일한 기회를 부여한다.
        }
        throw new InvalidOperationException("잘못된 확률표"); // 잘못된 등급표에서 임의의 카드를 지급하지 않는다.
    }
}
public sealed class ShopReceipt // 구매 직후의 결과를 화면에 전달한다.
{
    public readonly Card[] Cards; // 당첨된 카드와 단품을 추첨 순서대로 보관한다.
    public readonly int[] Refund; // 각 카드의 초과 환산으로 돌려받은 골드를 기록한다.
    internal ShopReceipt(int size){Cards=new Card[size];Refund=new int[size];} // 구매 장수에 맞는 결과 공간을 만든다.
}
public sealed partial class Profile // 구매에 성공한 경우만 실제 프로필을 갱신한다.
{
    public int ShopOrders; // 이미 처리한 주문을 같은 화면에서 다시 받지 않는다.
    public int ShopCycle => Settled.Length/3; // 결과 보상을 처리한 세 경기마다 진열을 교체한다.
    public bool Buy(ShopOffer offer,string path,out ShopReceipt receipt) // 승인한 상품을 한 번만 결제하고 저장한다.
    {
        receipt=null; // 실패 시 카드가 지급된 것으로 표시하지 않는다.
        if(offer==null || !offer.CanBuy(this) || string.IsNullOrWhiteSpace(path))return false; // 잔액과 주문 유효성을 저장 직전에 다시 확인한다.
        var trial=(Profile)MemberwiseClone(); // 저장하기 전에는 원래 지갑과 보유량을 건드리지 않는다.
        trial.Cards=(string[])Cards.Clone();trial.Gold-=offer.Gold;trial.Seals-=offer.Seals;trial.ShopOrders++; // 사본에만 구매 금액과 순번을 반영한다.
        var result=new ShopReceipt(offer.Quantity); // 단품 또는 팩의 장수에 맞춰 결과를 만든다.
        var rng=new Random(unchecked(ShopOrders*397^Id.Aggregate(17,(n,ch)=>unchecked(n*31+ch)))); // 같은 프로필과 주문을 재시도해도 후보가 바뀌지 않는다.
        for(int i=0;i<offer.Quantity;i++) // 획득 카드마다 자동 환산 설정을 준수한다.
        {
            var card=offer.Roll(rng);result.Cards[i]=card;int prior=trial.Gold; // 지급과 환산 결과를 하나씩 비교한다.
            trial.Acquire(card);result.Refund[i]=trial.Gold-prior; // 기존 초과 카드는 유지하고 새 초과분만 환산한다.
            if(trial.Gold<0)return false; // 정수 범위를 넘어가는 잔액을 저장하지 않는다.
        }
        try{trial.Save(path);} // 직전 정상 저장을 보존하면서 주문 결과를 함께 기록한다.
        catch(Exception error)when(error is IOException || error is InvalidDataException || error is UnauthorizedAccessException || error is InvalidOperationException || error is ArgumentException || error is NotSupportedException){return false;} // 디스크 오류와 데이터 검증 실패에서는 원래 상태를 유지한다.
        Gold=trial.Gold;Seals=trial.Seals;Cards=trial.Cards;ShopOrders=trial.ShopOrders;receipt=result; // 검증된 저장과 같은 상태만 화면에 반영한다.
        return true; // 성공한 결제만 영수증을 연다.
    }
}
