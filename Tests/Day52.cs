using System; // 검증용 임시 이름을 만든다.
using System.IO; // 검수한 슬롯만 정리한다.
public static partial class Check // 저장 파일 격리와 복구를 검증한다.
{
    static void Day52() // 새 캠페인이 기존 게임에 영향을 주지 않는지 검사한다.
    {
        var root=Path.Combine(Path.GetTempPath(),"ProjectE-Three-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root); // 이번 테스트에만 사용하는 폴더를 만든다.
        try // 세 파일의 초기값을 비교한다.
        {
            var first=ProfileFiles.FileName(root,0);var second=ProfileFiles.FileName(root,1);var third=ProfileFiles.FileName(root,2); // 각 칸이 다른 경로를 사용해야 한다.
            Expect(first==Path.Combine(root,"profile.xml") && first!=second && second!=third && !ProfileFiles.Exists(third),"기존 저장 경로 및 빈 슬롯"); // 과거 파일의 이름은 유지한다.
            var original=new Profile{Gold=80,Seals=1};original.Save(first); // 이전 버전에서 만든 첫 번째 슬롯을 재현한다.
            var other=new Profile{Gold=150};other.SwitchDeck(2);other.Save(second);other.Gold=300;other.Save(second); // 두 번째 저장은 직전 기록을 남긴다.
            new Profile().Save(third); // 남은 칸에서 별도 캠페인을 만든다.
            Expect(Profile.Load(first).Gold==80 && Profile.Load(second).Gold==300 && Profile.Load(third).Gold==0 && Profile.Load(second).ActiveSlot==2,"재화와 덱 격리"); // 저장한 장수와 선택이 다른 칸으로 넘어가지 않는다.
            File.Delete(second); // 원본 저장이 사라진 상황을 임시 폴더에서 재현한다.
            Expect(ProfileFiles.Exists(second) && ProfileFiles.Stamp(second)!="" && ProfileFiles.Resume(second,out var restored).Gold==150 && restored,"백업만 남은 파일"); // 가장 최근의 정상 백업으로 복구한다.
            File.WriteAllText(second,"invalid"); // 본문이 손상돼도 정상 백업을 유지한다.
            var recovered=ProfileFiles.Resume(second,out restored);Expect(restored && recovered.Gold==150 && File.ReadAllText(second)=="invalid","손상 복구와 원본 유지"); // 읽는 동안 원본을 교체하지 않는다.
            recovered.Save(second);Expect(ProfileFiles.Resume(second,out restored).Gold==150 && !restored && Profile.Load(second+".bak").Gold==150,"복구 후 재저장"); // 손상 파일로 정상 백업을 덮지 않는다.
            bool refused=false;try{ProfileFiles.FileName(root,-1);}catch(ArgumentOutOfRangeException){refused=true;}Expect(refused,"슬롯 범위"); // 범위를 벗어난 경로를 허용하지 않는다.
        }
        finally // 이번 테스트가 직접 만든 파일만 삭제한다.
        {
            for(int i=0;i<3;i++)foreach(var suffix in new[]{"",".bak",".tmp"})File.Delete(ProfileFiles.FileName(root,i)+suffix); // 별도 테스트 슬롯만 정리한다.
            Directory.Delete(root); // 빈 폴더를 제거한다.
        }
    }
}
