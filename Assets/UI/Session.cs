using UnityEngine; // 저장 선택 화면을 만든다.
using System.IO; // 기존 파일의 존재를 확인한다.
public sealed partial class Arena // 새 게임과 이어하기를 구분한다.
{
    string screen="Start";bool replace,exitPrompt; // 새 저장의 덮어쓰기 확인 상태를 보관한다.
    bool Menu() // 전투 전에 표시할 화면을 선택한다.
    {
        if(screen=="Lesson"){Lesson();return true;} // 실습 중에는 다른 입력을 막는다.
        if(BalanceShortcut())return true; // 검수 단축키는 로비 안에서만 처리한다.
        if(screen=="Shop"){Shop();return true;} // 상품 선택과 구매 확인을 진행한다.
        if(screen=="Collection"){Collection();return true;} // 도감을 연다.
        if(screen=="Deck"){Builder();return true;} // 덱 편성 화면으로 진입한다.
        if(screen=="Battle") return false; // 준비가 되면 전투 화면으로 진입한다.
        if(screen=="Lobby" || screen=="Stages"){Lobby();return true;} // 출전 준비 화면을 연다.
        Art("Heroes",new Rect(0,0,1280,720)); // 캐릭터 키아트를 표시한다.
        MenuPanel(new Rect(30,53,478,614)); // 타이틀과 종료 확인에 같은 로고 패널을 둔다.
        if(exitPrompt) // 종료 요청을 한 번 더 확인한다.
        {
            Ink(new Rect(64,320,410,75),prefs.English?"Exit Project E?":"게임을 종료할까요?",24); // 취소 선택지를 함께 안내한다.
            if(Button(new Rect(78,418,185,66),"취소"))exitPrompt=false; // 타이틀로 돌아간다.
            if(Button(new Rect(275,418,185,66),prefs.English?"Exit":"종료") && !capturing)Application.Quit(); // 실제 플레이에서만 종료한다.
            return true; // 확인 중에는 나머지 버튼을 숨긴다.
        }
        bool existing=File.Exists(SavePath); // 이어갈 파일을 찾는다.
        if(Button(new Rect(81,254,376,84),replace?"기존 진행 덮어쓰기 확인":"새 게임")) // 새 게임을 선택한다.
        {
            if(existing && !replace) replace=true; // 기존 진행이 있으면 명시적 확인을 받는다.
            else // 확인된 경우에만 새 프로필을 사용한다.
            {
                try{profile=new Profile();profile.Save(SavePath);replace=false;selectedStage=1;Enroll();} // 처음 상태를 저장한 다음 전투한다.
                catch(System.Exception){saveError="새 게임 저장 실패";} // 저장 실패를 표시한다.
            }
        }
        GUI.enabled=existing && draft==null; // 저장 파일이 없으면 이어하기를 비활성화한다.
        if(Button(new Rect(81,351,376,84),"이어하기") && existing) // 마지막으로 저장된 진행을 선택한다.
        {
            try{profile=Profile.Load(SavePath);screen="Lobby";} // 초안의 유효성을 다시 확인한다.
            catch(System.Exception){try{profile=Profile.Load(SavePath+".bak");saveError="백업으로 복구";screen="Deck";}catch(System.Exception){saveError="저장 파일 확인 필요";}} // 손상된 파일을 덮어쓰지 않는다.
        }
        GUI.enabled=draft==null;if(Button(new Rect(81,448,182,78),"설정"))Settings(true); // 전투 없이도 언어와 소리를 바꾼다.
        if(Button(new Rect(275,448,182,78),prefs.English?"Exit":"종료")){exitPrompt=true;replace=false;} // 게임을 끄기 전에 확인창을 연다.
        Ink(new Rect(70,531,398,48),saveError,17); // 저장 오류를 마지막 메뉴와 버전 사이에 표시한다.
        Art("Control/ListRow",new Rect(117,579,304,44)); // 버전 표시를 별도 칸에 담는다.
        Ink(new Rect(117,579,304,44),"PC DEMO   ·   0.1.0",15);return true; // 전투 입력을 차단하고 빌드 버전을 표시한다.
    }
    void OpenGame(){saveError="";replace=false;screen="Battle";page=0;Begin();} // 이번 경기의 임시 상태를 초기화한다.
}
