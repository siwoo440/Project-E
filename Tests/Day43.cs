using System.Linq; // 활성 단계와 실제 능력치를 비교한다.
public static partial class Check // 모든 특징을 겹쳐 편성한 경우를 시험한다.
{
    static void Day43() // 고정 수업과 일반전의 효과 차이를 확인한다.
    {
        var p=new Profile{Unlocked=4};var m=Match.Create(p,2); // 기본 덱을 일반전에 넣는다.
        Expect(System.Enum.GetValues(typeof(SummonTrait)).Cast<SummonTrait>().All(f=>m.Tier(f)==p.Tier(f)) && m.Mp==6,"편성 단계 및 추가 마나"); // 실제 편성 수량에 따라 단계를 확인한다.
        var train=Match.Create(p,1);Expect(System.Enum.GetValues(typeof(SummonTrait)).Cast<SummonTrait>().All(f=>train.Tier(f)==0) && train.Mp==5,"수업 보너스 제외"); // 첫 훈련의 예외를 확인한다.
        for(int n=0;n<=6;n++)Expect(Profile.Level(n)==(n<2?0:n<4?1:2),"단계 경계"); // 문장에 쓰는 두 문턱을 검증한다.
    }
}
