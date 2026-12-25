using UnityEngine; // 덱 편집 조작을 제공한다.
using System.Linq; // 조건에 맞는 카드만 나열한다.
public sealed partial class Arena // 덱 편성 화면을 제공한다.
{
    int filter; string query=""; // 등급 필터와 이름 검색을 저장한다.
    void Builder() // 편성한 카드와 사용 가능한 카드를 구분한다.
    {
        Art("Campus",new Rect(0,0,1280,720)); // 덱 편성실을 묘사한다.
        Art("Frame/Panel",new Rect(17,14,411,691)); // 덱 목록 영역을 둔다.
        Fill(new Rect(429,21,828,679),new Color(.025f,.055f,.16f,.87f)); // 원화와 검색 필터의 대비를 높인다.
        Art("Control/Tab",new Rect(40,39,347,58)); // 전장과 구분한다.
        Label(new Rect(43,39,311,58),"현재 덱    "+profile.Deck.Length+"/20",28); // 현재 장수를 표시한다.
        int j=0; // 선택된 카드의 표시 순서를 기억한다.
        foreach(var c in Card.All.Where(c=>profile.Count(c)>0)) // 편성한 종류만 나열한다.
        {
            var button=new Rect(42,104+40*j++,353,39);Art("Control/ListRow",button); // 삭제 가능한 덱 목록을 그린다.
            Art("Units/"+c.Art,new Rect(55,button.y+1,56,37),ScaleMode.ScaleToFit); // 각 행에 소환수 초상을 표시한다.
            Ink(new Rect(102,button.y,277,39),c.Name+"    × "+profile.Count(c)+"    −",16); // 보유한 카드의 덱 편성 수를 표시한다.
            if(GUI.Button(button,"",GUIStyle.none))profile.Change(c,-1); // 한 장씩 편성에서 뺀다.
        }
        Label(new Rect(436,32,126,48),"카드 검색",18); // 검색칸을 안내한다.
        GUI.skin.textField.fontSize=20;query=GUI.TextField(new Rect(567,38,315,38),query,24); // 부분 이름으로 검색한다.
        filter=GUI.Toolbar(new Rect(900,38,300,38),filter,new[]{prefs.English?"All":"전체","N","R"}); // 등급을 고른다.
        int k=0; // 필터를 통과한 카드의 순서를 센다.
        if(Button(new Rect(52,625,350,58),"소환수 도감")) screen="Collection"; // 도감에 진입한다.
        foreach(var c in Card.All.Where(c=>profile.Owned(c)>0 && (c.Name.Contains(query) || c.English.ToLowerInvariant().Contains(query.ToLowerInvariant())) && (filter==0 || c.Rarity==(filter==1?"N":"R")))) // 보유 카드만 편성한다.
        {
            var rect=new Rect(450+k%4*193,110+k/4*124,181,116);k++; // 세 줄까지 표시한다.
            Art("Frame/Panel",rect);Art("Units/"+c.Art,new Rect(rect.x+7,rect.y+7,83,75),ScaleMode.ScaleToFit); // 수집한 소환수의 원화를 넣는다.
            Ink(new Rect(rect.x+93,rect.y+11,77,65),c.Faction+" · "+c.Rarity+"\nMP "+c.Cost+"  +",13); // 비용과 진영을 원화 옆에 표시한다.
            Ink(new Rect(rect.x+5,rect.y+74,171,36),c.Name,16); // 하단에 카드명을 표시한다.
            if(rect.Contains(Event.current.mousePosition))Fill(rect,new Color(1,.74f,.1f,.2f)); // 선택 가능한 원화에 금빛 효과를 준다.
            if(GUI.Button(rect,"",GUIStyle.none))profile.Change(c,1); // 덱 한도 안에서 한 장 추가한다.
        }
        Ink(new Rect(40,554,370,50),"평균 비용  "+profile.Average.ToString("0.0"),19); // 평균 소모량을 표시한다.
        for(int i=0;i<4;i++) // 진영마다 두 단계 표시를 제공한다.
        {
            var f=Profile.Factions[i];int t=profile.Tier(f); // 덱에 넣은 장수만 센다.
            Art("Faction/"+new[]{"Passion","Nebula","Tide","Legacy"}[i],new Rect(458+193*i,497,45,55),ScaleMode.ScaleToFit); // 진영 문장을 표시한다.
            Label(new Rect(501+193*i,480,132,88),f+"\n"+(t==2?"◆ 2장   ◆ 4장":t==1?"◆ 2장   ◇ 4장":"◇ 2장   ◇ 4장"),16); // 해당 단계의 활성 여부를 표시한다.
        }
        if(Button(new Rect(467,625,200,58),"초안 저장")) // 유효한 장수가 아니어도 기록한다.
        {
            try{profile.Save(SavePath);saveError="저장 완료";}catch(System.Exception){saveError="저장 실패";} // 저장 결과를 표시한다.
        }
        Label(new Rect(680,625,228,58),saveError,16); // 상태를 안내한다.
        if(Button(new Rect(678,570,215,48),"로비",16)) screen="Lobby"; // 덱 편집 후 로비로 돌아간다.
        GUI.enabled=profile.ValidDeck && draft==null; // 출전할 수 있는 20장만 허용한다.
        if(Button(new Rect(930,625,270,58),"출전")){try{profile.Save(SavePath);OpenGame();}catch(System.Exception){saveError="저장 실패";}} // 전투로 이동한다.
        GUI.enabled=true; // 다음 버튼을 활성화한다.
    }
}
