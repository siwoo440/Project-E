using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 30일차 기능을 검증한다.
{
    static void Day30() // Windows 데모 후보 빌드와 새 저장 전체 경로 검증 결과를 확인한다.
    {
        var p=Walkthrough.Check(System.Console.WriteLine); // 새 게임부터 보스 승리와 재접속까지 반복한다.
        Expect(p.ValidDeck && p.Learned && p.TutorialDone && p.Settled.Length==4 && p.Unlocked==5,"데모 전체 경로"); // 최종 기록을 확인한다.
    }
}
