using System.Collections.Generic; // 덱과 손패 목록을 사용한다.
using System.Linq; // 교환할 카드의 위치를 정렬한다.

public sealed partial class Hand // 손패와 덱을 같은 규칙으로 순환시킨다.
{
    public readonly List<Card> DrawPile, Held=new List<Card>(), Grave=new List<Card>(); // 덱·손패·묘지를 분리한다.
    readonly System.Random random; // 섞기 순서를 시드로 재현한다.
    internal readonly int Seed; // 같은 게임의 회피 순서를 경기별로 재현한다.
    public bool Ready {get; private set;} // 첫 교환이 끝난 상태를 기록한다.
    public static List<Card> Starter() => "N-01 EX-01 N-05 N-09 EX-03 N-02 EX-02 R-08 N-01 N-05 N-09 N-02 EX-01 EX-02 EX-03 R-08 N-01 N-05 N-09 N-02".Split(' ').Select(Card.Get).ToList(); // 첫 전투의 순서를 지정한다.
    public Hand(List<Card> deck,int seed,bool shuffle=false) // 첫 손패를 지급한다.
    {
        if(deck.Count!=20) throw new System.ArgumentException("20장 필요"); // 미완성 덱을 거절한다.
        Seed=seed;random=new System.Random(seed); DrawPile=new List<Card>(deck); // 원본 편성을 복제한다.
        if(shuffle) Shuffle(); // 학습 경기 이외에는 섞는다.
        Held.AddRange(DrawPile.GetRange(0,5)); DrawPile.RemoveRange(0,5); // 다섯 장을 손으로 옮긴다.
    }
    void Shuffle() // 남은 덱만 균등하게 섞는다.
    {
        for(int i=DrawPile.Count-1;i>0;i--) // 뒤에서부터 위치를 확정한다.
        {
            int j=random.Next(i+1); var card=DrawPile[j]; DrawPile[j]=DrawPile[i]; DrawPile[i]=card; // 무작위 위치의 카드와 교환한다.
        }
    }
    public bool Start(params int[] indexes) // 고른 카드를 한 번만 교환한다.
    {
        if(Ready || indexes.Any(i=>i<0 || i>=Held.Count)) return false; // 중복 명령과 범위 밖 선택을 거부한다.
        var back=new List<Card>(); // 돌려놓을 카드를 잠시 보관한다.
        foreach(int i in indexes.Distinct()) // 같은 자리를 두 번 교환하지 않는다.
        {
            back.Add(Held[i]); Held[i]=DrawPile[0]; DrawPile.RemoveAt(0); // 교체할 카드를 먼저 뽑는다.
        }
        if(back.Count>0){DrawPile.AddRange(back); Shuffle();} // 교환한 카드는 교체가 끝난 다음에 섞는다.
        Held.Add(DrawPile[0]); DrawPile.RemoveAt(0); Ready=true; return true; // 첫 턴에 한 장만 추가한다.
    }
}
