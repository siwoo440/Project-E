using System; // 등급 위치와 언어별 정렬 기준을 지정한다.
using System.Collections.Generic; // 검색 결과와 도감 목록을 같은 입력으로 받는다.
using System.Linq; // 원본을 수정하지 않고 화면에 표시할 순서만 계산한다.

public static class CardOrder // 덱 편성과 소환수 도감에서 같은 카드 정렬 규칙을 사용한다.
{
    public enum Mode { Registration,Name,Cost,Attack,Hp,Rarity } // 등록순을 처음 선택한 상태로 두고 다섯 가지 기준을 추가한다.

    public static Card[] Sort(IEnumerable<Card> source,Mode mode,bool descending=false,bool english=false) // 표시할 목록을 정렬한 새 배열로 반환한다.
    {
        if(source==null)return Array.Empty<Card>(); // 선택한 목록이 없을 때는 빈 결과를 반환한다.
        var cards=source.Where(card=>card!=null); // 화면에서 표시할 수 없는 빈 항목만 제외하고 같은 카드의 여러 장은 남긴다.
        string Name(Card card)=>english?card.English:card.Name; // 현재 화면에서 읽는 언어로만 이름을 비교한다.
        var names=StringComparer.OrdinalIgnoreCase; // 운영체제 언어에 상관없이 한글 음절과 영문 철자를 일정한 순서로 정렬한다.
        Func<Card,int> value; // 숫자와 등급은 선택한 기준 하나만 바꾼다.
        switch(mode) // 등록순과 이름순은 별도의 수치 계산 없이 처리한다.
        {
            case Mode.Name: // 이름이 완전히 같은 카드는 방향에 상관없이 관리 번호로 구분한다.
                var byName=descending?cards.OrderByDescending(Name,names):cards.OrderBy(Name,names); // 이름의 오름차순과 내림차순을 선택한다.
                return byName.ThenBy(card=>card.Id,StringComparer.Ordinal).ToArray(); // 같은 이름 안에서는 관리 번호가 작은 카드를 먼저 표시한다.
            case Mode.Cost:value=card=>card.Cost;break; // 소환에 필요한 기본 마나를 비교한다.
            case Mode.Attack:value=card=>card.Attack;break; // 전투 중 강화가 붙기 전의 공격력을 비교한다.
            case Mode.Hp:value=card=>card.Hp;break; // 카드에 인쇄된 기본 체력을 비교한다.
            case Mode.Rarity:value=card=>Array.IndexOf(CardCatalog.Grades,card.Rarity);break; // 그림의 분류 대신 실제 카드 등급 순서를 따른다.
            default:return (descending?cards.Reverse():cards).ToArray(); // 등록순에서는 검색을 통과한 기존 순서나 그 역순만 사용한다.
        }
        var ranked=descending?cards.OrderByDescending(value):cards.OrderBy(value); // 선택된 주 기준만 방향을 바꾼다.
        return ranked.ThenBy(Name,names).ThenBy(card=>card.Id,StringComparer.Ordinal).ToArray(); // 동점이면 표시 이름과 관리 번호를 항상 오름차순으로 유지한다.
    }
}
