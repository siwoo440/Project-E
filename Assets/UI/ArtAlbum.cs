using UnityEngine; // 도감의 카드와 전장 모습을 독립된 크기로 그린다.
public sealed partial class Arena // 소환수 도감에서 전체 원화를 살펴본다.
{
    int artIndex=-1; // 음수이면 보유 카드 목록을 표시한다.
    static void ArtPair(Rect left,Rect right,string id,string finish) // 두 장의 파일을 같은 관리 번호로 조회한다.
    {
        var texture=ArtTexture("Cards/"+id); // 원화마다 다른 가로세로 비율을 유지한다.
        if(texture!=null) // 비어 있는 원화에는 다른 카드가 섞이지 않게 한다.
        {
            float scale=Mathf.Min((left.width-14)/texture.width,(left.height-14)/texture.height); // 장식 안에 원화를 전부 맞춘다.
            var frame=new Rect(0,0,texture.width*scale+14,texture.height*scale+14);frame.center=left.center; // 세로형과 정사각형의 중심을 통일한다.
            GUI.DrawTexture(new Rect(frame.x+frame.width*.037f,frame.y+frame.height*.037f,frame.width*.926f,frame.height*.926f),texture,ScaleMode.ScaleToFit); // 그림 모서리가 테두리 밖으로 튀어나오지 않도록 맞춘다.
            Art("Frame/Rim"+finish,frame); // 선택된 분류를 따라 원화의 테두리를 씌운다.
        }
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
            Grade(new Rect(tab.x+(group==i?35:15),tab.y+7,group==i?54:71,34),SummonArt.Groups[i]); // EX도 전용 투명 글자 이미지로 표시한다.
        }
        for(int i=0;i<20 && group*20+i<SummonArt.All.Length;i++) // 다섯 열의 작은 그림을 제공한다.
        {
            int index=group*20+i;var item=SummonArt.All[index]; // 각 슬롯의 실제 소환수를 확인한다.
            Rect slot=new Rect(73+i%5*105,192+i/5*100,92,92); // 마지막 줄까지 구분선 안에 둔다.
            bool active=artIndex==index; // 현재 선택한 항목에 금색 테두리를 표시한다.
            if(active || slot.Contains(Event.current.mousePosition))Fill(new Rect(slot.x-3,slot.y-3,98,98),active?gold:Color.white); // 등급 테두리 바깥에만 선택 표시를 둔다.
            var tile=ArtTexture("Cards/"+item.Key); // 미리보기와 카드의 표시 기준을 같게 한다.
            if(tile!=null)DrawCover(new Rect(slot.x+3,slot.y+3,86,86),tile); // 세로 원화의 머리가 잘리지 않게 윗부분을 맞춘다.
            Art("Frame/Rim"+SummonArt.Groups[group],slot); // EX 묶음은 전투 등급과 별개로 오팔 무늬를 표시한다.
            ElementIcon(new Rect(slot.x+3,slot.yMax-25,22,22),item.Element); // 확인된 원소만 미리보기에 올린다.
            if(GUI.Button(slot,"",GUIStyle.none)){SelectArt(index);Cue("01");return;} // 그림을 눌러 두 가지 모습을 조회한다.
        }
        Art("Frame/Panel",new Rect(608,125,602,456)); // 카드와 소환수의 비교 영역을 통일한다.
        Art("Control/Tab",new Rect(637,149,543,58)); // 소환수 이름과 번호를 상단에 배치한다.
        Grade(new Rect(661,161,67,33),SummonArt.Groups[group]); // 선택한 분류 글자 이미지를 확대 패널에서도 보여 준다.
        Label(new Rect(727,149,350,58),entry.Key+"   "+(en?entry.En:entry.Ko),18); // 이름이 같은 원화는 번호로 구분한다.
        ElementIcon(new Rect(1083,158,39,39),entry.Element); // 확인한 속성 보석을 이름 오른쪽에 배치한다.
        ArtPair(new Rect(649,229,239,239),new Rect(929,229,239,239),entry.Key,SummonArt.Groups[group]); // 카드와 소환된 모습을 나란히 비교한다.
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
