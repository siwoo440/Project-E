using System; // 임시 폴더 이름과 난수 재현에 필요한 기능을 사용한다.
using System.IO; // 구매 파일을 실제 플레이와 분리한다.
using System.Linq; // 카드별 당첨 결과와 지급량을 계산한다.

public static partial class Check // 상점 재화와 저장의 일치 여부를 검증한다.
{
    static void Day47() // 정상 주문과 거절 및 재시도를 확인한다.
    {
        string path=Path.Combine(Path.GetTempPath(),"ProjectE-Shop-"+Guid.NewGuid().ToString("N")+".xml"); // 이번 검사에서만 사용할 파일을 정한다.
        try // 실제 결제 성공을 저장과 복원까지 확인한다.
        {
            var p=new Profile();var basic=new ShopOffer(p,ShopGoods.Normal);ShopReceipt receipt; // 골드가 없는 새 계정을 만든다.
            Expect(!p.Buy(basic,path,out receipt) && receipt==null && p.ShopOrders==0 && !File.Exists(path),"잔액 부족"); // 재화가 없으면 저장도 하지 않는다.
            p.Gold=50;p.Save(path);int count=p.Cards.Length; // 1장 가격만큼만 충전한 상태를 저장한다.
            Expect(!p.Buy(basic,Path.Combine(path,"fail.xml"),out receipt) && p.Gold==50 && p.ShopOrders==0 && p.Cards.Length==count,"저장 오류 환불"); // 파일을 폴더로 사용할 수 없어도 원본을 지킨다.
            Expect(p.Buy(basic,path,out receipt) && p.Gold==10 && receipt.Refund[0]==10 && p.Cards.Length==count,"초과 단품 자동 환산"); // 이미 세 장 있는 기본 카드의 환산을 확인한다.
            p=Profile.Load(path);p.Gold=900;p.Seals=3; // 이전 주문과 진영 조건을 차례로 검사한다.
            Expect(!p.Buy(basic,path,out receipt) && !new ShopOffer(p,ShopGoods.Seal).CanBuy(p),"주문 재사용과 미해금"); // 결제 순번과 진영 해금 검사를 확인한다.
            p.ConvertExtras=false;var packet=new ShopOffer(p,ShopGoods.Pack); // 중복분 보관으로 모든 카드를 실제 지급한다.
            Expect(p.Buy(packet,path,out receipt) && receipt.Cards.Length==3 && p.Cards.Length==count+3 && p.Gold==600,"일반 팩"); // 세 장의 지급과 가격을 확인한다.
            p.Unlocked=3;var faction=new ShopOffer(p,ShopGoods.TeamPack,1); // 성운관 한 진영의 후보만 사용한다.
            Expect(p.Buy(faction,path,out receipt) && receipt.Cards.All(c=>c.Faction==Profile.Factions[1]) && p.Gold==100,"진영 팩"); // 다른 진영이 섞이지 않는지 확인한다.
            Expect(!new ShopOffer(p,ShopGoods.Legendary).CanBuy(p),"보스 미완료"); // 카이전 전에는 희귀 교환을 막는다.
            p.Unlocked=5;var legendary=new ShopOffer(p,ShopGoods.Legendary); // 카이전 이후 교환 가능한 전설을 선택한다.
            Expect(p.Buy(legendary,path,out receipt) && p.Seals==0 && receipt.Cards.Single().Rarity=="SSR" && p.Gold==100,"전설 인장 3개"); // 교환에 골드를 추가 차감하지 않는다.
            p=Profile.Load(path);p.Seals=1;var seal=new ShopOffer(p,ShopGoods.Seal,2); // 인장 한 개로 해류관 카드를 고른다.
            Expect(p.Buy(seal,path,out receipt) && receipt.Cards.Single().Faction==Profile.Factions[2] && Profile.Load(path).Seals==0,"인장 교환 저장"); // 복원된 금액까지 확인한다.
            p.Gold=500;var old=new ShopOffer(p,ShopGoods.Normal); // 교체 전 상품을 들고 경기를 진행한다.
            foreach(var attempt in new[]{"one","two","three"})p.Award(attempt,-1,1); // 한 정산을 한 번만 누적한다.
            var next=new ShopOffer(p,ShopGoods.Normal);Expect(!old.CanBuy(p) && old.Single!=next.Single,"세 경기 후 진열 교체"); // 오래된 주문을 차단한다.
            Expect(!next.CanBuy(new Profile{Gold=500}),"다른 프로필 주문 거부"); // 다른 사용자의 영수증과 섞이지 않도록 한다.
        }
        finally // 검사 경로 외의 저장을 건드리지 않는다.
        {
            File.Delete(path);File.Delete(path+".tmp");File.Delete(path+".bak"); // 현재 검사에서 생성된 세 파일만 정리한다.
        }
    }
}
