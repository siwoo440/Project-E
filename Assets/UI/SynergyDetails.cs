using UnityEngine; // 진영별 보너스를 덱 편성에서 확인한다.
using System.Linq; // 실제 덱 안의 진영 수량을 센다.
public sealed partial class Arena // 진영 효과의 문구를 실전 판정과 연결한다.
{
    int synergyTab=-1; // -1일 때는 카드 목록을 표시한다.
    static readonly string[] tierKo={ // 두 장 효과와 네 장 추가 효과를 진영 순서대로 짝짓는다.
        "전투 진입 시 무작위 적 한 기의 위치를 교란합니다.","정산 직전 공격력이 가장 높은 생존 적에게 피해 1을 줍니다.", // 열정관의 교란과 마무리 공격이다.
        "배치 시 인접한 적 한 기를 뒤로 한 칸 밉니다.","매 턴 마나를 회복한 뒤 이번 턴에 쓸 마나 1을 더 받습니다.", // 성운관의 밀기와 추가 마나다.
        "전투 진입 시 아군 전체에 재생 1을 추가합니다.","아군 사망 시 가장 전진한 생존 아군의 체력을 2 회복합니다.", // 해류관의 두 가지 회복이다.
        "모든 아군의 공격력이 1 증가합니다.","아군은 공격받을 때마다 10% 확률로 회피합니다." // 유산관의 공격과 방어 효과다.
    };
    static readonly string[] tierEn={ // 영문 설명도 동일한 순서를 유지한다.
        "Displace one random enemy before battle.","Deal 1 damage to the strongest living enemy before scoring.", // 열정관 설명이다.
        "Push one adjacent enemy back a tile on deployment.","Gain 1 extra MP for the current turn after each refill.", // 성운관 설명이다.
        "All allies gain 1 regeneration on entry.","When an ally falls, restore 2 HP to the frontmost living ally.", // 해류관 설명이다.
        "All allies gain 1 ATK.","All allies have a 10% chance to dodge each attack." // 유산관 설명이다.
    };
    void SynergyDetails() // 편성 수량이 바뀌면 실제 발동 상태도 즉시 바꾼다.
    {
        string name=Profile.Factions[synergyTab];int count=profile.Deck.Count(k=>Card.Get(k).Faction==name); // 중복된 장수도 합산한다.
        int tier=profile.Tier(name);bool en=prefs.English; // 전투와 동일한 단계를 계산한다.
        Art("Frame/Panel",new Rect(451,126,788,343)); // 전투 참가 전에 각 효과를 살펴본다.
        Art("Faction/"+crests[synergyTab],new Rect(492,153,68,75),ScaleMode.ScaleToFit); // 선택한 진영 문장을 확대한다.
        Ink(new Rect(561,157,440,48),name+"    ·    "+count+(en?" cards":"장")+"    ·    "+(en?"Tier ":"시너지 ")+tier+(en?"":"단계"),22); // 초기 덱 수량과 단계를 표시한다.
        if(Button(new Rect(1059,157,144,48),en?"Cards":"목록으로",16)){synergyTab=-1;return;} // 카드 편집으로 돌려보낸다.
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
