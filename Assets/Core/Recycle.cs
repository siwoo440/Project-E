public sealed partial class Hand // 매 턴의 손패 순환을 관리한다.
{
    public bool Discarded {get;private set;} // 해당 턴에 버린 이력을 보관한다.
    public bool Empty {get;private set;} // 더 뽑을 수 없는 상태를 알린다.
    public bool Discard(int index) // 선택한 한 장을 묘지에 보낸다.
    {
        if(!Ready || Discarded || index<0 || index>=Held.Count) return false; // 준비된 턴에만 한 번 허용한다.
        Grave.Add(Held[index]); Held.RemoveAt(index); Discarded=true; return true; // 묘지로 옮기고 이력을 남긴다.
    }
    public void NewTurn(){Discarded=false; Draw(1);} // 다음 턴의 기본 드로우를 요청한다.
    public int Draw(int n) // 요청한 장수를 한 장씩 손에 더한다.
    {
        int count=0; Empty=false; // 요청마다 결과를 초기화한다.
        while(count<n && Held.Count<6) // 여섯 장을 넘지 않게 한다.
        {
            if(DrawPile.Count==0){DrawPile.AddRange(Grave); Grave.Clear(); Shuffle();} // 비어 있으면 묘지만 섞는다.
            if(DrawPile.Count==0){Empty=true; break;} // 둘 다 비었을 때만 안내한다.
            Held.Add(DrawPile[0]); DrawPile.RemoveAt(0); count++; // 뽑은 카드만 이동한다.
        }
        return count; // 실제로 뽑은 장수를 반환한다.
    }
}
