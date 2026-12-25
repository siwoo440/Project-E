using UnityEngine; // 도감 목록의 입력을 처리한다.
public sealed partial class Arena // 실제 보유량과 편성 가능 장수를 비교한다.
{
    void Collection() // 카드 도감을 그린다.
    {
        Art("Campus",new Rect(0,0,1280,720)); // 도감 배경을 덱 편성실과 연결한다.
        Fill(new Rect(44,18,1189,685),new Color(.02f,.08f,.21f,.88f)); // 도감 배경을 표시한다.
        Label(new Rect(100,24,1080,60),"소환수 도감   ·   보유 골드 "+profile.Gold,28); // 현재 소지 골드를 알린다.
        for(int i=0;i<Card.All.Length;i++) // 잠긴 항목도 표시한다.
        {
            var c=Card.All[i];int amount=profile.Owned(c);var r=new Rect(69+286*(i%4),100+159*(i/4),272,147); // 네 열로 정돈한다.
            Art("Frame/Panel",r); // 도감의 공통 카드 배경을 넣는다.
            if(amount>0)Art("Units/"+c.Art,new Rect(r.x+9,r.y+4,118,111),ScaleMode.ScaleToFit); // 얻은 카드만 원화를 공개한다.
            else Ink(new Rect(r.x+8,r.y+6,118,100),"?",56); // 아직 얻지 못한 상대의 모습은 가린다.
            Ink(new Rect(r.x+127,r.y+18,129,78),amount==0?"미획득   ·   "+c.Rarity:c.Faction+"  ·  "+c.Rarity+"\nMP "+c.Cost+"   보유 "+amount,16); // 진영과 보유 수량을 구분한다.
            if(amount>0)Ink(new Rect(r.x+8,r.y+103,256,31),c.Name+"    ·    최대 "+Profile.Limit(c)+"장",17); // 편성 한도까지 안내한다.
        }
        if(Button(new Rect(104,613,434,62),"초과 카드 자동 환산   "+(profile.ConvertExtras?"ON":"OFF")))profile.ConvertExtras=!profile.ConvertExtras; // 새 획득에만 적용한다.
        if(Button(new Rect(871,613,314,62),"덱 편성으로"))screen="Deck"; // 덱 화면으로 복귀한다.
    }
}
