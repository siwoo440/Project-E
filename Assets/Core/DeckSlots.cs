public sealed partial class Profile // 덱 세 칸을 한 프로필의 카드 보유량 안에서 관리한다.
{
    public int ActiveSlot;public string[] SlotOne,SlotTwo,SlotThree; // 구버전에서는 덱 한 칸만 선택된 것으로 본다.
    public void SwitchDeck(int index) // 저장하지 않은 초안도 다른 칸으로 이동할 때 보존한다.
    {
        if(index<0 || index>2 || index==ActiveSlot)return; // 잘못된 인덱스와 중복 선택은 무시한다.
        if(ActiveSlot==0)SlotOne=Deck;else if(ActiveSlot==1)SlotTwo=Deck;else SlotThree=Deck; // 현재 편성을 해당 칸에 보관한다.
        var to=index==0?SlotOne:index==1?SlotTwo:SlotThree; // 처음 선택하는 칸은 현재 덱을 복제한다.
        Deck=(string[])(to??Deck).Clone();ActiveSlot=index; // 다른 덱을 수정해도 원래 편성을 유지한다.
    }
    public bool ValidSlots() // 다른 칸에 있는 모든 초안까지 불러오기 전에 검사한다.
    {
        if(ActiveSlot<0 || ActiveSlot>2)return false; // 선택 상태의 범위를 검사한다.
        foreach(var list in new[]{SlotOne,SlotTwo,SlotThree}) // 각 슬롯의 장수와 소유권을 독립적으로 확인한다.
        {
            if(list==null)continue; // 빈 슬롯은 나중에 처음 선택할 때 복제한다.
            if(list.Length>20)return false; // 초안도 한도를 넘을 수 없다.
            int total=0; // 등록된 카드 수를 합친다.
            foreach(var card in Card.All) // 같은 카드는 한 덱 안에서만 한도를 센다.
            {
                int amount=System.Array.FindAll(list,key=>card.Id==key).Length; // 해당 카드의 수량을 확인한다.
                if(amount>Limit(card) || amount>Owned(card))return false;total+=amount; // 초과 복제를 거부한다.
            }
            if(total!=list.Length)return false; // 알 수 없는 카드는 복원하지 않는다.
        }
        return true; // 각 칸이 유효한 프로필이다.
    }
}
