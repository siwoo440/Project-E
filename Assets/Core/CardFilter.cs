using System; // 속성 위치와 특징의 개수를 조회한다.
using System.Linq; // 실제 카드에서 처음 등장한 순서로 속성 목록을 추출한다.

public struct CardFilter // 덱과 도감의 선택을 독립적으로 복사하고 취소할 수 있게 한다.
{
    public static readonly string[] Elements,ElementNamesKo; // 같은 번호로 영문 속성 키와 한글 표시명을 조회한다.
    static readonly int TraitCount=Enum.GetValues(typeof(SummonTrait)).Length; // 카드의 특징 번호를 버튼 인덱스로 사용한다.
    uint elements,traits; // 각 그룹에서 선택된 항목만 비트로 기록하며 기본값은 모두 해제다.

    static CardFilter() // 실제 편성 가능한 카드만 기준으로 속성 버튼을 준비한다.
    {
        var first=Card.All.GroupBy(c=>c.ElementEn).Select(group=>group.First()).ToArray(); // 각 속성의 첫 카드 한 장으로 두 언어의 순서를 맞춘다.
        Elements=first.Select(c=>c.ElementEn).ToArray(); // 아이콘과 필터 판정에 쓰는 영문 키를 저장한다.
        ElementNamesKo=first.Select(c=>c.ElementKo).ToArray(); // 같은 카드에서 한글 이름을 가져온다.
    }

    public bool Active=>elements!=0 || traits!=0; // 어느 그룹이든 한 항목 이상 고른 상태인지 확인한다.
    public int Count=>Selected(elements)+Selected(traits); // 두 그룹에서 선택한 항목의 합계를 표시한다.
    static int Selected(uint mask) // 선택한 항목만 세어 별도 카운터와의 불일치를 피한다.
    {
        int count=0; // 아무 항목도 선택하지 않으면 그대로 0을 반환한다.
        while(mask!=0){mask&=mask-1;count++;} // 가장 낮은 위치의 켜진 비트를 차례로 지우며 센다.
        return count; // 원래 필터에는 선택한 항목이 그대로 남는다.
    }
    static uint Bit(int index,int length)=>index>=0 && index<length && index<32?1u<<index:0u; // 잘못된 번호가 다른 선택으로 바뀌지 않게 한다.
    public bool HasElement(int index)=>(elements&Bit(index,Elements.Length))!=0; // 해당 속성의 선택 표시를 조회한다.
    public bool HasTrait(int index)=>(traits&Bit(index,TraitCount))!=0; // 해당 특징의 선택 표시를 조회한다.
    public void ToggleElement(int index)=>elements^=Bit(index,Elements.Length); // 누른 속성 하나만 선택하거나 해제한다.
    public void ToggleTrait(int index)=>traits^=Bit(index,TraitCount); // 누른 특징 하나만 선택하거나 해제한다.
    public void ClearElements()=>elements=0; // 특징을 유지하면서 모든 속성 제한을 푼다.
    public void ClearTraits()=>traits=0; // 속성을 유지하면서 모든 특징 제한을 푼다.

    public bool Matches(Card c) // 검색어와 등급, 보유 여부는 각 화면에서 별도로 판정한다.
    {
        if(c==null)return false; // 비어 있는 카드 자리에는 결과를 표시하지 않는다.
        if(elements!=0 && !HasElement(Array.IndexOf(Elements,c.ElementEn)))return false; // 고른 속성이 있을 때는 그중 하나와 일치해야 한다.
        return traits==0 || HasTrait((int)c.Trait); // 속성을 통과한 카드에 선택한 특징 조건까지 적용한다.
    }
}
