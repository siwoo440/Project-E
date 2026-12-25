using UnityEngine; // 화면 요소를 렌더링한다.
using System.IO; // 게임에 포함한 PNG를 읽는다.
using System.Collections.Generic; // 그림을 중복해서 읽지 않는다.
public sealed partial class Arena // 타이틀과 아카데미 로비를 연결한다.
{
    static readonly Dictionary<string,Texture2D> cache=new Dictionary<string,Texture2D>(); // 자주 사용하는 UI 텍스처를 보관한다.
    static Texture2D ArtTexture(string name) // 화면 전체와 시트 일부를 그릴 때 같은 원본 캐시를 사용한다.
    {
        if(!cache.TryGetValue(name,out var image)) // 첫 요청일 때만 PNG를 로드한다.
        {
            var file=Path.Combine(Application.streamingAssetsPath,name+".png"); // 게임 폴더의 이미지를 선택한다.
            if(!File.Exists(file))return null; // 누락된 리소스로 진행을 중단하지 않는다.
            image=new Texture2D(2,2);image.LoadImage(File.ReadAllBytes(file),true);image.filterMode=artworkFilter;cache.Add(name,image); // 이후 읽는 원화에도 확인한 필터 방식을 적용한다.
        }
        return image; // 그림 전체와 개별 애니메이션 프레임이 같은 데이터를 읽는다.
    }
    static void Art(string name,Rect rect,ScaleMode mode=ScaleMode.StretchToFill) // 배경과 투명 레이어를 그린다.
    {
        var image=ArtTexture(name); // 이전 요청에서 보관한 원화를 찾는다.
        if(image!=null)GUI.DrawTexture(rect,image,mode,true); // 투명한 부분은 배경을 유지한다.
    }
    static Rect ButtonFace(Rect area) // 버튼 외곽에 네모난 배경을 남기지 않고 입력 상태를 표시한다.
    {
        if(GUI.enabled && area.Contains(Event.current.mousePosition))area.y+=GUIUtility.hotControl!=0?1:-2; // 마우스를 올리면 살짝 떠오르고 누르면 내려간다.
        return area; // 실제 클릭 범위와 분리한 그림 위치를 반환한다.
    }
    bool Button(Rect r,string name,int size=21) // 금장 버튼과 입력 영역을 일치시킨다.
    {
        var face=ButtonFace(r);Art("Blue",face); // 실루엣에 맞춰 원화만 움직인다.
        Label(face,name,size);bool click=GUI.Button(r,"",GUIStyle.none);if(click)Cue("01");return click; // 버튼 위에 글자를 그린 후 클릭을 받는다.
    }
    static void MenuPanel(Rect panel) // 타이틀과 로비의 세로 메뉴를 같은 원화로 구성한다.
    {
        Art("Frame/Menu",panel); // 모서리 장식과 별이 있는 금장 패널을 배치한다.
        var logo=new Rect(panel.x+panel.width*.135f,panel.y+panel.height*.042f,panel.width*.73f,panel.height*.2f); // 별 장식을 피해서 남색 머리글의 중앙에 맞춘다.
        Art("Title",logo,ScaleMode.ScaleToFit); // 화면마다 로고의 원래 비율을 유지한다.
    }
    void Lobby() // 경기와 카드 관리로 연결되는 출전 준비 화면이다.
    {
        Art("Campus",new Rect(0,0,1280,720)); // 동아리실을 배경으로 표시한다.
        MenuPanel(new Rect(46,30,539,660)); // 좌측 메뉴 뒤의 실내 배경만 가린다.
        var status=new Rect(90,212,451,51); // 로고 아래에 상태를 한 줄로 정리한다.
        Art("Control/ListRow",status); // 메뉴 버튼과 구분된 얇은 테두리의 상태판을 둔다.
        if(screen=="Lobby") // 로비에서만 오른쪽의 재화와 업적 영역을 그린다.
        {
            Ink(status,prefs.English?"Arclight":"아크라이트",22); // 왼쪽 메뉴에는 아카데미 이름만 가운데 정렬한다.
            CampusWallet(false); // 재화 두 종류를 업적 영역 위로 분리한다.
            CampusPanel(); // 루미와 진행도에 맞는 안내를 함께 그린다.
        }
        else Ink(status,"소환 리그   /   1막",22); // 경기 선택 화면은 기존 리그 제목을 유지한다.
        if(screen=="Stages") // 스테이지 선택 목록이다.
        {
            StageList(); // 경기별 상세 정보를 확인한 뒤 출전할 수 있게 한다.
        }
        else // 아카데미의 기능을 고른다.
        {
            bool ready=profile.ValidDeck; // 경기 진입과 덱 보완 중 표시할 기능을 정한다.
            if(CampusButton(0,ready?"경기 선택":"미완성 덱 편집",ready?0:1))screen=ready?"Stages":"Deck"; // 덱이 미완성이면 카드 그림으로 편집을 안내한다.
            if(CampusButton(1,"덱 편성"))screen="Deck"; // 덱 편집을 연다.
            if(CampusButton(2,"소환수 도감"))screen="Collection"; // 소환수를 살펴본다.
            if(CampusButton(3,prefs.English?"Shop":"상점"))OpenShop(); // 상점 진열대를 연다.
            if(CampusButton(4,profile.TutorialDone?"실습 복습":"실습 안내"))Enroll(); // 수료한 사용자는 다시 실습한다.
            if(CampusButton(5,"시작 화면"))screen="Start"; // 타이틀로 돌아간다.
        }
    }
    static readonly string[] campusIcons={"Duel","Deck","Album","Shop","Lesson","Home"}; // 로비의 그림을 기능 순서대로 둔다.
    static Rect CampusSlot(int index) // 메뉴 그룹에 공통 여백을 적용한다.
    {
        if(index==0)return new Rect(87,268,456,93); // 경기 선택을 가장 크게 표시한다.
        if(index==1)return new Rect(87,364,456,84); // 덱 편성에 두 번째 줄을 할당한다.
        return new Rect(94+(index%2)*228,468+(index-2)/2*88,214,74); // 나머지는 두 열에 맞춘다.
    }
    static void CampusDivider(float x,float y,float h,Color color) // 양 끝에 작은 마름모가 달린 세로 구분선을 그린다.
    {
        Fill(new Rect(x-.5f,y-h,1,2*h),color); // 그림과 문구 사이를 가른다.
        var old=GUI.matrix; // 회전 전 화면 배율을 보관한다.
        for(int i=-1;i<=1;i+=2) // 구분선 양 끝에 같은 장식을 단다.
        {
            GUI.matrix=Diagonal(new Vector2(x,y+i*h)); // 중심을 유지하며 사각형을 돌린다.
            Fill(new Rect(-2,-2,4,4),color);GUI.matrix=old; // 다음 요소에서 회전이 누적되지 않게 한다.
        }
    }
    bool CampusButton(int index,string title,int icon=-1) // 기능별 그림과 글자를 한 묶음으로 배치한다.
    {
        var slot=CampusSlot(index);var face=ButtonFace(slot); // 그림과 배경을 함께 움직인다.
        bool wide=index<2,over=GUI.enabled && slot.Contains(Event.current.mousePosition); // 크기와 선택 상태를 구한다.
        float y=face.center.y; // 문구와 장식의 세로축을 맞춘다.
        if(wide || over)Art(over?"Control/Selected":"Blue",face); // 마우스를 올리면 금색으로 바꾼다.
        else // 보조 메뉴에는 양피지와 금테를 적용한다.
        {
            RoundBand(new Rect(face.x,face.y+3,face.width,face.height),new Color(.29f,.15f,.07f,.28f),12); // 그림자로 버튼 두께를 표현한다.
            RoundBand(face,new Color(.49f,.28f,.12f),12); // 갈색 바깥 테를 두른다.
            RoundBand(new Rect(face.x+1.5f,face.y+1.5f,face.width-3,face.height-3),new Color(1,.83f,.48f),11); // 안쪽에 금테를 더한다.
            Art("Control/ListRow",new Rect(face.x+1,face.y+1,face.width-2,face.height-2)); // 실습 업적과 같은 바탕을 쓴다.
        }
        float size=wide?(index==0?67:59):51; // 버튼 높이에 맞게 그림을 축소한다.
        float center=face.x+(wide?88:42); // 각 열의 아이콘 중심을 고정한다.
        Art("Icon/Menu"+campusIcons[icon<0?index:icon],new Rect(center-size/2,y-size/2,size,size),ScaleMode.ScaleToFit); // 원본 비율을 유지한다.
        bool dark=wide && !over; // 파란 바탕 위에서는 흰 글자를 사용한다.
        CampusDivider(face.x+(wide?143:80),y,wide?19:14,dark?new Color(1,.83f,.48f,.82f):new Color(.70f,.45f,.18f,.8f)); // 아이콘 구획을 표시한다.
        var text=new Rect(face.x+(wide?151:84),face.y,wide?232:117,face.height); // 긴 이름도 그림과 겹치지 않게 한다.
        int font=index==0?26:wide?23:18; // 경기 선택을 가장 크게 강조한다.
        if(dark)Label(text,title,font);else Ink(text,title,font); // 배경과 명암 차이를 유지한다.
        bool clicked=GUI.Button(slot,"",GUIStyle.none); // 그림과 문구를 포함한 전체를 누르게 한다.
        if(clicked)Cue("01"); // 활성화될 때 한 번만 효과음을 낸다.
        return clicked; // 해당 메뉴의 이동 처리에 전달한다.
    }
}
