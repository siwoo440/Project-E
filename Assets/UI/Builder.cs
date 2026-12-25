using UnityEngine; // 덱 편집 조작을 제공한다.
using System.Linq; // 조건에 맞는 카드만 나열한다.
public sealed partial class Arena // 덱 편성 화면을 제공한다.
{
    int filter; string query=""; // 등급 필터와 이름 검색을 저장한다.
    void Builder() // 편성한 카드와 사용 가능한 카드를 구분한다.
    {
        Fill(new Rect(0,0,1280,720),new Color(.06f,.13f,.25f)); // 전장과 구분한다.
        Label(new Rect(45,28,390,60),"현재 덱    "+profile.Deck.Length+"/20",28); // 현재 장수를 표시한다.
        int j=0; // 선택된 카드의 표시 순서를 기억한다.
        foreach(var c in Card.All.Where(c=>profile.Count(c)>0)) // 편성한 종류만 나열한다.
        {
            if(GUI.Button(new Rect(52,109+42*j++,350,38),c.Name+"  × "+profile.Count(c)+"   −"))profile.Change(c,-1); // 한 장씩 덜어낸다.
        }
        Label(new Rect(436,32,126,48),"카드 검색",18); // 검색칸을 안내한다.
        GUI.skin.textField.fontSize=20;query=GUI.TextField(new Rect(567,38,315,38),query,24); // 부분 이름으로 검색한다.
        filter=GUI.Toolbar(new Rect(900,38,300,38),filter,new[]{"전체","N","R"}); // 등급을 고른다.
        int k=0; // 필터를 통과한 카드의 순서를 센다.
        if(GUI.Button(new Rect(52,625,350,58),"소환수 도감")) screen="Collection"; // 도감에 진입한다.
        foreach(var c in Card.All.Where(c=>profile.Owned(c)>0 && c.Name.Contains(query) && (filter==0 || c.Rarity==(filter==1?"N":"R")))) // 보유 카드만 편성한다.
        {
            var rect=new Rect(450+k%4*193,110+k/4*124,181,116);k++; // 세 줄까지 표시한다.
            if(GUI.Button(rect,c.Name+"\n"+c.Faction+" · "+c.Rarity+"\nMP "+c.Cost+"   +")) profile.Change(c,1); // 후보 카드를 추가한다.
        }
        Label(new Rect(40,554,370,50),"평균 비용  "+profile.Average.ToString("0.0"),19); // 평균 소모량을 표시한다.
        for(int i=0;i<4;i++) // 진영마다 두 단계 표시를 제공한다.
        {
            var f=Profile.Factions[i];int t=profile.Tier(f); // 덱에 넣은 장수만 센다.
            Label(new Rect(447+193*i,480,184,88),f+"\n"+(t==2?"◆ 2장   ◆ 4장":t==1?"◆ 2장   ◇ 4장":"◇ 2장   ◇ 4장"),16); // 해당 단계의 활성 여부를 표시한다.
        }
        if(GUI.Button(new Rect(467,625,200,58),"초안 저장")) // 유효한 장수가 아니어도 기록한다.
        {
            try{profile.Save(SavePath);saveError="저장 완료";}catch(System.Exception){saveError="저장 실패";} // 저장 결과를 표시한다.
        }
        Label(new Rect(680,625,228,58),saveError,16); // 상태를 안내한다.
        if(Button(new Rect(678,570,215,48),"로비",16)) screen="Lobby"; // 덱 편집 후 로비로 돌아간다.
        GUI.enabled=profile.ValidDeck; // 출전할 수 있는 20장만 허용한다.
        if(GUI.Button(new Rect(930,625,270,58),"출전")){try{profile.Save(SavePath);OpenGame();}catch(System.Exception){saveError="저장 실패";}} // 전투로 이동한다.
        GUI.enabled=true; // 다음 버튼을 활성화한다.
    }
}
