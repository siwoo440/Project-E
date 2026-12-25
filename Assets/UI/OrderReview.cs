using UnityEngine; // 실제 플레이어에서 검수용 목록을 확인한다.
using System.Linq; // 화면과 같은 필터 및 정렬 결과를 비교한다.

public sealed partial class Arena // 사용자 저장 파일과 분리된 정렬 검사를 구성한다.
{
    void CheckOrder(string key) // 등급별 검색과 두 목록의 독립성을 확인한 뒤 검수 화면을 연다.
    {
        CaptureScreenState("DeckFull");prefs.English=key.EndsWith("EN",System.StringComparison.Ordinal); // 모든 카드를 보유한 검수 프로필을 만든다.
        if(ArtTexture("Icon/HP")==null)throw new System.Exception("체력 하트 누락"); // 체력 표시에 필요한 그림이 반드시 있어야 한다.
        string before=JsonUtility.ToJson(profile); // 덱과 보유 수량, 골드 등 모든 항목을 비교한다.
        query="guardian";filter=2;deckPage=2;synergyTab=1; // 영문 검색어와 등급 선택을 함께 적용한다.
        OpenOrder();pendingOrder.Mode=CardOrder.Mode.Hp;pendingOrder.Descending=true;ApplyOrder(); // 체력이 높은 카드부터 보여 준다.
        var matches=VisibleDeckCards(); // 화면에 실제로 전달될 후보를 구한다.
        if(deckPage!=0 || synergyTab!=-1 || matches.Length!=2 || matches[0].Art!="R-08" || matches[1].Art!="EX-03")throw new System.Exception("가디언 체력 정렬 오류"); // 오션과 웨이브의 기본 체력을 비교한다.
        OpenOrder();pendingOrder=default;ReviewBindingInput(KeyCode.Escape); // 변경한 기준을 적용하지 않고 닫는다.
        if(orderOpen || deckOrder.Mode!=CardOrder.Mode.Hp || !deckOrder.Descending || draft!=null)throw new System.Exception("정렬 취소 오류"); // 설정 창과 충돌하지 않도록 한다.
        query="없는 카드";if(VisibleDeckCards().Length!=0)throw new System.Exception("검색하지 않은 카드가 노출됨"); // 검색 결과가 없을 때의 정렬을 확인한다.
        query="";filter=0;screen="Collection";bookFilter=3;bookPage=1; // 도감은 다른 등급을 선택한다.
        OpenOrder();pendingOrder.Mode=CardOrder.Mode.Cost;ApplyOrder(); // 편성과 별도로 코스트를 기준으로 선택한다.
        var book=VisibleBookCards(); // SR만 표시할 때의 목록을 읽는다.
        if(bookPage!=0 || book.Length==0 || book.Any(c=>c.Rarity!="SR") || deckOrder.Mode!=CardOrder.Mode.Hp)throw new System.Exception("도감의 정렬 독립성 오류"); // 덱 조건이 바뀌면 실패한다.
        OpenOrder();pendingOrder=default;ApplyOrder(); // 도감에서 정렬만 초기화한다.
        if(bookFilter!=3 || bookOrder.Mode!=CardOrder.Mode.Registration || before!=JsonUtility.ToJson(profile))throw new System.Exception("정렬로 저장 데이터 변경"); // 초기화는 등급 및 카드 구성을 보존한다.
        ResetListingOrder();screen=key.Contains("Book")?"Collection":"Deck"; // 화면별 예시를 분리한다.
        OpenOrder();pendingOrder.Mode=key.Contains("Name")?CardOrder.Mode.Name:key.Contains("Cost")?CardOrder.Mode.Cost:key.Contains("Attack")?CardOrder.Mode.Attack:key.Contains("Grade")?CardOrder.Mode.Rarity:CardOrder.Mode.Hp; // 대표 장면에 적용할 기준을 선택한다.
        pendingOrder.Descending=pendingOrder.Mode!=CardOrder.Mode.Cost && pendingOrder.Mode!=CardOrder.Mode.Name; // 기본 예시에서는 높은 체력부터 보여 준다.
        if(key.Contains("Search")){query="guardian";filter=2;} // 검색과 등급을 동시에 지정한다.
        if(!key.Contains("Menu"))ApplyOrder(); // 선택 중인 화면은 확인 전의 상태로 남긴다.
        Debug.Log("Order OK "+key+" filter search health cancel empty book reset profile"); // 실제 검수한 조건을 기록한다.
    }
}
