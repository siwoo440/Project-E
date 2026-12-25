using System.Collections; // 프레임이 끝난 뒤 화면을 받는다.
using System.IO; // 캡처한 이미지를 저장한다.
using UnityEngine; // 플레이어의 렌더링 결과를 읽는다.
public sealed partial class Arena // 실제 게임 창의 프레임 버퍼만 기록한다.
{
    const string Lib="user32.dll"; // 검수 플레이어의 자기 창만 처리하는 플랫폼 함수를 사용합니다.
    delegate bool Visit(System.IntPtr h,System.IntPtr info); // 현재 렌더 스레드 소유 창을 식별합니다.
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern uint GetCurrentThreadId(); // 게임 스레드 식별자를 얻습니다.
    [System.Runtime.InteropServices.DllImport(Lib)] static extern bool EnumThreadWindows(uint thread,Visit visit,System.IntPtr arg); // 스스로 생성한 게임 창을 찾습니다.
    [System.Runtime.InteropServices.DllImport(Lib,CharSet=System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetClassName(System.IntPtr h,System.Text.StringBuilder name,int count); // 검수 게임 플레이어 창인지 확인합니다.
    [System.Runtime.InteropServices.DllImport(Lib)] static extern int GetWindowLong(System.IntPtr h,int field); // 기존 게임 창 스타일을 보존합니다.
    [System.Runtime.InteropServices.DllImport(Lib)] static extern int SetWindowLong(System.IntPtr h,int field,int value); // 렌더 대상 창을 투명하게 설정합니다.
    [System.Runtime.InteropServices.DllImport(Lib)] static extern bool SetLayeredWindowAttributes(System.IntPtr h,uint key,byte alpha,uint flags); // 창이 사용자 화면에 나타나지 않도록 완전히 투명하게 둡니다.
    [System.Runtime.InteropServices.DllImport(Lib)] static extern bool SetWindowPos(System.IntPtr h,System.IntPtr z,int x,int y,int w,int hgt,uint flags); // 모니터 바깥의 비활성 영역에 렌더 표면을 유지합니다.
    static bool PrepareSurface(System.IntPtr handle,System.IntPtr arg) // 현재 검수 게임 내의 플레이어만 처리합니다.
    {
        var cname=new System.Text.StringBuilder(256); // 검수 실행 창의 유형을 담습니다.
        GetClassName(handle,cname,256); // 스레드 소유 창의 클래스 이름을 읽습니다.
        Debug.Log("RENDER HOST "+cname); // 어떤 렌더링 방식이 선택됐는지 기록합니다.
        if(cname.ToString()!="UnityWndClass")return true; // Unity가 아닌 다른 창에는 접근하지 않습니다.
        int style=GetWindowLong(handle,-20); // 검수 게임의 확장 스타일을 보존합니다.
        SetWindowLong(handle,-20,style|0x080800A0); // 비활성·투명·작업표시줄 제외 속성을 추가합니다.
        if(!SetLayeredWindowAttributes(handle,0,0,2))return false; // 완전 투명 처리가 되지 않으면 렌더 시도를 중단합니다.
        SetWindowPos(handle,new System.IntPtr(1),-24000,-24000,0,0,0x51); // 초점을 가져오지 않고 비가시 영역에서 프레임 생성을 요청합니다.
        return false; // 검수 게임에 필요한 단일 표면만 처리합니다.
    }
    void VerifySpeed(int selected) // 실사용 옵션을 건드리지 않고 실제 배속 입력과 확인 경로를 검사한다.
    {
        if(!capturing)throw new System.InvalidOperationException("검수 전용 배속 확인"); // 플레이어 설정의 쓰기 경로와 분리한다.
        screen="Battle";Begin();Settings(true); // 전투 화면에서 일시정지를 연다.
        SelectSpeed(1);SelectSpeed(2);draft.Mute=true; // 선택을 바꾼 뒤 취소할 변경을 만든다.
        if(draft.Speed!=2 || prefs.Speed!=0 || Time.timeScale!=0)throw new System.InvalidOperationException("배속 미리보기 오류"); // 일시정지를 유지하고 원본 설정을 보호한다.
        Settings(false); // 취소 버튼과 같은 경로로 복귀한다.
        if(draft!=null || prefs.Mute || prefs.Speed!=0 || Time.timeScale!=1f)throw new System.InvalidOperationException("배속 취소 오류"); // 변경한 두 옵션이 남지 않았는지 확인한다.
        Settings(true);SelectSpeed((selected+1)%3);SelectSpeed(selected); // 첫 번째 배속도 다른 선택에서 실제로 전환한다.
        Settings(false,true); // 확인을 실행하고 메모리에 반영한다.
        float expected=1f+selected*.5f; // 검수 대상의 실제 재생 배율을 계산한다.
        if(draft!=null || prefs.Speed!=selected || Time.timeScale!=expected)throw new System.InvalidOperationException("배속 확인 오류"); // 확인 후 시간 배율과 선택을 함께 확인한다.
        string path=Path.Combine(Application.temporaryCachePath,"speed-"+System.Guid.NewGuid().ToString("N")+".json"); // 검수마다 독립된 임시 파일을 사용한다.
        try // 실제 옵션과 같은 JSON 형식으로 저장하고 새 객체에 복원한다.
        {
            File.WriteAllText(path,JsonUtility.ToJson(prefs)); // 개인 설정 대신 검수 파일에만 쓴다.
            prefs=JsonUtility.FromJson<Options>(File.ReadAllText(path)); // 방금 저장한 데이터로 설정을 복원한다.
        }
        finally // 실패하더라도 이번 검수 파일을 남기지 않는다.
        {
            File.Delete(path); // 고유한 임시 설정만 지운다.
        }
        if(prefs==null || prefs.Rate!=expected || prefs.Speed!=selected || prefs.Mute)throw new System.InvalidOperationException("배속 복원 오류"); // 복원한 선택이 유지되어야 한다.
        Settings(true); // 복원된 상태를 실제 일시정지 메뉴에 표시한다.
        if(draft.Speed!=selected || Time.timeScale!=0)throw new System.InvalidOperationException("배속 메뉴 재진입 오류"); // 화면 진입 시 배속이 초기화되지 않도록 검사한다.
        Debug.Log("Speed OK "+expected.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+"x select cancel confirm restore"); // 확인한 배율과 검사 항목을 남긴다.
    }
    void LessonFrame(int target) // 세부 단계에 도달하는 실제 연습 동작을 재현한다.
    {
        Enroll(); // 실습마다 별도의 연습 경기로 초기화한다.
        for(int i=0;i<target;i++) // 앞선 안내 순서를 그대로 따른다.
        {
            if(!school.Accept(i,profile))throw new System.InvalidOperationException("실습 재현 오류 "+i); // 허용되지 않는 건너뛰기를 실패 처리한다.
        }
        if(school.Step!=target || profile.Learned!=(target==10) || profile.TutorialDone)throw new System.InvalidOperationException("실습 기록 오류 "+target); // 학습과 수료가 혼동되지 않도록 확인한다.
        Debug.Log("Lesson OK step "+school.Step+" unit "+school.Number); // 세부 안내와 일곱 단원의 대응을 남긴다.
    }
    int paints; // 검수 중 실제 그리기 횟수를 확인한다.
    IEnumerator Start() // 실행 인수에 명시한 경우에만 검수용 화면을 생성한다.
    {
        var args=System.Environment.GetCommandLineArgs(); int index=System.Array.IndexOf(args,"-projectEScreens"); // 캡처 대상을 찾는다.
        if(index<0 || index+1>=args.Length) yield break; // 일반 실행에는 영향을 주지 않는다.
        capturing=true;Application.runInBackground=true; // 창이 활성화되지 않아도 프레임을 그린다.
        yield return null; // 현재 플레이어 창의 초기화를 기다린다.
        if(Application.platform==RuntimePlatform.WindowsPlayer) EnumThreadWindows(GetCurrentThreadId(),PrepareSurface,System.IntPtr.Zero); // 본인 게임 창만 백그라운드로 유지한다.
        while(paints<5 && Time.realtimeSinceStartup<9f) yield return null; // 실제 출력 완료를 확인한다.
        if(paints<5){Application.Quit(2);yield break;} // 렌더링이 없으면 빈 이미지를 생성하지 않는다.
        Debug.Log("Capture "+SystemInfo.graphicsDeviceName+" "+Screen.width+" x "+Screen.height); // 검수한 장치와 해상도를 기록한다.
        string dir=Path.Combine(Application.dataPath,"..","Captures");Directory.CreateDirectory(dir); // 게임 내부에 별도 캡처 폴더를 만든다.
        foreach(string key in args[index+1].Split(',')) // 변경된 장면만 요청 순서대로 저장한다.
        {
            if(!System.Text.RegularExpressions.Regex.IsMatch(key,"^[A-Za-z0-9_]+$")) continue; // 파일명에 경로 문자를 허용하지 않는다.
            profile=new Profile{Unlocked=4}; selectedStage=1; // 검수용 프로필은 실제 저장과 분리한다.
            draft=null;prefs=new Options();Time.timeScale=1;screen=key; // 검수하려는 화면을 연다.
            if(key=="Settings" || key=="Speed1" || key=="Speed2")VerifySpeed(key=="Speed1"?0:key=="Speed2"?2:1); // 대표 캡처는 1.5배, 나머지는 배속별 확인용으로 쓴다.
            if(key=="Lesson" || key=="Push")LessonFrame(key=="Push"?5:0); // 기존 입학과 밀기 화면의 경로를 유지한다.
            else if(key.StartsWith("Lesson",System.StringComparison.Ordinal) && int.TryParse(key.Substring(6),out int step) && step>=1 && step<=10)LessonFrame(step); // 열 가지 중간 안내를 파일명으로 지정한다.
            if(key=="Boss"){selectedStage=4;screen="Battle";Begin();game.EnemyHp=3;game.Plans.Clear();game.Turn=3;game.Enemies();} // 체력 절반이 된 카이의 전환을 확인한다.
            if(key=="Practice" || key=="Nebula") // 긴 이름을 사용하는 두 일반전의 표시 상태를 따로 확인한다.
            {
                selectedStage=key=="Nebula"?3:2; // 열정관 실습전과 성운관 모의전의 실제 이름을 불러온다.
                screen="Battle";Begin(); // 해당 경기의 기본 배치 상태를 촬영한다.
            }
            if(key=="Fusion") // 정상 20장 덱의 순서만 바꾸어 합체 상황을 준비한다.
            {
                screen="Battle";Begin();var hand=game.Hand; // 초반 고정 손패를 받는다.
                var tanya=Card.Get("EX-01");int other=hand.DrawPile.IndexOf(tanya); // 나머지 탄야를 찾는다.
                hand.DrawPile[other]=hand.Held[0];hand.Held[0]=tanya; // 손패 크기와 총 수량을 보존한다.
                game.Place(0,16);game.Place(0,15);game.Fuse=true;game.Confirm();cutUntil=Time.time+3; // 배치 비용을 실제 차감하여 합체한다.
            }
            if(key=="Auto"){screen="Battle";Begin();game.Place(2,9);game.Place(2,15);game.Confirm();game.Fight.Act();due=Time.time+1.2f;} // 첫 이동 후 자동 전투의 방향을 확인한다.
            if(key=="Exchange"){selectedStage=2;screen="Battle";game=Match.Create(profile,2,true);picks.Clear();picks.Add(2);} // 첫 일반전의 교환 선택을 나타낸다.
            if(key=="HandEN"){screen="Battle";Begin();VerifyInput();Begin();prefs.English=true;} // 조작 검사 뒤 초기 여섯 장을 영문으로 표시한다.
            if(key=="Hand"){screen="Battle";Begin();} // 첫 턴 손패 여섯 장을 확인한다.
            if(key=="Complete"){profile=Walkthrough.Check(message=>Debug.Log(message));screen="Lobby";} // 새 저장으로 네 경기를 통과하고 재접속한 결과를 캡처한다.
            if(key=="BossWin") // 새 프로필로 보상까지 이어지는 경로를 검수한다.
            {
                screen="Battle";selectedStage=4;profile=new Profile(); // 새 캠페인의 초기값을 쓴다.
                for(int stage=1;stage<=3;stage++){var prior=ReviewPath.Play(profile,stage);profile.Award(prior.Attempt,prior.Result,stage);} // 이전 경기 세 곳의 첫 보상을 받는다.
                game=ReviewPath.Play(profile,4); // 보스 승리 후 실제 정산 동작을 사용한다.
            }
            if(key=="Result") // 첫 경기 성공 후 화면을 별도로 남긴다.
            {
                screen="Battle";profile=new Profile();Begin();game.Place(0,9);game.Place(1,8);game.Place(1,16);game.Place(2,2); // 비용 5를 실제로 사용한다.
                game.Confirm();while(game.Fight.Act()){}game.Settle(); // 게임 규칙으로 적 체력을 계산한다.
            }
            if(key=="Battle"){Begin();game.Place(2,9);game.Place(2,15);} // 실제 배치 규칙으로 두 기를 놓는다.
            yield return null;yield return null;yield return new WaitForEndOfFrame(); // 글꼴과 사용자 인터페이스가 그려지길 기다린다.
            yield return new WaitForSecondsRealtime(.4f);yield return new WaitForEndOfFrame(); // 그래픽 장치가 초기화될 때까지 기다린다.
            Debug.Log("Capturing "+key+" repaints "+paints); // 그리기 횟수와 화면을 기록한다.
            var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false); // 실제 출력 크기와 맞춘다.
            frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);frame.Apply(); // 게임 카메라의 화면만 받는다.
            File.WriteAllBytes(Path.Combine(dir,key+".png"),frame.EncodeToPNG());Destroy(frame); // PNG로 보관한 뒤 버퍼를 해제한다.
        }
        Application.Quit(); // 검수가 끝나면 배치 실행을 종료한다.
    }
}
