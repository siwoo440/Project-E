using System.Linq; // 손패의 내용과 순서를 비교한다.
public static partial class Check // 플레이용 난수와 재현용 난수를 나눠 검사한다.
{
    static void Day36() // 일반 경기마다 다른 순서를 생성하며 같은 입력은 재현한다.
    {
        var p=new Profile{Unlocked=4}; // 모든 스테이지에 입장할 수 있는 시험 계정을 쓴다.
        string Ids(Match m)=>string.Join(",",m.Hand.Held.Select(c=>c.Id)); // 실제로 손에 들어온 순서대로 구분한다.
        foreach(int s in new[]{1,2,3,4}) // 고정 수업과 무작위 일반전을 비교한다.
        {
            int unique=Enumerable.Range(0,20).Select(i=>Ids(Match.NewGame(p,s))).Distinct().Count(); // 독립 도전 20회의 첫 손패를 집계한다.
            System.Console.WriteLine("Opening "+s+" "+unique+"/20"); // 재도전 결과를 검수 기록에 남긴다.
            Expect(s==1?unique==1:unique>1,"일반전 섞기와 학습용 고정"); // 동일 순서로만 반복되는 회귀를 감지한다.
            var a=Match.Create(p,s,true,3636);var b=Match.Create(p,s,true,3636); // 검수 조건은 고정한다.
            Expect(Ids(a)==Ids(b) && a.Hand.Ready==(s==1),"재현 가능한 교환 단계"); // 학습 덱에만 교환을 생략한다.
            if(s>1)Expect(a.Hand.Start(1,3) && b.Hand.Start(1,3) && Ids(a)==Ids(b) && a.Hand.Held.Count==6,"교환 재현"); // 같은 교환 입력으로 같은 순서를 얻는다.
        }
    }
}
