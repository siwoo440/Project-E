using UnityEngine; // 도감의 카드와 전장 모습을 독립된 크기로 그린다.
public sealed partial class Arena // 소환수 도감에서 전체 원화를 살펴본다.
{
    int artIndex=-1; // 음수이면 보유 카드 목록을 표시한다.
    static void ArtPair(Rect left,Rect right,string id) // 두 장의 파일을 같은 관리 번호로 조회한다.
    {
        Art("Cards/"+id,left,ScaleMode.ScaleToFit); // 전체 원화를 자르지 않고 보여 준다.
        Art("Units/"+id,right,ScaleMode.ScaleToFit); // 전장 캐릭터의 투명 배경과 비율을 보존한다.
    }
    void SelectArt(int next) // 원화 탐색은 보유 카드 수에 영향을 주지 않는다.
    {
        if(artIndex>=0) // 이전 페이지의 후보 그림은 일반 전투에 필요하지 않다.
        {
            int first=artIndex/20*20; // 기존 묶음의 첫 번호를 찾는다.
            if(next<0 || next/20!=artIndex/20) // 도감 닫기와 등급 변경 때만 비운다.
            {
                for(int i=first;i<Mathf.Min(first+20,SummonArt.All.Length);i++) // 추가형은 열두 장만 확인한다.
                {
                    var entry=SummonArt.All[i]; // 현재 페이지의 원화 파일 이름을 확인한다.
                    if(entry.Playable!=null || entry.Key=="EX-07")continue; // 게임에 쓰는 스프라이트는 유지한다.
                    ReleaseAlbumImage("Cards/"+entry.Key); // 후보의 카드 텍스처를 해제한다.
                    ReleaseAlbumImage("Units/"+entry.Key); // 후보의 소환 텍스처를 해제한다.
                }
            }
        }
        artIndex=next; // 새로 고른 항목을 다음 화면에서 그린다.
    }
    static void ReleaseAlbumImage(string key) // 앨범에서만 불러온 자원을 정리한다.
    {
        if(cache.TryGetValue(key,out var image)){cache.Remove(key);Destroy(image);} // 사용하지 않는 GPU 메모리를 반환한다.
    }
    void ArtAlbum() // 관리 번호로 별도 원화를 둘러본다.
    {
        bool en=prefs.English;int group=artIndex/20; // 언어와 선택한 묶음을 가져온다.
        var entry=SummonArt.All[artIndex]; // 실제 전투에 쓰이지 않는 후보도 열람한다.
        Label(new Rect(130,36,1020,66),(en?"Illustration Gallery":"소환수 원화 도감")+"     "+(artIndex+1)+" / "+SummonArt.All.Length,27); // 전체 위치를 제목에 표시한다.
        for(int i=0;i<SummonArt.Groups.Length;i++) // 등급 네 개와 추가 소환수를 구분한다.
        {
            var tab=new Rect(69+105*i,129,101,48); // 동일한 폭의 탭을 배치한다.
            if(ChoiceButton(tab,"",group==i)){SelectArt(i*20);return;} // 묶음의 첫 항목으로 바로 이동한다.
            if(i==4 && group==4)Ink(new Rect(tab.x+8,tab.y,tab.width,tab.height),"EX",20); // 선택한 추가형 탭은 금색 위에 짙은 남색으로 읽히게 한다.
            else if(i==4)Label(tab,"EX",20); // 선택하지 않은 추가형은 파란 바탕에 흰색을 쓴다.
            else Grade(new Rect(tab.x+(group==i?35:15),tab.y+7,group==i?54:71,34),SummonArt.Groups[i]); // 등급 탭에서 선택 표시 자리를 확보한다.
        }
        for(int i=0;i<20 && group*20+i<SummonArt.All.Length;i++) // 다섯 열의 작은 그림을 제공한다.
        {
            int index=group*20+i;var item=SummonArt.All[index]; // 각 슬롯의 실제 소환수를 확인한다.
            Rect slot=new Rect(73+i%5*105,192+i/5*100,92,92); // 마지막 줄까지 구분선 안에 둔다.
            bool active=artIndex==index; // 현재 선택한 항목에 금색 테두리를 표시한다.
            Fill(slot,active?new Color(1,.67f,.02f):slot.Contains(Event.current.mousePosition)?Color.white:navy); // 마우스가 가리키는 항목을 구분한다.
            float edge=active?5:2; // 선택한 카드의 바깥 선을 강조한다.
            Art("Cards/"+item.Key,new Rect(slot.x+edge,slot.y+edge,slot.width-edge*2,slot.height-edge*2),ScaleMode.ScaleAndCrop); // 잘리지 않은 전체 그림은 오른쪽에서 보여 준다.
            if(GUI.Button(slot,"",GUIStyle.none)){SelectArt(index);Cue("01");return;} // 그림을 눌러 두 가지 모습을 조회한다.
        }
        Art("Frame/Panel",new Rect(608,125,602,456)); // 카드와 소환수의 비교 영역을 통일한다.
        Art("Control/Tab",new Rect(637,149,543,58)); // 소환수 이름과 번호를 상단에 배치한다.
        Label(new Rect(647,149,505,58),entry.Key+"    "+(en?entry.En:entry.Ko),21); // 이름이 같은 소환수를 구분한다.
        ArtPair(new Rect(649,229,239,239),new Rect(929,229,239,239),entry.Key); // 카드와 소환된 모습을 나란히 비교한다.
        Fill(new Rect(908,232,2,264),new Color(.74f,.55f,.27f,.55f)); // 두 용도를 구분한다.
        Ink(new Rect(646,472,245,37),en?"Card artwork":"카드 원화",18); // 왼쪽의 용도를 표시한다.
        Ink(new Rect(926,472,245,37),en?"On the field":"전장 소환 모습",18); // 오른쪽의 용도를 표시한다.
        string state=entry.Playable!=null?(en?"Deck card":"편성 카드"):entry.Key=="EX-07"?(en?"Fusion only":"합체 전용"):(en?"Concept only":"원화 전용"); // 게임 등록과 단순 원화 열람을 명확히 나눈다.
        Ink(new Rect(640,516,537,38),state+"   ·   "+(en?"Viewing does not grant a card.":"열람해도 보유 수량은 바뀌지 않습니다."),16); // 보유하지 않은 카드의 열람을 안내한다.
        Fill(new Rect(80,587,1120,2),new Color(.74f,.55f,.27f,.62f)); // 아래에 탐색 버튼을 구분한다.
        if(Button(new Rect(101,601,207,62),en?"<   Previous":"<   이전 원화",18)){SelectArt((artIndex+SummonArt.All.Length-1)%SummonArt.All.Length);return;} // 첫 그림에서 뒤로 가면 마지막 그림으로 이동한다.
        if(Button(new Rect(346,601,207,62),en?"Next   >":"다음 원화   >",18)){SelectArt((artIndex+1)%SummonArt.All.Length);return;} // 끝까지 둘러본 뒤 첫 그림으로 순환한다.
        if(Button(new Rect(734,601,353,62),en?"Back to collection":"소환수 도감으로",19))SelectArt(-1); // 원래 보유 목록과 보고 있던 페이지를 유지한다.
    }
}
