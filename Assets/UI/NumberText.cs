using System.Collections.Generic; // 텍스트의 크기와 위치를 재사용한다.
using UnityEngine; // 게임에 포함된 글꼴을 불러와 IMGUI에 그린다.

internal static class NumberText // 글자와 숫자가 섞인 문구의 배치를 담당한다.
{
    static Font body,numbers; // 일반 문구와 수치에 쓰는 글꼴을 나눈다.
    static readonly Dictionary<int,GUIStyle> styles=new Dictionary<int,GUIStyle>(); // 매 프레임 글꼴 스타일을 새로 만들지 않는다.
    static readonly Dictionary<(string,int,int),Run[]> layouts=new Dictionary<(string,int,int),Run[]>(); // 문구와 크기 및 표시 폭이 같으면 배치 결과를 공유한다.
    struct Run // 같은 글꼴을 사용하는 한 구간의 표시 정보다.
    {
        public GUIStyle Style; // 이 구간의 글꼴과 크기를 보관한다.
        public GUIContent Content; // 원문의 공백까지 그대로 보존한다.
        public float X,Y,Width,Left; // 가운데와 왼쪽을 각각 기준으로 하는 위치를 함께 보관한다.
    }
    public static void Load(Font fallback,bool capturing) // 씬을 열 때 숫자 글꼴이 정상인지 확인한다.
    {
        styles.Clear();layouts.Clear(); // 이전 씬의 스타일과 글자 폭이 남지 않게 한다.
        body=fallback;numbers=Resources.Load<Font>("Fonts/LilitaOne-Regular"); // 운영체제에 설치되지 않은 기기에서도 같은 숫자를 사용한다.
        foreach(char c in "0123456789./%") // 전투·덱 편성·설정에서 사용하는 수치 기호를 점검한다.
        {
            if(numbers!=null && numbers.HasCharacter(c))continue; // 숫자와 구분 기호가 모두 있는지 확인한다.
            numbers=null; // 파일이 빠진 빌드에서도 기존 글꼴로 값을 읽을 수 있게 한다.
            Debug.LogError("숫자 글꼴 또는 글리프 누락 "+c);return; // 빌드 검수 기록에 누락된 문자를 남긴다.
        }
        if(capturing)Debug.Log("숫자 글꼴 확인 "+numbers.name+" 0123456789./%"); // 플레이어의 실제 글꼴 로딩을 검증한다.
    }
    static GUIStyle Style(int size,bool numeric) // 글자 높이를 맞추고 정렬을 통일한다.
    {
        int key=numeric?size:-size; // 같은 크기의 두 글꼴을 구분한다.
        if(styles.TryGetValue(key,out var style))return style; // 이미 측정한 크기의 스타일을 재사용한다.
        bool special=numeric && numbers!=null; // 전용 글꼴을 읽지 못하면 기본 굵은 글꼴을 유지한다.
        style=new GUIStyle{font=special?numbers:body,fontStyle=special?FontStyle.Normal:FontStyle.Bold,alignment=TextAnchor.MiddleLeft}; // 두 글꼴 모두 같은 중앙선을 쓴다.
        style.fontSize=special?Mathf.RoundToInt(size*1.1f):size; // 숫자의 실제 높이를 한글과 맞춘다.
        style.normal.textColor=Color.white; // 표시 위치마다 선택한 기존 글자색을 적용한다.
        styles.Add(key,style);return style; // 전장과 메뉴가 같은 글꼴 설정을 사용한다.
    }
    public static GUIStyle Digits(int size)=>Style(size,true); // 유닛의 외곽선에도 본문과 같은 전용 글꼴을 제공한다.
    static bool Digit(char c)=>c>='0' && c<='9'; // 게임에서 사용하는 십진 숫자를 구분한다.
    static bool Numeric(string line,int i) // 소수점과 비율 표기를 숫자와 같은 글꼴로 묶는다.
    {
        if(Digit(line[i]))return true; // 한 자리와 여러 자리 수를 동일하게 처리한다.
        if(i==0 || !Digit(line[i-1]))return false; // 문장부호와 일반 문구는 본문 글꼴을 유지한다.
        return line[i]=='%' || ((line[i]=='.' || line[i]=='/') && i+1<line.Length && Digit(line[i+1])); // 75%, 1.5, 10/10을 끊지 않는다.
    }
    static Run[] Layout(string text,int size,int width) // 표시할 내용을 줄마다 측정해 가운데에 맞춘다.
    {
        var lines=text.Split('\n');var runs=new List<Run>(); // 대사와 카드 설명의 기존 줄바꿈을 보존한다.
        float height=Style(size,false).lineHeight; // 글자와 숫자에 같은 줄 간격을 적용한다.
        for(int row=0;row<lines.Length;row++) // 여러 줄의 중심을 각각 계산한다.
        {
            string line=lines[row];int first=runs.Count; // 이 줄의 첫 구간을 기억한다.
            float y=(row-(lines.Length-1)*.5f)*height; // 전체 문구의 세로 중심에서 해당 줄까지의 거리다.
            for(int fontSize=size;;fontSize--) // 실제 너비가 넘칠 때에만 이 줄의 글자를 함께 줄인다.
            {
                float x=0; // 왼쪽에서부터 각 구간의 너비를 누적한다.
                for(int start=0;start<line.Length;) // 숫자와 일반 문구가 바뀌는 지점에서만 나눈다.
                {
                    bool numeric=Numeric(line,start);int end=start+1; // 첫 문자로 사용할 글꼴을 정한다.
                    while(end<line.Length && Numeric(line,end)==numeric)end++; // 같은 글꼴을 쓰는 연속 구간을 찾는다.
                    var content=new GUIContent(line.Substring(start,end-start)); // 화면에 출력할 실제 문자열을 담는다.
                    var style=Style(fontSize,numeric);float advance=style.CalcSize(content).x; // 각 글꼴의 실제 폭을 측정한다.
                    runs.Add(new Run{Style=style,Content=content,X=x,Left=x,Y=y,Width=advance}); // 현재 구간의 그리기 정보를 저장한다.
                    x+=advance;start=end; // 다음 문구를 겹치지 않게 배치한다.
                }
                if(x>width && fontSize>11){runs.RemoveRange(first,runs.Count-first);continue;} // 긴 번역문이나 누적 보상도 영역 안에 맞춘다.
                for(int i=first;i<runs.Count;i++){var run=runs[i];run.X-=x*.5f;runs[i]=run;} // 숫자까지 포함한 한 줄의 중앙을 기준점에 맞춘다.
                break; // 너비가 맞으면 다음 줄을 배치한다.
            }
        }
        return runs.ToArray(); // 매 프레임 재측정하지 않도록 결과를 캐시에 넘긴다.
    }
    public static bool Draw(Rect area,string text,int size,bool left=false) // 대사와 수치에 동일한 글꼴 측정 방식을 사용한다.
    {
        if((!left && numbers==null) || string.IsNullOrEmpty(text))return false; // 글꼴이 없거나 빈 문구라면 원래 표시 방식을 사용한다.
        int i=0;while(i<text.Length && !Digit(text[i]))i++; // 숫자가 처음 나타나는 곳을 찾는다.
        if(!left && i==text.Length)return false; // 숫자가 없는 기존 가운데 정렬 문구는 일반 라벨을 유지한다.
        if(Event.current.type!=EventType.Repaint)return true; // 입력 이벤트에는 그리기 비용을 들이지 않는다.
        int width=Mathf.FloorToInt(area.width);var key=(text,size,width); // 이동하는 전장에서도 같은 배치 결과를 사용한다.
        if(!layouts.TryGetValue(key,out var runs)) // 새 문자열만 글꼴별로 나눈다.
        {
            if(layouts.Count>=512)layouts.Clear(); // 장시간 플레이에서 골드 등 가변 수치의 메모리 증가를 제한한다.
            layouts[key]=runs=Layout(text,size,width); // 한글과 숫자를 함께 측정한 결과를 저장한다.
        }
        foreach(var run in runs) // 각 구간의 글꼴만 구분하고 위치와 색상은 기존 UI에 맞춘다.
        {
            var box=new Rect(left?area.x+run.Left:area.center.x+run.X,area.y+run.Y,run.Width,area.height); // 구간을 원래 컨트롤의 중앙에 배치한다.
            run.Style.Draw(box,run.Content,false,false,false,false); // 버튼과 드래그의 입력 영역을 바꾸지 않고 문구를 그린다.
        }
        return true; // 원래 라벨이 같은 문구를 한 번 더 그리지 않게 한다.
    }
}
