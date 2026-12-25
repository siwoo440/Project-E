using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 17일차 기능을 검증한다.
{
    static void Day17() // 덱 분석과 특징 시너지 연결 결과를 확인한다.
    {
        var p=new Profile();var h=new Hand(Hand.Starter(),2);h.Start();var m=new Match(h){Training=false}; // 일반전의 효과를 비교한다.
        m.Place(0,2);Expect(p.Average>1 && p.Tier(SummonTrait.Guard)==m.Tier(SummonTrait.Guard) && m.Preview()[0].Regen==1,"고정 수량"); // 배치 후에도 효과를 유지한다.
        Expect(new[]{1,2,3,4}.Select(Profile.Level).SequenceEqual(new[]{0,1,1,2}),"단계"); // 두 문턱의 바로 아래도 확인한다.
        m.Training=true;Expect(m.Tier(SummonTrait.Guard)==0,"훈련 제외"); // 훈련은 보너스를 끈다.
    }
}
