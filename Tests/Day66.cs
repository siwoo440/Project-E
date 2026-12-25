using System.Linq; // 같은 카드가 여러 장이어도 손패와 더미의 실제 순서를 비교한다.

public static partial class Check // 카드 연출의 기준인 실제 이동과 취소 순서를 검사한다.
{
    static void Day66() // 중복 카드의 위치와 가득 찬 손패의 재활용 시점을 검증한다.
    {
        var deck=Hand.Starter(); // 카드 장수를 유지한 채 같은 종류가 두 번 나오는 첫 손패를 만든다.
        var copy=deck[8];deck.RemoveAt(8);deck.Insert(3,copy); // 첫 번째 플레임폭스와 같은 카드를 네 번째 자리로 옮긴다.
        var h=new Hand(deck,66);var m=new Match(h); // 교환 전부터 실제 배치와 버리기 명령을 연결한다.
        Expect(!m.Discard(0) && h.Start(),"교환 전 버리기 차단"); // 교환 전의 잘못된 입력은 손패를 바꾸지 않는다.
        var opening=h.Held.ToArray();int mana=m.Mp; // 배치를 취소한 뒤 복원할 기준을 기록한다.
        Expect(opening[0]==opening[3] && m.Place(1,0) && m.Place(3,9),"같은 카드 양옆 배치"); // 두 번째 플레임폭스 앞뒤에서 카드 두 장이 빠진다.
        Expect(m.Discard(2) && !m.Discard(0),"중복 카드 중 뒤쪽 한 장만 버리기"); // 손에 남은 첫 번째 플레임폭스는 그대로 둔다.
        Expect(m.UndoVisible(9) && m.UndoVisible(0),"버린 자리 양쪽 배치 취소"); // 오른쪽부터 취소해 왼쪽의 빈자리도 함께 계산하게 한다.
        Expect(h.Held.SequenceEqual(opening.Where((card,index)=>index!=3)) && h.Grave.Single()==copy && m.Mp==mana,"버린 자리만 제외하고 손패와 마나 복원"); // 동일한 카드의 다른 위치가 사라지는 오류를 잡는다.
        var actual=new Hand(Hand.Starter(),66);var control=new Hand(Hand.Starter(),66); // 같은 시드로 정상 입력과 반복 입력의 결과를 비교한다.
        Expect(actual.Start(1,1) && control.Start(1),"중복 교환 위치 처리"); // 한 슬롯을 두 번 선택해도 교체와 섞기는 한 번이어야 한다.
        Expect(actual.Held.SequenceEqual(control.Held) && actual.DrawPile.SequenceEqual(control.DrawPile),"중복 교환 직후 손패와 더미 순서"); // 이후의 순환 검사와 구분해 교환 단계의 오류를 알린다.
        for(int turn=0;turn<14;turn++) // 첫 더미의 마지막 카드까지 손의 끝자리만 교체한다.
        {
            Expect(actual.Discard(5) && control.Discard(5),"턴별 마지막 카드 교체"); // 앞쪽 다섯 자리를 두 경로에서 고정한다.
            actual.NewTurn();control.NewTurn(); // 두 경로에서 다음 카드를 한 장씩 받는다.
        }
        Expect(actual.Draw(3)==0 && !actual.Empty && actual.DrawPile.Count==0 && actual.Grave.SequenceEqual(control.Grave),"손패가 찼을 때 재활용 보류"); // 빈 덱이라도 공간이 없으면 묘지를 섞거나 고갈을 표시하지 않는다.
        Expect(actual.Discard(5) && control.Discard(5),"재활용 직전 한 자리 확보"); // 마지막에 버린 카드까지 묘지에 포함한다.
        actual.NewTurn();control.NewTurn(); // 여유가 생긴 뒤 처음으로 묘지 전체를 재활용한다.
        Expect(actual.Held.SequenceEqual(control.Held) && actual.DrawPile.SequenceEqual(control.DrawPile) && actual.Grave.Count==0 && !actual.Discarded,"교환과 드로우 중복 요청 뒤 재활용 순서"); // 불필요한 섞기로 이후 손패나 난수 순서가 달라지지 않아야 한다.
    }
}
