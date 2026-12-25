using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 24일차 기능을 검증한다.
{
    static void Day24() // 타이틀과 로비 및 경기 선택 연결 결과를 확인한다.
    {
        var p=new Profile();bool locked=false;try{Match.Create(p,2);}catch(System.InvalidOperationException){locked=true;} // 잠긴 경기에 진입을 시도한다.
        Expect(locked && Match.Create(p,1).Training,"스테이지 잠금"); // 열린 스테이지만 진입한다.
    }
}
