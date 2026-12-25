using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 14일차 기능을 검증한다.
{
    static void Day14() // 중복 보상 방지와 진행 저장 결과를 확인한다.
    {
        var p=new Profile{Gold=100}; var path=System.IO.Path.GetTempFileName(); // 독립적인 시험 파일을 연다.
        try // 실제 디스크에 쓴 다음 다시 읽는다.
        {
            System.IO.File.Delete(path);p.Award("A",-1,1);p.Save(path); // 실패 보상을 저장한다.
            var q=Profile.Load(path);q.Award("A",-1,1);Expect(q.Gold==110 && q.Unlocked==1,"중복 방지"); // 재실행 결과를 확인한다.
            q.Award("B",1,1);q.Save(path);Expect(Profile.Load(path+".bak").Gold==110,"백업"); // 이전 저장을 확인한다.
        }
        finally{System.IO.File.Delete(path);System.IO.File.Delete(path+".bak");} // 이 검사에서 만든 임시 파일만 정리한다.
    }
}
