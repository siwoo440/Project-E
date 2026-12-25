using System.IO; // 저장 시간과 파일 유무를 조회한다.
public static class ProfileFiles // 각 진행 기록의 본문과 백업을 따로 관리한다.
{
    public static string FileName(string root,int slot) // 폴더 안의 세 가지 파일명만 허용한다.
    {
        if(slot<0 || slot>2)throw new System.ArgumentOutOfRangeException(nameof(slot)); // 잘못된 슬롯 요청을 거절한다.
        return Path.Combine(root,slot==0?"profile.xml":"profile-"+(slot+1)+".xml"); // 기존 저장 파일은 첫 칸에서 그대로 사용한다.
    }
    public static bool Exists(string path)=>File.Exists(path) || File.Exists(path+".bak"); // 원본이 사라져도 백업 복구를 허용한다.
    public static string Stamp(string path) // 마지막으로 쓴 로컬 날짜와 시각을 표시한다.
    {
        var p=File.Exists(path)?path:path+".bak"; // 원본이 없는 경우 백업의 시간을 사용한다.
        try{return File.Exists(p)?File.GetLastWriteTime(p).ToString("yyyy.MM.dd  HH:mm"):"";}catch(System.IO.IOException){return "";}catch(System.UnauthorizedAccessException){return "";} // 조회 오류가 있어도 메뉴를 유지한다.
    }
    public static Profile Resume(string path,out bool restored) // 원본이 없거나 검증에 실패하면 같은 슬롯의 백업을 읽는다.
    {
        restored=false; // 정상 상태의 원본을 먼저 확인한다.
        try{return Profile.Load(path);} // 불러오기만으로는 파일을 변경하지 않는다.
        catch(System.Exception)when(File.Exists(path+".bak")){restored=true;return Profile.Load(path+".bak");} // 잘못된 백업은 상위 메뉴에서 오류를 안내한다.
    }
}
