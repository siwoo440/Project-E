using UnityEngine; // 도감 목록의 입력을 처리한다.
public sealed partial class Arena // 실제 보유량과 편성 가능 장수를 비교한다.
{
    void Collection() // 카드 도감을 그린다.
    {
        Fill(new Rect(0,0,1280,720),new Color(.07f,.14f,.26f)); // 도감 배경을 표시한다.
        Label(new Rect(100,24,1080,60),"소환수 도감   ·   보유 골드 "+profile.Gold,28); // 현재 소지 골드를 알린다.
        for(int i=0;i<Card.All.Length;i++) // 잠긴 항목도 표시한다.
        {
            var c=Card.All[i];int amount=profile.Owned(c);var r=new Rect(69+286*(i%4),100+159*(i/4),272,147); // 네 열로 정돈한다.
            Fill(r,amount>0?new Color(.15f,.31f,.56f):new Color(.14f,.17f,.23f)); // 보유 상태를 강조한다.
            Label(r,amount==0?"미획득   ·   "+c.Rarity:c.Name+"\n"+c.Faction+"    MP "+c.Cost+"\n보유 "+amount+"  /  편성 한도 "+Profile.Limit(c),18); // 보유 카드의 수치를 공개한다.
        }
        if(GUI.Button(new Rect(104,613,434,62),"초과 카드 자동 환산   "+(profile.ConvertExtras?"ON":"OFF")))profile.ConvertExtras=!profile.ConvertExtras; // 새 획득에만 적용한다.
        if(GUI.Button(new Rect(871,613,314,62),"덱 편성으로"))screen="Deck"; // 덱 화면으로 복귀한다.
    }
}
