using System; // 검증 실패를 예외로 보고한다.
using System.Reflection; // 독립 실행 테스트를 검색한다.

public static partial class Check // 외부 라이브러리 없이 순수 게임 규칙을 검사한다.
{
    static void Expect(bool value,string rule) // 검사한 규칙의 성공 여부를 판정한다.
    {
        if(!value) throw new Exception(rule); // 실패한 규칙 이름을 기록한다.
    }
    public static void Main() // 모든 일차 테스트를 순서대로 실행한다.
    {
        int passed=0; // 통과 개수를 집계한다.
        foreach(var test in typeof(Check).GetMethods(BindingFlags.Static|BindingFlags.NonPublic)) // 비공개 테스트를 검색한다.
        {
            if(!test.Name.StartsWith("Day")) continue; // 검사 함수만 골라낸다.
            test.Invoke(null,null); passed++; // 예외 없이 끝났을 때만 성공을 센다.
        }
        Console.WriteLine("PASS "+passed); // 자동 검증 결과를 표시한다.
    }
    static void Day02() // 전장의 경계와 좌표 변환을 확인한다.
    {
        int count=0; // 배치 가능한 칸을 센다.
        for(int i=0;i<28;i++) // 모든 좌표를 역변환한다.
        {
            Expect(Board.Cell(Board.X(i),Board.Y(i))==i,"좌표"); // 원래 번호를 복구해야 한다.
            if(Board.Home(i)) count++; // 아군 영역만 더한다.
        }
        Expect(count==12 && !Board.Home(-1) && !Board.Home(28) && !Board.Home(Board.Cell(4,4)),"배치"); // 바깥과 중립 칸을 제외한다.
    }
}
