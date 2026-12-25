using System.Linq; // 앨범과 실제 편성 가능 카드 집합을 서로 대조한다.
public static partial class Check // 등록과 열람을 분리한 상태를 검증한다.
{
    static void Day57() // 이름이 같은 소환수도 개별 파일로 연결되어야 한다.
    {
        var list=SummonArt.All; // 원화 목록을 불러온다.
        Expect(list.Length==92 && list.Select(a=>a.Key).Distinct().Count()==92,"원화 수와 관리 번호"); // 중복과 누락을 함께 검사한다.
        for(int i=0;i<list.Length;i++) // 등급별 분류와 순서를 확인한다.
        {
            var a=list[i]; // 표시할 이름과 양쪽 이미지 키를 확인한다.
            Expect(a.Key==SummonArt.Groups[i/20]+"-"+(i%20+1).ToString("00"),"문서 순서 "+a.Key); // 잘못된 탭으로 분류되지 않아야 한다.
            Expect(!string.IsNullOrWhiteSpace(a.Ko) && !string.IsNullOrWhiteSpace(a.En),"원화 이름 "+a.Key); // 두 언어에서 이름이 빠지지 않아야 한다.
        }
        Expect(Card.All.All(c=>list.Count(a=>a.Playable==c && a.Key==c.Art)==1),"전체 편성 카드의 짝"); // 덱과 도감에 표시되는 원화가 일치해야 한다.
        Expect(list.Count(a=>a.Playable!=null)==24 && list.Single(a=>a.Key=="EX-07").Playable==null,"편성 후보와 합체 분리"); // 후보 및 강화형이 편성에 들어오지 않아야 한다.
    }
}
