using System.Linq; // 도감 분류와 실제 게임 속성을 대조한다.
public static partial class Check // 그림의 표시 기준과 게임 규칙이 독립적인지 검사한다.
{
    static void Day59() // 등급, 속성 및 원화 후보를 확인한다.
    {
        Expect(CardCatalog.Grades.SequenceEqual(new[]{"N","R","SR","SSR"}),"팩 등급 네 가지 유지"); // EX가 상점에 섞이지 않는다.
        Expect(SummonArt.Groups.SequenceEqual(CardCatalog.Grades.Concat(new[]{"EX"})),"원화 탭 다섯 개"); // 별도 원화 탭만 추가한다.
        foreach(var c in Card.All) // 모든 편성 카드에 똑같은 속성 보석을 사용해야 한다.
        {
            var art=SummonArt.All.Single(x=>x.Key==c.Art); // 중복 이름은 내부 키로 찾는다.
            Expect(art.Element==c.ElementEn && CardCatalog.Grades.Contains(c.Rarity),"전투 속성 및 등급 "+c.Art); // 덱과 실전 수치가 일치한다.
        }
        var normal=new[]{"Fire","Water","Grass","Light","Dark"}; // 상세 기획서의 기본 80종을 속성 순서대로 확인한다.
        for(int i=0;i<80;i++)Expect(SummonArt.All[i].Element==normal[i%20/4],"도감 속성 "+SummonArt.All[i].Key); // 등급별 네 장씩 대응한다.
        Expect(Card.Get("EX-01").Rarity=="N" && Card.Get("EX-03").Rarity=="R" && Card.Get("EX-06").Rarity=="SSR","추가형 편성 등급"); // 원화 분류와 전투 등급을 분리한다.
        Expect(SummonArt.All.Single(x=>x.Key=="EX-07").Element==CardCatalog.AscendedTanya().ElementEn,"강화 탄야 바람"); // 합체 후에도 같은 속성을 표시한다.
        Expect(SummonArt.All.Where(x=>x.Element=="").Select(x=>x.Key).SequenceEqual(new[]{"EX-04","EX-05","EX-08","EX-09","EX-11"}),"속성 미정 원화"); // 미정 속성에 임의의 보석을 붙이지 않는다.
    }
}
