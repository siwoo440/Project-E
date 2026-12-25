using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 27일차 기능을 검증한다.
{
    static void Day27() // 일시정지와 음량·언어·전투 속도 설정 결과를 확인한다.
    {
        var p=new Options();var edit=p.Copy();edit.Master=80;edit.Speed=2;edit.English=true; // 기존값과 다른 설정을 준비한다.
        Expect(p.Rate==1 && edit.Rate==2 && System.Math.Abs(edit.Level(edit.Music)-.6f)<.00001f && !p.English,"배속·음량 복구"); // 변경 전 값은 유지한다.
        edit.Mute=true;Expect(edit.Level(100)==0 && Lingo.Text("턴 종료",true)=="End turn" && Lingo.Text("탄야",true)=="Tanya","음소거·영어 메뉴"); // 음소거와 카드 이름을 확인한다.
        foreach(string file in System.IO.Directory.GetFiles("Assets/StreamingAssets/Sound","*.wav")) // 포함한 모든 소리를 검사한다.
        {
            var samples=Options.Decode(System.IO.File.ReadAllBytes(file)); // 실제 PCM 표본을 읽는다.
            Expect(samples.Length>48000 && samples.Any(v=>v>.001f),"음원 길이와 무음 여부"); // 소리가 들어 있는지 확인한다.
        }
    }
}
