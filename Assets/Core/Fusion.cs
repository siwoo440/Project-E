using System.Linq; // 인접한 동일 재료를 찾는다.
using System.Collections.Generic; // 합체한 전투 목록을 만든다.
public sealed partial class Match // 탄야의 강화형을 한 기로 생성한다.
{
    public bool Fuse; // 준비 단계에서 선택한 합체 여부를 기억한다.
    static readonly Card powered=new Card("EX-07","EX-07","탄야 (강화형)","Tanya Ascended","N","성운관",0,3,2); // 게임 중에만 쓰는 결과 정의다.
    static Unit[] Pair(List<Unit> units) => units.Where(u=>!u.Enemy && u.Card.Art=="EX-01").Take(2).ToArray(); // 배치한 두 탄야를 고른다.
    public bool CanFuse => Pair(Plans).Length==2 && Board.Distance(Pair(Plans)[0].Cell,Pair(Plans)[1].Cell)==1; // 서로 인접할 때만 허용한다.
    void ApplyFusion(List<Unit> list) // 전투용 사본에서만 재료를 대체한다.
    {
        if(!Fuse || !CanFuse)return; // 미선택 재료는 각자 효과를 발동한다.
        var pair=Pair(list); list[list.IndexOf(pair[0])]=new Unit(powered,pair[0].Cell){PlanId=pair[0].PlanId}; list.Remove(pair[1]); // 첫 칸에 강화형을 놓고 재료 둘을 제거한다.
    }
}
