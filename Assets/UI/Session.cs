using UnityEngine; // 저장 선택 화면을 만든다.
using System.IO; // 기존 파일의 존재를 확인한다.
public sealed partial class Arena // 새 게임과 이어하기를 구분한다.
{
    string screen="Start";bool replace; // 새 저장의 덮어쓰기 확인 상태를 보관한다.
    bool Menu() // 전투 전에 표시할 화면을 선택한다.
    {
        if(screen=="Collection"){Collection();return true;} // 도감을 연다.
        if(screen=="Deck"){Builder();return true;} // 덱 편성 화면으로 진입한다.
        if(screen=="Battle") return false; // 준비가 되면 전투 화면으로 진입한다.
        Fill(new Rect(0,0,1280,720),new Color(.05f,.10f,.23f)); // 전투 화면을 가린다.
        Label(new Rect(240,150,800,120),"PROJECT E",56); // 제목을 표시한다.
        bool existing=File.Exists(SavePath); // 이어갈 파일을 찾는다.
        if(GUI.Button(new Rect(470,315,340,64),replace?"기존 진행 덮어쓰기 확인":"새 게임")) // 새 게임을 선택한다.
        {
            if(existing && !replace) replace=true; // 기존 진행이 있으면 명시적 확인을 받는다.
            else // 확인된 경우에만 새 프로필을 사용한다.
            {
                try{profile=new Profile();profile.Save(SavePath); OpenGame();} // 처음 상태를 저장한 다음 전투한다.
                catch(System.Exception){saveError="새 게임 저장 실패";} // 저장 실패를 표시한다.
            }
        }
        if(existing && GUI.Button(new Rect(470,400,340,64),"이어하기")) // 마지막으로 저장된 진행을 선택한다.
        {
            try{profile=Profile.Load(SavePath);screen="Deck";} // 초안의 유효성을 다시 확인한다.
            catch(System.Exception){try{profile=Profile.Load(SavePath+".bak");saveError="백업으로 복구";screen="Deck";}catch(System.Exception){saveError="저장 파일 확인 필요";}} // 손상된 파일을 덮어쓰지 않는다.
        }
        Label(new Rect(240,500,800,60),saveError); return true; // 전투 입력을 차단한다.
    }
    void OpenGame(){saveError="";replace=false;screen="Battle";page=0;Begin();} // 이번 경기의 임시 상태를 초기화한다.
}
