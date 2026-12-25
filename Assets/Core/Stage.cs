using System.Linq; // 유닛의 원본을 회수한다.
public sealed partial class Match // 첫 스테이지의 턴을 관리한다.
{
    public void Enemies() // 준비 단계에서 적의 위치를 먼저 공개한다.
    {
        if(Plans.Any(u=>u.Enemy)) return; // 적을 두 번 만들지 않는다.
        bool odd=Turn%2==1; // 홀수와 짝수 턴을 구별한다.
        Plans.Add(new Unit(Card.Get(odd?"N-05":"N-01"),Board.Cell(5,odd?2:3),true)); // 슬라임과 폭스를 교대한다.
    }
    public void Next() // 확정한 한 턴을 정리한다.
    {
        Settle(); if(!Scored || Finished) return; Scored=false; // 중간 턴만 다음 준비 단계로 전환한다.
        Hand.Grave.AddRange(Plans.Where(u=>!u.Enemy).Select(u=>u.Card)); // 사용한 아군 카드를 묘지로 돌린다.
        Fuse=false; Plans.Clear(); Fight=null;Locked=false; Turn++; Mp=MaxMp+ManaBonus; Hand.NewTurn();Enemies(); // 임시 수치와 전장을 초기화한다.
    }
}
