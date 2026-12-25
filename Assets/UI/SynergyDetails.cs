using UnityEngine; // 특징별 보너스를 덱 편성에서 확인한다.
using System.Linq; // 같은 특징의 예시 소환수를 찾는다.
public sealed partial class Arena // 특징 효과의 문구를 실전 판정과 연결한다.
{
    int synergyTab=-1; // -1일 때는 카드 목록을 표시한다.
    static readonly string[] traitKo={"교란","지원","수호","강습"}; // 전장 위치 변경·아군 강화·생존·추가 타격을 구분한다.
    static readonly string[] traitEn={"Control","Support","Guard","Assault"}; // 영문 검색과 전투 표시에도 같은 순서를 쓴다.
    static readonly string[] traitArt={"Icon/TraitDisrupt","Icon/TraitBarrier","Icon/TraitHealing","Icon/TraitCounter"}; // 특징별 문장을 덱과 전투에서 공유한다.
    static string TraitName(SummonTrait trait)=>(prefs.English?traitEn:traitKo)[(int)trait]; // 표시 언어로 해당 특징을 찾는다.
    static readonly string[] tierKo={ // 두 단계 보너스를 특징별로 한 쌍씩 보관한다.
        "전투 진입 시 무작위 적 한 기를 교란합니다.","배치 시 인접한 적 한 기를 뒤로 한 칸 밉니다.", // 교란은 적의 대형을 바꾼다.
        "매 턴 마나 회복 후 이번 턴의 MP를 1 더 받습니다.","지원 소환수는 공격을 받을 때 10% 확률로 회피합니다.", // 지원은 추가 마나와 지원병 보호를 제공한다.
        "전투 진입 시 모든 아군에 재생 1을 추가합니다.","아군 사망 시 가장 앞선 생존 아군의 체력을 2 회복합니다.", // 수호는 아군의 생존을 돕는다.
        "정산 전 공격력이 가장 높은 생존 적에게 피해 1을 줍니다.","강습 소환수의 공격력이 1 증가합니다." // 강습은 추가 피해를 준다.
    };
    static readonly string[] tierEn={ // 영어에서도 효과의 대상과 조건을 명시한다.
        "Displace one random enemy before battle.","Push one adjacent enemy back a tile on deployment.", // 교란 효과를 안내한다.
        "Gain 1 extra MP each turn after refill.","Support summons have a 10% chance to dodge each hit.", // 지원 효과를 안내한다.
        "All allies gain 1 regeneration on entry.","When an ally falls, heal the frontmost living ally for 2 HP.", // 수호 효과를 안내한다.
        "Deal 1 damage to the strongest surviving enemy before scoring.","Assault summons gain 1 ATK." // 강습 효과를 안내한다.
    };
    void SynergyDetails() // 편성 수량이 바뀌면 실제 발동 상태도 즉시 바꾼다.
    {
        var trait=(SummonTrait)synergyTab;string name=TraitName(trait);int count=profile.TraitCount(trait); // 선택한 특징의 덱 편성 수를 센다.
        int tier=profile.Tier(trait);bool en=prefs.English; // 전투와 동일한 단계를 계산한다.
        Art("Frame/Panel",new Rect(451,126,788,343)); // 전투 참가 전에 각 효과를 살펴본다.
        Art(traitArt[synergyTab],new Rect(492,153,68,75),ScaleMode.ScaleToFit); // 선택한 특징 문장을 확대한다.
        Ink(new Rect(561,157,440,48),name+"    ·    "+count+(en?" cards":"장")+"    ·    "+(en?"Tier ":"시너지 ")+tier+(en?"":"단계"),22); // 초기 덱 수량과 단계를 표시한다.
        if(Button(new Rect(1059,157,144,48),en?"Cards":"목록으로",16)){synergyTab=-1;return;} // 카드 편집으로 돌려보낸다.
        string examples=string.Join("   ·   ",Card.All.Where(c=>c.Trait==trait).Take(3).Select(c=>en?c.English:c.Name)); // 서로 다른 진영에서도 효과를 공유하는 소환수를 소개한다.
        Ink(new Rect(510,204,684,29),(en?"Examples   ":"대표 소환수    ")+examples,15); // 해당 특징을 찾을 수 있게 안내한다.
        for(int i=0;i<2;i++) // 두 단계가 동시에 작동하는지를 각각 표시한다.
        {
            float y=236+72*i;bool active=tier>i; // 임계치를 넘으면 이전 보너스도 유지한다.
            var box=new Rect(487,y,147,56);Art(active?"Control/Selected":"Control/ListRow",box); // 획득한 보너스를 금색으로 강조한다.
            Ink(box,(i*2+2)+(en?"   ":"장   ")+(active?(en?"ON":"활성"):(en?"OFF":"미달")),15); // 색을 보지 않아도 활성 여부를 읽을 수 있다.
            Ink(new Rect(643,y,553,56),(en?tierEn:tierKo)[synergyTab*2+i],16); // 누적 발동 여부와 구체적인 효과를 설명한다.
        }
        Ink(new Rect(493,389,705,43),en?"Both tiers stack. Intro uses a fixed deck without bonuses.":"두 효과는 중첩됩니다. 고정 덱을 쓰는 소환학 개론에는 적용되지 않습니다.",15); // 예외인 수업 규칙을 안내한다.
    }
}
