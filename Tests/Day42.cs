using System.Linq; // 슬롯별 카드 순서를 비교한다.
public static partial class Check // 세 덱을 바꾸며 저장과 복원을 검증한다.
{
    static void Day42() // 초안을 보존하며 다른 덱으로 출전할 수 있어야 한다.
    {
        var p=new Profile();var list=(string[])p.Deck.Clone();p.SwitchDeck(1); // 새 칸은 현재 덱으로 만든다.
        var c=Card.Get(list[0]);p.Change(c,-1);Expect(!p.ValidDeck,"19장 초안"); // 첫 칸과 다른 구성을 만든다.
        p.SwitchDeck(0);Expect(p.ValidDeck && list.SequenceEqual(p.Deck),"원본 보존"); // 이전 덱을 다시 읽는다.
        p.SwitchDeck(2);p.Change(Card.Get(list[1]),-1); // 세 번째 칸도 독립적으로 편집한다.
        var stream=new System.IO.MemoryStream();var codec=new System.Xml.Serialization.XmlSerializer(typeof(Profile)); // 실제와 동일한 저장 포맷을 사용한다.
        codec.Serialize(stream,p);stream.Position=0;var q=(Profile)codec.Deserialize(stream);stream.Dispose(); // 메모리로 저장 후 복원한다.
        Expect(q.ValidSlots() && q.ActiveSlot==2 && q.Deck.Length==19,"세 번째 편성 복구"); // 마지막으로 고른 칸을 확인한다.
        q.SwitchDeck(1);Expect(q.Count(c)==p.Owned(c)-1 && q.Deck.Length==19,"두 번째 초안 보관"); // 두 번째 덱의 다른 카드를 확인한다.
        q.SwitchDeck(0);Expect(q.ValidDeck && list.SequenceEqual(q.Deck),"첫 번째 덱 유지"); // 유효한 덱으로 복귀한다.
        q.SlotTwo=new[]{"unknown"};Expect(!q.ValidSlots(),"미등록 카드 거부"); // 선택하지 않은 덱도 무결성을 확인한다.
    }
}
