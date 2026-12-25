using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 18일차 기능을 검증한다.
{
    static void Day18() // 소환수 도감과 중복 카드 보관 결과를 확인한다.
    {
        var p=new Profile();var c=Card.Get("SSR-01");p.Acquire(c);p.ConvertExtras=false;p.Acquire(c); // 두 번째 카드를 보관한다.
        p.ConvertExtras=true;Expect(p.Owned(c)==2 && p.Gold==0 && Profile.Limit(c)==1,"보관"); // 기존 수량을 소급하지 않는다.
        p.Acquire(c);Expect(p.Gold==150 && p.Owned(c)==2,"신규 환산"); // 세 번째 카드만 환산한다.
    }
}
