using UnityEngine; // 플랫폼의 로컬 저장 위치를 조회한다.
public sealed partial class Arena // 결과와 단일 저장 슬롯을 연결한다.
{
    Profile profile=new Profile(); // 실행 중의 상태를 보관한다.
    bool capturing; // 검사용 실행에서 실제 플레이어의 저장을 보호한다.
    string SavePath => capturing?System.IO.Path.Combine(Application.temporaryCachePath,"review-profile.xml"): System.IO.Path.Combine(Application.persistentDataPath,"profile.xml"); // 저장 슬롯 경로를 정한다.
    string saveError=""; // 오류가 발생하면 재시도를 안내한다.
    bool Record() // 확정된 결과만 저장한다.
    {
        if(game.Saved) return true; // 이미 저장된 결과를 다시 쓰지 않는다.
        if(game.Attempt!=profile.Last && game.Result>0) // 최초 승리의 추가 보상을 화면용으로 기억한다.
        {
            if(game.Stage==4 || (game.Stage==2 && profile.Unlocked==2))game.Extra="인장 +1"; // 보스 보상과 첫 실습 보상을 구분한다.
            else if(game.Stage==profile.Unlocked)game.Extra=game.Stage==1?"파이어스파크 +1":"블레이즈 워리어 +1"; // 첫 카드 이름을 표시한다.
        }
        if(game.Attempt!=profile.Last) game.Gain=profile.Award(game.Attempt,game.Result,game.Stage); // 저장 재시도와 재지급을 구분한다.
        try{if(!capturing) profile.Save(SavePath); game.Saved=true;saveError=""; return true;} // 저장 완료 후 재도전을 허용한다.
        catch(System.Exception){saveError="저장 실패 · 다시 시도"; return false;} // 정상 파일을 보존하고 실패를 표시한다.
    }
}
