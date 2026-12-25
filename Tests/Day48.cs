using System.Linq; // 정의의 양방향 연결을 모두 확인한다.
public static partial class Check // 저장 키와 원화 키 및 번역 누락을 검사한다.
{
    static void Day48() // 카드 데이터 변경이 실제 로드와 편성에 반영되는지 검증한다.
    {
        Expect(Card.Valid(Card.All) && !Card.Valid(null) && !Card.Valid(new Card[0]),"목록 검사"); // 빈 데이터와 정상 데이터를 구분한다.
        foreach(var c in Card.All) // 원본 카드마다 조회와 UI 문구를 대조한다.
        {
            Expect(Card.Get(c.Art)==c && Card.Get(c.Id)==c && Card.IsSaveId(c.Id),"양방향 조회 "+c.Id); // 정식 키와 원화 키가 같은 카드를 가리켜야 한다.
            Expect(CardInfo.Skill(c,true)==c.SkillEn && CardInfo.Skill(c,false)==c.SkillKo && CardInfo.Element(c,true)==c.ElementEn && CardInfo.Element(c,false)==c.ElementKo,"표시 정보 "+c.Id); // 양쪽 화면의 언어를 대조한다.
        }
        Card none;Expect(!Card.TryGet(null,out none) && !Card.TryGet("NOT-A-CARD",out none) && !Card.IsSaveId("N-01"),"미등록 저장 키"); // 이름과 원화 코드가 저장 ID를 대체하지 않도록 한다.
        var alias=new Card("N-01","QA","검사","Check","N","열정관",SummonTrait.Guard,1,1,1,"불","Fire","검사","Check"); // 기존 원화 키와 충돌하는 저장 키를 만든다.
        var missing=new Card("TEST","QA","검사","Check","N","열정관",SummonTrait.Guard,1,1,1,"불","Fire","검사",""); // 영문 능력 설명을 비운다.
        Expect(!Card.Valid(new[]{Card.Get("N-01"),alias}) && !Card.Valid(new[]{missing}),"키 충돌과 번역 누락"); // 데이터 입력 오류를 사전에 잡는다.
        var fusion=CardCatalog.AscendedTanya();Expect(fusion.SkillKo.Contains("3칸") && !Card.All.Any(c=>c.Id==fusion.Id),"합체 결과 별도 관리"); // 합체 카드는 단품으로 판매할 수 없어야 한다.
    }
}
