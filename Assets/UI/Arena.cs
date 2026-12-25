using UnityEngine; // 장면과 사용자 입력을 연결한다.

public sealed partial class Arena : MonoBehaviour // 전투 장면의 화면과 이벤트를 관리한다.
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] // 장면을 연 직후 화면을 준비한다.
    static void Launch() => new GameObject("Project E").AddComponent<Arena>(); // 별도 프리팹 없이 게임을 실행한다.
    Font korean; // 한글을 표시할 글꼴을 보관한다.
    void Awake() // 게임을 처음 열 때 렌더링을 설정한다.
    {
        korean=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Arial"},26); // 운영체제의 한글 글꼴을 사용한다.
        capturing=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-projectEScreens")>=0; // 촬영 모드를 미리 판별한다.
        saveSlot=capturing?0:Mathf.Clamp(PlayerPrefs.GetInt("ProjectE.LastSlot",0),0,2); // 마지막으로 사용한 유효 슬롯을 가리킨다.
        NumberText.Load(korean,capturing); // 번들에 포함된 숫자 글꼴과 대체 글꼴을 등록한다.
        AudioSetup(); // 촬영 음소거를 첫 프레임부터 유지한다.
        Application.targetFrameRate=60; // 기본 프레임 속도를 설정한다.
        if(!capturing)ApplyDisplay(prefs.Video); // 일반 실행에서만 이미 확인한 화면 선택을 복원한다.
    }
    static Rect Tile(int i) => new Rect(132+(Board.X(i)-1)*145,127+(Board.Y(i)-1)*85,145,85); // 전장의 칸을 논리 화면 좌표에 대응시킨다.
    static void Fill(Rect r,Color color) // 지정한 영역에 단색 배경을 표시한다.
    {
        var old=GUI.color; GUI.color=color; // 원래 색을 보관하고 임시 색을 지정한다.
        GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=old; // 사각형을 그린 다음 색을 복구한다.
    }
    static Matrix4x4 Diagonal(Vector2 pivot) // 체크와 화살촉을 그릴 때 두 획의 교점을 기준으로 기울인다.
    {
        return GUI.matrix*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,45),Vector3.one); // 논리 좌표에서 회전과 이동을 적용한 뒤 화면 배율과 여백을 한 번만 반영한다.
    }
    static void Label(Rect r,string text,int size=20) // 크기를 지정한 중앙 정렬 텍스트를 표시한다.
    {
        text=Lingo.Text(text,prefs.English); // 번역 결과에 따라 폭을 조절한다.
        if(NumberText.Draw(r,text,size))return; // 번역된 문구에서 숫자 부분에만 전용 글꼴을 사용한다.
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=size,fontStyle=FontStyle.Bold,wordWrap=true}; // 일반 문구의 크기와 정렬을 지정한다.
        if(prefs.English && !text.Contains("\n"))while(style.fontSize>11 && style.CalcSize(new GUIContent(text)).x>r.width)style.fontSize--; // 긴 영문 카드명을 한 줄에 맞춘다.
        GUI.Label(r,text,style); // 문자열을 출력한다.
    }
    void OnGUI() // 화면 비율에 맞춰 전장을 그린다.
    {
        if(Event.current.type==EventType.Repaint) paints++; // 실제 게임 프레임만 기록한다.
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f); // 기본 해상도의 비율을 유지한다.
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1)); // 여백을 균등하게 나눈다.
        if(korean!=null) GUI.skin.font=korean; // 한글 글꼴을 적용한다.
        GUI.skin.button.fontSize=18; // 버튼의 기본 글자 크기를 정한다.
        if(screen=="Battle") // 메뉴에서는 전장 렌더링을 생략한다.
        {
            Art("Duel",new Rect(0,0,1280,720)); // 응원석과 학원 운동장을 그린다.
            Fill(new Rect(127,122,1025,350),new Color(.92f,.68f,.31f)); // 전장 외곽의 황금 테두리를 두른다.
            for(int i=0;i<Board.Count;i++)Art(Board.Home(i)?"Tile/Ally":Board.X(i)==4?"Tile/Neutral":"Tile/Enemy",Tile(i)); // 3열씩 양 진영과 중립 열을 구분한다.
        }
        RouteControls(Event.current); // 메뉴와 키 입력 대기를 먼저 처리한 뒤 아래 화면에 넘긴다.
        GUI.enabled=draft==null; // 설정 중에는 뒤쪽 화면의 버튼을 막는다.
        Overlay(); // 전투 정보를 전장 위에 표시한다.
        GUI.enabled=true;OptionsMenu(); // 정지 메뉴를 최상단에 표시한다.
    }
    partial void Overlay(); // 추가 정보 표시에 사용할 지점을 선언한다.
}
