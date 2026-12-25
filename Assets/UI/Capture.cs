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
    static void StopFailedCapture(string message,string trace,LogType type) // 검수 전용 실행에서만 처리되지 않은 예외를 종료 코드로 알린다.
    {
        if(type==LogType.Exception)Application.Quit(2); // 오류가 난 촬영을 성공으로 기록하지 않는다.
    }
    void LessonFrame(int target) // 세부 단계에 도달하는 실제 연습 동작을 재현한다.
    {
        Enroll(false); // 전체 단계를 자동 재현할 때도 실습과 같은 판정을 사용한다.
        for(int i=0;i<target;i++) // 앞선 안내 순서를 그대로 따른다.
        {
            if(!school.Accept(i,profile))throw new System.InvalidOperationException("실습 재현 오류 "+i); // 허용되지 않는 건너뛰기를 실패 처리한다.
        }
        if(school.Step!=target || profile.Learned!=(target==10) || profile.TutorialDone)throw new System.InvalidOperationException("실습 기록 오류 "+target); // 학습과 수료가 혼동되지 않도록 확인한다.
        Debug.Log("Lesson OK step "+school.Step+" unit "+school.Number); // 세부 안내와 일곱 단원의 대응을 남긴다.
    }
    void CheckCardGrid(string key) // 실제 편성 목록의 모든 페이지와 선택을 임시 덱으로 검사한다.
    {
        screen="Deck";prefs.English=key.EndsWith("EN",System.StringComparison.Ordinal); // 한글과 영어 검수 조건을 선택한다.
        for(int i=0;i<gridCapacity;i++) // 카드끼리 겹치거나 하단 페이지 이동 영역을 침범하지 않아야 한다.
        {
            var rect=GridCardRect(i);if(rect.x<447 || rect.xMax>946 || rect.y<121 || rect.yMax>429)throw new System.InvalidOperationException("편성 카드 경계 오류"); // 프레임과 인접 영역의 간격을 확인한다.
            for(int j=0;j<i;j++)if(rect.Overlaps(GridCardRect(j)))throw new System.InvalidOperationException("편성 카드 겹침"); // 각 클릭 영역이 독립적이어야 한다.
        }
        var wave=Card.Get("EX-03");int owned=profile.Count(wave); // 웨이브 가디언을 한 장 뺐다가 되돌린다.
        if(!profile.Change(wave,-1))throw new System.InvalidOperationException("편성 취소 오류"); // 추가할 자리를 확보한다.
        query="guardian";filter=2;if(!Matches(wave) || Matches(Card.Get("N-01")))throw new System.InvalidOperationException("검색 오류"); // 영문 부분 검색과 등급 조건을 함께 적용한다.
        PickCard(wave);if(focused!=wave || profile.Count(wave)!=owned-1)throw new System.InvalidOperationException("단일 선택 오류"); // 먼저 선택했을 때 덱은 그대로 유지한다.
        PickCard(wave);if(profile.Count(wave)!=owned || !profile.ValidDeck)throw new System.InvalidOperationException("더블클릭 오류"); // 두 번째 입력으로 같은 카드가 한 장 추가돼야 한다.
        query="";filter=0;saveError=""; // 검색 검사를 마친 뒤 전체 목록으로 돌아간다.
        if(key.StartsWith("DeckPage",System.StringComparison.Ordinal)) // 두 번째와 세 번째 페이지에 모든 카드를 표시한다.
        {
            foreach(var card in Card.All)if(profile.Owned(card)==0)profile.Acquire(card); // 실제 사용자 계정과 분리된 임시 도감만 채운다.
            deckPage=key.Contains("Three")?2:1; // 마지막 장에 접근할 수 있는지 검수한다.
        }
        Debug.Log("Card grid OK "+key+" select search double click 20 cards"); // 입력 검사를 통과한 화면 이름을 기록한다.
    }
    void CaptureScreenState(string key) // 한 장면의 검색 조건과 설정이 다른 촬영에 섞이지 않게 한다.
    {
        ResetListingOrder();controlsOpen=false;listening=-1;shortcutDown.Clear(); // 조작 검수가 다른 캡처에 영향을 주지 않게 한다.
        reviewFlight=false;ClearFlight(); // 수동으로 맞춘 이동 시점을 다른 검수 장면으로 넘기지 않는다.
        SelectArt(-1); // 직전 검수에서 열린 원화 패널을 정리한다.
        traitProbe=-1;saveSlot=0;slotPicker=false; // 촬영마다 처음 슬롯을 가리키고 선택 패널을 닫는다.
        profile=new Profile{Unlocked=4};selectedStage=1; // 실사용 저장을 열지 않고 새 검수 프로필을 만든다.
        draft=null;prefs=new Options();Time.timeScale=1;screen=key; // 배속과 언어를 기본값으로 되돌린다.
        videoOpen=videoPicked=false; // 화면 설정을 촬영한 뒤 다른 검수 화면으로 상태를 넘기지 않는다.
        pauseChoice=PauseChoice.None; // 이전 화면의 경기 중단 요청이 다음 검수에 영향을 주지 않게 한다.
        routeTest=-1; // 이전 경로 검수의 가상 포인터가 남지 않게 한다.
        inspectTest=0; // 카드 안내 검수 상태를 장면마다 비운다.
        synergyTab=-1;opened=focused=lastCard=null;deckPage=bookPage=listPage=lastFilter=0;lastQuery=""; // 검수 중 다른 카드의 선택과 화면 번호를 초기화한다.
        filter=0;query="";saveError="";replace=false;exitPrompt=false; // 검색·등급·확인 창을 초기화한다.
        game=null;drag=-1;picks.Clear(); // 이전 경기와 교환 선택을 비운다.
        if(key=="ExitPrompt"){screen="Start";exitPrompt=true;return;} // 종료는 실행하지 않고 확인 창만 띄운다.
        bool deckTest=key=="DeckN" || key=="DeckR" || key=="DeckSR" || key=="DeckSSR" || key=="DeckEmpty" || key=="DeckFull" || key=="DeckEN"; // 기본 덱 촬영과 경계 조건을 분리한다.
        if(!deckTest && key!="CollectionEN")return; // 기본 타이틀·로비·경기 선택·덱·도감은 원래 상태를 보존한다.
        screen=deckTest?"Deck":"Collection"; // 실제 화면 처리기를 사용한다.
        prefs.English=key=="DeckEN" || key=="CollectionEN"; // 영문 검수 화면에서만 번역을 켠다.
        filter=key=="DeckN"?1:key=="DeckR"?2:key=="DeckSR"?3:key=="DeckSSR"?4:0; // 지정한 등급만 선택한다.
        if(key=="DeckEmpty")query="없는 카드"; // 20장 덱을 유지한 채 검색 결과가 없는 상태를 재현한다.
        foreach(var card in Card.All)if(profile.Owned(card)==0)profile.Acquire(card); // 미획득 카드도 한 장씩 채워 모든 등급을 검사한다.
        if(key=="DeckFull" || key=="DeckEN") // 도감 전체가 20종을 넘어도 합법적인 덱만 검수한다.
        {
            profile=Profile.MixedReviewDeck(true); // 화면 검사에 한해 규정 여덟 종과 신규 열두 종을 한 장씩 편성한다.
            foreach(var card in Card.All)if(profile.Owned(card)==0)profile.Acquire(card); // 편성하지 않은 네 종은 도감과 필터 확인용으로만 보유한다.
        }
        Debug.Log("Card screen "+key+" filter "+filter+" query "+query.Length+" en "+prefs.English+" deck "+profile.Deck.Length+" types "+System.Array.FindAll(Card.All,c=>profile.Count(c)>0).Length); // 임시 상태의 합계와 표시 조건을 기록한다.
    }
    int paints; // 검수 중 실제 그리기 횟수를 확인한다.
    IEnumerator Start() // 실행 인수에 명시한 경우에만 검수용 화면을 생성한다.
    {
        var args=System.Environment.GetCommandLineArgs(); int index=System.Array.IndexOf(args,"-projectEScreens"); // 캡처 대상을 찾는다.
        if(index<0 || index+1>=args.Length) yield break; // 일반 실행에는 영향을 주지 않는다.
        capturing=true;Application.runInBackground=true; // 창이 활성화되지 않아도 프레임을 그린다.
        Application.logMessageReceived+=StopFailedCapture; // 자동 검사에 실패하면 대기 중인 검수 창만 닫는다.
        yield return null; // 현재 플레이어 창의 초기화를 기다린다.
        if(Application.platform==RuntimePlatform.WindowsPlayer) EnumThreadWindows(GetCurrentThreadId(),PrepareSurface,System.IntPtr.Zero); // 본인 게임 창만 백그라운드로 유지한다.
        float paintDeadline=Time.realtimeSinceStartup+25f; // 최초 리소스 로딩 시간을 제외하고 실제 렌더링을 기다린다.
        while(paints<5 && Time.realtimeSinceStartup<paintDeadline)yield return null; // 초기 다섯 프레임이 모두 출력됐는지 확인한다.
        if(paints<5){Debug.LogError("출력 준비 시간 초과 "+paints);Application.Quit(2);yield break;} // 렌더링이 없으면 빈 이미지를 생성하지 않는다.
        var artKeys=new System.Collections.Generic.HashSet<string>();int available=0; // 원화 ID와 전투 등록 수를 별도로 센다.
        foreach(var item in SummonArt.All) // 덱에 없는 원화 후보도 확인한다.
        {
            if(!artKeys.Add(item.Key))throw new System.InvalidOperationException("원화 중복 "+item.Key); // 같은 관리 번호가 중복되면 검수를 중단한다.
            if(item.Playable!=null)available++; // 전투용 카드와 미채택 후보를 구분한다.
            foreach(var path in new[]{"Cards/","Units/"}) // 카드 원화와 전장용 스프라이트를 한 쌍으로 확인한다.
            {
                string src=Path.Combine(Application.streamingAssetsPath,path+item.Key+".png"); // 실제 빌드에 포함한 파일 경로를 확인한다.
                if(!File.Exists(src))throw new System.InvalidOperationException("원화 누락 "+src); // 한쪽이 누락된 채 촬영되는 것을 막는다.
            }
        }
        if(artKeys.Count!=92 || available!=Card.All.Length || !artKeys.Contains("EX-07"))throw new System.InvalidOperationException("원화 목록 오류"); // 편성 카드와 합체 원화의 등록 여부를 함께 확인한다.
        Debug.Log("Album OK "+artKeys.Count+" pairs "+available+" deck cards"); // 배포본에도 원화 수와 편성 수 검증을 남긴다.
        foreach(string category in SummonArt.Groups) // 네 등급과 원화 전용 EX 로고를 각각 확인한다.
        {
            if(ArtTexture("Icon/Grade"+category)==null || ArtTexture("Frame/Rim"+category)==null)throw new System.InvalidOperationException("원화 등급 이미지 누락 "+category); // 미리보기와 확대 화면에 쓰는 리소스를 검사한다.
        }
        foreach(string grade in CardCatalog.Grades)foreach(string kind in new[]{"Card","Index","Panel"}) // 실제 편성 등급에 필요한 세 가지 형태를 확인한다.
        {
            if(ArtTexture("Frame/"+kind+grade)==null)throw new System.InvalidOperationException("카드 프레임 누락 "+kind+grade); // 표시 오류를 촬영 전에 감지한다.
        }
        var elements=new System.Collections.Generic.HashSet<string>(); // 그림 후보와 전투 카드의 모든 속성을 확인한다.
        foreach(var item in SummonArt.All) // 추가형까지 모든 원화에 실제 아이콘이 필요한지 확인한다.
        {
            if(string.IsNullOrWhiteSpace(item.Element))throw new System.InvalidOperationException("속성 미정 "+item.Key); // 빈 속성을 남기지 않는다.
            elements.Add(item.Element); // 같은 속성은 한 번만 불러온다.
        }
        foreach(var key in elements)if(ArtTexture("Icon/Element"+key)==null)throw new System.InvalidOperationException("속성 누락 "+key); // 실제 텍스처가 로드되는지 확인한다.
        if(elements.Count!=7)throw new System.InvalidOperationException("속성 개수 불일치"); // 번개 정령을 포함한 일곱 가지를 확인한다.
        Debug.Log("Card art OK 5 logos 17 frames 7 elements"); // 각 해상도의 실행 기록에 검수 결과를 남긴다.
        foreach(string item in new[]{"Gold","GoldBag","Seal","Achievement","RewardCard","PackStandard","PackPassion","PackNebula","PackTide","PackLegacy"}) // 모든 보상과 상품을 실행 환경에서 읽는다.
            if(ArtTexture("Icon/"+item)==null)throw new System.InvalidOperationException("보상 이미지 누락 "+item); // 잘못된 리소스 경로는 검수에서 바로 보고한다.
        Debug.Log("Rewards OK 10 icons"); // 개별 게임 창의 검수 로그를 확인한다.
        foreach(string keyName in new[]{"Drag","Right","Enter"}) // 키캡 세 개가 빌드에 포함됐는지 확인한다.
            if(ArtTexture("Control/Key"+keyName)==null)throw new System.InvalidOperationException("조작 키 누락 "+keyName); // 아이콘이 없는 상태를 검수 실패로 처리한다.
        Debug.Log("Controls OK 3 keys"); // 양쪽 언어의 캡처 기록에 남긴다.
        for(int i=0;i<campusIcons.Length;i++) // 메뉴의 그림과 입력 영역을 함께 검증한다.
        {
            var area=CampusSlot(i); // 실제 버튼의 영역을 가져온다.
            if(ArtTexture("Icon/Menu"+campusIcons[i])==null || area.x<66 || area.xMax>562 || area.y<263 || area.yMax>650)throw new System.Exception("로비 버튼 배치 또는 그림 오류 "+i); // 패널 안에서만 입력을 받는다.
            for(int j=0;j<i;j++)if(area.Overlaps(CampusSlot(j)))throw new System.Exception("로비 버튼 중첩"); // 이웃 버튼을 가리지 않아야 한다.
        }
        Debug.Log("Campus buttons OK 6 icons"); // 메뉴 검증 성공을 기록한다.
        var hues=new System.Collections.Generic.HashSet<Color>(); // 동일한 캐릭터가 화면마다 다른 색을 쓰는 실수를 막는다.
        foreach(var pair in dialogueThemes)if(ArtTexture(pair.Key)==null || !hues.Add(pair.Value.Accent))throw new System.Exception("대화창 인물 또는 색상 오류 "+pair.Key); // 모든 대화 색이 고유하고 원화가 있어야 한다.
        if(hues.Count!=7 || Rival.At(1).Portrait!="Portrait/Yui")throw new System.Exception("실습과 경기 인물 연결 오류"); // 유이는 두 화면에서 같은 팔레트를 써야 한다.
        Debug.Log("Dialogue OK 7 speakers"); // 실제 검수 로그에 확인한 인물 수를 남긴다.
        Debug.Log("Capture "+SystemInfo.graphicsDeviceName+" "+Screen.width+" x "+Screen.height); // 검수한 장치와 해상도를 기록한다.
        string dir=Path.Combine(Application.dataPath,"..","Captures");Directory.CreateDirectory(dir); // 게임 내부에 별도 캡처 폴더를 만든다.
        foreach(string key in args[index+1].Split(',')) // 변경된 장면만 요청 순서대로 저장한다.
        {
            if(!System.Text.RegularExpressions.Regex.IsMatch(key,"^[A-Za-z0-9_]+$")) continue; // 파일명에 경로 문자를 허용하지 않는다.
            if(key.StartsWith("Filter",System.StringComparison.Ordinal))CheckFilters(key); // 두 화면에서 속성 및 특징 필터를 비교한다.
            else if(key.StartsWith("Order",System.StringComparison.Ordinal))CheckOrder(key);else CaptureScreenState(key); // 각 캡처의 기본값과 검수 전용 화면을 준비한다.
            if(key=="Settings" || key=="Speed1" || key=="Speed2")VerifySpeed(key=="Speed1"?0:key=="Speed2"?2:1); // 대표 캡처는 1.5배, 나머지는 배속별 확인용으로 쓴다.
            if(key=="Lesson" || key=="Push")LessonFrame(key=="Push"?5:0); // 기존 입학과 밀기 화면의 경로를 유지한다.
            else if(key.StartsWith("Lesson",System.StringComparison.Ordinal) && int.TryParse(key.Substring(6),out int step) && step>=1 && step<=10)LessonFrame(step); // 열 가지 중간 안내를 파일명으로 지정한다.
            if(key=="Boss"){selectedStage=4;screen="Battle";Begin();game.EnemyHp=3;game.Plans.Clear();game.Turn=3;game.Enemies();} // 체력 절반이 된 카이의 전환을 확인한다.
            if(key=="Practice" || key=="Nebula") // 긴 이름을 사용하는 두 일반전의 표시 상태를 따로 확인한다.
            {
                selectedStage=key=="Nebula"?3:2; // 열정관 실습전과 성운관 모의전의 실제 이름을 불러온다.
                screen="Battle";Begin(); // 해당 경기의 기본 배치 상태를 촬영한다.
            }
            if(key=="Fusion" || key=="FusionReady") // 정상 20장 덱의 순서만 바꾸어 합체 상황을 준비한다.
            {
                screen="Battle";Begin();var hand=game.Hand; // 초반 고정 손패를 받는다.
                var tanya=Card.Get("EX-01");int other=hand.DrawPile.IndexOf(tanya); // 나머지 탄야를 찾는다.
                hand.DrawPile[other]=hand.Held[0];hand.Held[0]=tanya; // 손패 크기와 총 수량을 보존한다.
                game.Place(0,16);game.Place(0,15);game.Fuse=true; // 합체 신청과 조작 안내를 한 화면에서 확인한다.
                if(!game.CanFuse)throw new System.InvalidOperationException("인접 탄야 합체 조건 불일치"); // 검수용 카드가 정상적으로 배치돼야 한다.
                if(key=="Fusion") // 실제 턴 확정 입력으로 합체 직후의 전장을 확인한다.
                {
                    if(!Handle(EventType.KeyDown,Vector2.zero,0,KeyCode.Return) || !game.Locked)throw new System.InvalidOperationException("합체 확정 실패"); // 엔터 키 처리와 같은 경로를 실행한다.
                    int allies=0; // 합체 재료가 전장에 남지 않는지 확인한다.
                    foreach(var unit in game.Fight.Units) // 배치 결과를 전투 데이터와 대조한다.
                    {
                        if(unit.Enemy)continue; // 상대 편성은 검증 대상에서 제외한다.
                        allies++; // 남아 있는 아군 수를 센다.
                        if(unit.Card.Art!="EX-07" || unit.Cell!=16 || unit.Attack!=3 || unit.Hp!=2)throw new System.InvalidOperationException("강화형 위치 또는 능력치 오류"); // 첫 재료 칸과 강화 능력치를 비교한다.
                    }
                    if(allies!=1 || journal.Fight!=game.Fight || Mathf.Abs(due-Time.time-.5f)>.001f)throw new System.InvalidOperationException("합체 중복 또는 추가 지연"); // 일반 턴과 동일한 대기 시간을 검증한다.
                    Debug.Log("Fusion OK 1 EX-07 cell 16 ATK 3 HP 2 normal delay"); // 검증한 결과만 실행 기록에 남긴다.
                }
            }
            if(key=="Auto"){screen="Battle";Begin();game.Place(2,9);game.Place(2,15);game.Confirm();game.Fight.Act();due=Time.time+1.2f;} // 첫 이동 후 자동 전투의 방향을 확인한다.
            if(key=="Exchange"){selectedStage=2;screen="Battle";game=Match.Create(profile,2,true,3636);picks.Clear();picks.Add(2);} // 첫 일반전의 교환 선택을 나타낸다.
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
            if(key=="Disrupt"){selectedStage=2;screen="Battle";Begin();game.Place(0,Board.Cell(3,2));} // 표시된 유닛과 교란 방향을 확인한다.
            if(key=="Pause" || key=="PauseRetry" || key=="PauseLeave")CheckPause(key); // 경기 중단 메뉴의 세 상태를 검증한다.
            if(key=="CardTip" || key=="UnitTip"){screen="Battle";Begin();game.Place(0,9);game.Place(1,8);inspectTest=key=="CardTip"?1:-1;} // 배치 전후의 마나와 강화된 수치를 비교한다.
            if(key=="Health" || key=="Healing")HealthFrame(key=="Healing"); // 실제 피격과 자가 회복 직후의 두 상태를 확인한다.
            if(key=="Skills" || key=="SkillsEN")SkillFrame(key=="SkillsEN"); // 상태 표식과 최근 세 행동을 한국어와 영어로 확인한다.
            if(key=="StepHint" || key=="AttackHint" || key=="DragHint")PathReview(key); // 이동과 공격, 배치 전 경로를 각각 확인한다.
            if(key=="BookDetail"){screen="Collection";opened=Card.Get("EX-01");} // 도감의 탄야 상세와 합체 설명을 확인한다.
            if(key=="DeckSlot"){screen="Deck";profile.SwitchDeck(1);profile.Change(Card.Get("N-09"),-1);focused=Card.Get("N-09");} // 19장 초안의 추가 버튼과 다른 슬롯을 확인한다.
            if(key=="Synergy" || key=="SynergyOff" || key=="SynergyEN"){screen="Deck";prefs.English=key=="SynergyEN";synergyTab=key=="SynergyOff"?3:1;} // 두 단계가 활성화된 지원과 한 단계만 활성화된 강습을 구분한다.
            if(key=="LearnPair" || key=="LearnUndo" || key=="LearnRefund" || key=="LearnSynergy" || key=="LearnEnd")CheckLessonCase(key); // 직접 조작이 필요한 세부 단계를 검증한다.
            StageCapture(key); // 경기별 적 구성과 최초·재승·잠김 안내를 검수한다.
            if(key.StartsWith("Opponent",System.StringComparison.Ordinal))RivalDeckFrame(key); // 네 경기에서 등장하는 상대 카드의 열람 화면을 재현한다.
            if(key=="DeckInspect" || key=="DeckInspectEN")InspectRivalInput(key=="DeckInspectEN"); // 양 해상도에서 읽기 전용 카드 버튼을 직접 눌러 본다.
            ResultCapture(key); // 경기별 승리·재승·패배·동점과 보상 중복 여부를 검증한다.
            if(key=="Shop" || key=="ShopEN" || key=="Pack" || key=="TeamPack" || key=="SealShop" || key=="ShopConfirm") // 검수용 캠페인의 경기 보상으로 상품을 확인한다.
            {
                profile=Walkthrough.Check(message=>Debug.Log(message));prefs.English=key=="ShopEN"; // 사용자 계정에 접근하지 않고 실제 획득 골드를 재현한다.
                OpenShop(key=="TeamPack"?ShopGoods.TeamPack:key=="SealShop"?ShopGoods.Seal:key=="Pack" || key=="ShopEN"?ShopGoods.Pack:ShopGoods.Rare,key=="TeamPack"?2:0);shopConfirm=key=="ShopConfirm"; // 결제 전에 재화와 내용을 확인하는 화면까지 촬영한다.
            }
            if(key=="NewSummons" || key=="NewSummonsEN") // 새로 지급된 카드를 포함하는 실제 손패를 검수한다.
            {
                prefs.English=key=="NewSummonsEN";profile=Profile.MixedReviewDeck();selectedStage=2;screen="Battle"; // 무작위 일반전의 첫 전장을 선택한다.
                game=Match.Create(profile,selectedStage,false,49); // 같은 시드로 한국어와 영어 화면을 재현한다.
            }
            if(key=="Balance" || key=="BalanceEN"){prefs.English=key=="BalanceEN";InspectBalance(42);} // 실제 216경기의 검수 결과를 두 언어로 확인한다.
            if(key=="Video" || key=="VideoEN" || key=="VideoDefault" || key=="DisplaySettings")VerifyDisplay(key); // 화면 선택과 취소를 검증한 뒤 임시 선택만 촬영한다.
            if(key=="Saves" || key=="SavesEN"){screen="Start";prefs.English=key=="SavesEN";replace=true;ChooseSlot(1);if(saveSlot!=1 || replace)throw new System.InvalidOperationException("슬롯 전환 오류");slotPicker=true;} // 덮어쓰기 경고가 사라진 두 번째 저장 칸을 확인한다.
            if(key=="DealMotion" || key=="DrawMotion" || key=="DiscardMotion" || key=="FlightCheck" || key=="FlightClip")SampleTransfer(key); // 실제 배치 단계 이동을 확인한다.
            if(key=="FlightClip")yield return TransferFrames(dir); // 별도 요청 때만 연속 촬영한다.
            if(key.StartsWith("Soul",System.StringComparison.Ordinal) || key=="EnemySoul")ReviewFall(key); // 1막 실전에서 사망 순간의 화면과 무덤 수량을 검사한다.
            if(key=="SoulClip")yield return SoulFrames(dir); // 검수용으로 요청받은 경우에만 퇴장 장면을 연속 저장한다.
            if(key=="LiveFall")yield return LiveFall(); // 일시정지와 두 배속 재개 후 턴 정산까지 확인한다.
            if(key=="KeySettings" || key=="KeySettingsEN" || key=="KeyConflict" || key=="KeyBattle" || key=="KeyBattleEN")CheckControls(key); // 키 충돌, 취소와 변경 후 전장 입력을 검수한다.
            AcademyCapture(key); // 실습 수료와 중간 승리 기록 및 네 상대의 전투 초상을 점검한다.
            if(key=="DeckWave" || key=="DeckWaveEN" || key=="DeckPageTwo" || key=="DeckPageThree" || key=="DeckPageThreeEN")CheckCardGrid(key); // 전용 삽화와 속성 배경을 비교한다.
            if(key=="Piles" || key=="TraitTip" || key=="TraitTipEN" || key=="PilesEmpty") // 전투의 두 더미와 특징 상세를 실제 입력으로 확인한다.
            {
                screen="Battle";selectedStage=2;Begin();prefs.English=key=="TraitTipEN"; // 소환학 개론과 다른 일반전의 시너지를 확인한다.
                if(ArtTexture("Cards/Back")==null || System.Array.Exists(traitArt,x=>ArtTexture(x)==null))throw new System.Exception("뒷면 또는 특징 문장 누락"); // 필요한 투명 이미지를 확인한다.
                for(int n=1;n<=6;n++)for(int slot=0;slot<n;slot++)if(CardSlot(slot,n).Overlaps(PileRect(true)) || CardSlot(slot,n).Overlaps(PileRect(false)))throw new System.Exception("더미와 손패 중첩"); // 한 장부터 여섯 장까지 손패 영역을 검사한다.
                if(key=="Piles" || key=="PilesEmpty") // 무덤에 실제로 버린 카드를 넣는다.
                {
                    Handle(EventType.MouseDown,CardSlot(0,6).center,1,KeyCode.None); // 첫 카드에 우클릭 입력을 전달한다.
                    if(game.Hand.Grave.Count!=1 || game.Hand.DrawPile.Count!=14 || game.Hand.Held.Count!=5)throw new System.Exception("버리기와 장수 오류"); // 현재 전장과 모델의 일치 여부를 확인한다.
                    if(key=="PilesEmpty")for(int n=0;n<14;n++){game.Hand.NewTurn();game.Hand.Discard(0);} // 마지막 카드를 뽑고 무덤이 쌓인 상태를 검사한다.
                }
                else traitProbe=1; // 지원의 발동 조건과 설명을 확인한다.
                Debug.Log("Piles OK "+key+" draw "+game.Hand.DrawPile.Count+" grave "+game.Hand.Grave.Count+" held "+game.Hand.Held.Count); // 카드 이동 결과를 검수 기록으로 남긴다.
            }
            if(key=="TraitSearch"){screen="Deck";query="지원";if(!Matches(Card.Get("N-01")) || !Matches(Card.Get("R-08")) || Matches(Card.Get("EX-01")))throw new System.Exception("특징 검색 오류");} // 서로 다른 진영의 같은 특징을 찾는다.
            if(key=="Gallery" || key=="GallerySSR" || key=="GalleryEX" || key=="GalleryEN" || key=="GalleryLast" || key=="GalleryDark" || key=="GalleryCoach" || key=="GallerySupport" || key=="GalleryLord" || key=="GalleryLink" || key=="GalleryLightning" || key=="GalleryLightningEN") // 도감의 첫 항목과 주요 등급을 검수한다.
            {
                screen="Collection";prefs.English=key=="GalleryEN" || key=="GalleryLightningEN"; // 도감에서 실제 원화 패널을 사용한다.
                string id=key=="GalleryCoach"?"EX-04":key=="GallerySupport"?"EX-05":key=="GalleryLord"?"EX-08":key=="GalleryLink"?"EX-09":key.StartsWith("GalleryLightning")?"EX-11":null; // 추가형 원화는 관리 번호로 찾는다.
                int artIndex=id!=null?System.Array.FindIndex(SummonArt.All,x=>x.Key==id):key=="GalleryDark"?78:key=="GallerySSR"?60:key=="GalleryEX"?86:key=="GalleryLast"?91:key=="GalleryEN"?25:1; // 기존 검수 화면의 선택 항목은 유지한다.
                if(artIndex<0)throw new System.InvalidOperationException("원화 누락 "+id); // 찾지 못한 항목을 다른 원화로 대체하지 않는다.
                SelectArt(artIndex); // 선택한 속성의 보석과 전체 원화를 함께 확인한다.
            }
            if(key=="Vines") // 실제로 소환할 수 있는 교체 원화를 검사한다.
            {
                profile=Profile.MixedReviewDeck();selectedStage=2;screen="Battle"; // 일반전에서 추가 카드가 섞인 덱을 불러온다.
                var dragon=Card.Get("R-10");int chosen=-1; // 비네스 드래곤의 손패 위치를 확인한다.
                for(int seed=1;seed<=100 && chosen<0;seed++) // 드래곤이 첫 손패에 들어오는 정상 경기를 찾는다.
                {
                    game=Match.Create(profile,selectedStage,false,seed);chosen=game.Hand.Held.IndexOf(dragon); // 실제 덱과 드로우 규칙을 그대로 적용한다.
                }
                if(chosen<0 || !game.Place(chosen,9))throw new System.InvalidOperationException("비네스 드래곤 소환 불가"); // 파란 칸에 소환해야 실제 촬영을 진행한다.
            }
            if(key=="ElementSearch") // 한글과 영문 속성 검색을 같은 카드로 재현한다.
            {
                screen="Deck";query="바람";var tanya=Card.Get("EX-01"); // 바람 속성과 다른 등록 카드를 대조한다.
                if(!Matches(tanya) || Matches(Card.Get("N-01")))throw new System.InvalidOperationException("속성 한글 검색 오류"); // 불 속성 카드가 나오지 않아야 한다.
                query="wInD";if(!Matches(tanya))throw new System.InvalidOperationException("속성 영문 검색 오류");query="바람"; // 영문 대소문자를 구분하지 않는다.
            }
            if(key=="Battle"){Begin();game.Place(2,9);game.Place(2,15);} // 실제 배치 규칙으로 두 기를 놓는다.
            yield return null;yield return null;yield return new WaitForEndOfFrame(); // 글꼴과 사용자 인터페이스가 그려지길 기다린다.
            if(key!="Fusion")yield return new WaitForSecondsRealtime(.4f); // 합체는 첫 자동 행동 전의 전장 모습을 바로 촬영한다.
            yield return new WaitForEndOfFrame(); // 화면에 그려진 실제 프레임을 저장한다.
            Debug.Log("Capturing "+key+" repaints "+paints); // 그리기 횟수와 화면을 기록한다.
            var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false); // 실제 출력 크기와 맞춘다.
            frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);frame.Apply(); // 게임 카메라의 화면만 받는다.
            File.WriteAllBytes(Path.Combine(dir,key+".png"),frame.EncodeToPNG());Destroy(frame); // PNG로 보관한 뒤 버퍼를 해제한다.
            if(key=="Fusion") // 촬영 이후 같은 전투가 정상 재생되는지 검사한다.
            {
                yield return new WaitForSecondsRealtime(.72f); // 첫 자동 행동을 기다리는 동안 조작을 추가하지 않는다.
                if(journal.Recent.Count==0)throw new System.InvalidOperationException("합체 후 자동 행동이 진행되지 않음"); // 합체 전용 대기나 진행 중단을 감지한다.
                Debug.Log("Fusion auto action OK"); // 실제 행동 기록이 생긴 경우에만 성공을 남긴다.
            }
        }
        Application.Quit(); // 검수가 끝나면 배치 실행을 종료한다.
    }
}
