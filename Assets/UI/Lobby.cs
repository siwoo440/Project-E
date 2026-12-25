using UnityEngine; // 화면 요소를 렌더링한다.
using System.IO; // 게임에 포함한 PNG를 읽는다.
using System.Collections.Generic; // 그림을 중복해서 읽지 않는다.
public sealed partial class Arena // 타이틀과 아카데미 로비를 연결한다.
{
    static readonly Dictionary<string,Texture2D> cache=new Dictionary<string,Texture2D>(); // 자주 사용하는 UI 텍스처를 보관한다.
    static void Art(string name,Rect rect,ScaleMode mode=ScaleMode.StretchToFill) // 배경과 투명 레이어를 그린다.
    {
        if(!cache.TryGetValue(name,out var image)) // 첫 요청일 때만 PNG를 로드한다.
        {
            var file=Path.Combine(Application.streamingAssetsPath,name+".png"); // 게임 폴더의 이미지를 선택한다.
            if(!File.Exists(file))return; // 누락된 리소스로 진행을 중단하지 않는다.
            image=new Texture2D(2,2);image.LoadImage(File.ReadAllBytes(file),true);cache.Add(name,image); // 실제 크기로 로드하고 CPU 복제본을 해제한다.
        }
        GUI.DrawTexture(rect,image,mode,true); // 투명한 부분은 배경을 유지한다.
    }
    bool Button(Rect r,string name,int size=21) // 금장 버튼과 입력 영역을 일치시킨다.
    {
        Art("Blue",r);if(r.Contains(Event.current.mousePosition))Fill(r,new Color(1,1,1,.11f)); // 마우스 위치에 반응한다.
        Label(r,name,size);bool click=GUI.Button(r,"",GUIStyle.none);if(click)Cue("01");return click; // 버튼 위에 글자를 그린 후 클릭을 받는다.
    }
    void Lobby() // 경기와 카드 관리로 연결되는 출전 준비 화면이다.
    {
        Art("Campus",new Rect(0,0,1280,720)); // 동아리실을 배경으로 표시한다.
        Fill(new Rect(48,44,535,632),new Color(.035f,.08f,.22f,.89f)); // 메뉴 글자를 읽을 수 있도록 명도를 낮춘다.
        Art("Title",new Rect(140,66,350,117)); // 게임 로고를 표시한다.
        Label(new Rect(62,191,503,59),screen=="Lobby"?"아크라이트   ·   "+profile.Gold+" G     인장 "+profile.Seals:"소환 리그   /   1막",25); // 현재 상태를 표시한다.
        if(profile.Unlocked>Match.Names.Length && screen=="Lobby") // 전 경기를 마친 저장에서만 완료 안내를 표시한다.
        {
            Art("Control/Tab",new Rect(706,495,481,94)); // 로비 오른쪽에 수료 배너를 그린다.
            Label(new Rect(724,496,421,93),prefs.English?"Act 1 cleared   ·   4 / 4":"1막 경기 완료   ·   4 / 4",25); // 해금된 모든 경기의 승리를 알린다.
        }
        if(screen=="Stages") // 스테이지 선택 목록이다.
        {
            for(int i=0;i<Match.Names.Length;i++) // 기획서 순서대로 나열한다.
            {
                bool open=profile.Unlocked>i;GUI.enabled=open && draft==null; // 이전 경기를 클리어해야 해금한다.
                if(Button(new Rect(102,262+i*72,428,65),(i+1)+"   "+Match.Names[i]+(open?"":"    · 잠김"))){selectedStage=i+1;OpenGame();} // 고른 경기를 시작한다.
            }
            GUI.enabled=draft==null;if(Button(new Rect(166,573,300,62),"로비로"))screen="Lobby"; // 로비로 돌아간다.
        }
        else // 아카데미의 기능을 고른다.
        {
            if(Button(new Rect(105,276,420,80),profile.ValidDeck?"경기 선택":"미완성 덱 편집"))screen=profile.ValidDeck?"Stages":"Deck"; // 덱 조건을 먼저 확인한다.
            if(Button(new Rect(105,366,420,80),"덱 편성"))screen="Deck"; // 덱 편집을 연다.
            if(Button(new Rect(105,456,420,80),"소환수 도감"))screen="Collection"; // 도감으로 이동한다.
            if(Button(new Rect(105,546,205,80),profile.TutorialDone?"실습 복습":"실습 안내",18))Enroll(); // 학습 상태에 따라 다시 볼 수 있다.
            if(Button(new Rect(320,546,205,80),"시작 화면",18))screen="Start"; // 타이틀로 돌아간다.
        }
    }
}
