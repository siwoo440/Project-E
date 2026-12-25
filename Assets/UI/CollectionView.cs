using UnityEngine; // 도감 목록의 입력을 처리한다.
public sealed partial class Arena // 실제 보유량과 편성 가능 장수를 비교한다.
{
    void Collection() // 카드 도감을 그린다.
    {
        Art("Campus",new Rect(0,0,1280,720)); // 도감 배경을 덱 편성실과 연결한다.
        Art("Frame/Archive",new Rect(17,0,1246,720)); // 덱 편성과 같은 금테의 가로형 도감을 편다.
        if(artIndex>=0){ArtAlbum();return;} // 원화 목록은 소유한 카드와 별도로 열람한다.
        Label(new Rect(138,37,178,68),prefs.English?"Collection":"소환수 도감",24); // 제목과 보유 골드를 구분한다.
        Art("Icon/Gold",new Rect(320,53,35,35),ScaleMode.ScaleToFit); // 상점과 같은 금화를 표시한다.
        Label(new Rect(355,37,82,68),profile.Gold.ToString(),20); // 수량이 길어도 원화 보기 버튼과 겹치지 않는다.
        if(opened!=null){InspectBook();return;} //  닫기 전에는 목록에 입력이 전달되지 않는다.
        GradeFilters(442,ref bookFilter); // 도감은 미획득 카드를 포함한 등급별 목록을 보여 준다.
        OrderButton(new Rect(807,47,149,48),bookOrder); // 덱 정렬과 별개로 도감의 기준을 선택한다.
        if(Button(new Rect(963,45,193,51),prefs.English?"Gallery":"원화 보기",18)){SelectArt(0);return;} // 도감에서 미채택 후보와 합체 원화를 포함한 전체 목록을 연다.
        var cards=VisibleBookCards();Browse(ref bookPage,Mathf.Max(1,(cards.Length+11)/12),574,613,228); // 도감에 등록된 카드 전체를 열두 장씩 본다.
        for(int i=0;i<12 && bookPage*12+i<cards.Length;i++) // 잠긴 항목도 표시한다.
        {
            var c=cards[bookPage*12+i];int amount=profile.Owned(c);var r=new Rect(67+289*(i%4),130+151*(i/4),279,143); // 네 열 세 행 모두 패널 안의 같은 여백을 유지한다.
            Art("Frame/Index"+c.Rarity,r); // 도감의 공통 카드 배경을 넣는다.
            if(amount>0)Art("Units/"+c.Art,new Rect(r.x+15,r.y+9,110,93),ScaleMode.ScaleToFit); // 원화가 카드명이나 금테에 닿지 않도록 여백을 둔다.
            else Ink(new Rect(r.x+8,r.y+6,118,100),"?",56); // 아직 얻지 못한 상대의 모습은 가린다.
            Ink(new Rect(r.x+119,r.y+13,89,32),amount==0?(prefs.English?"Locked":"미획득"):TraitName(c.Trait),15); // 미획득 상태에서 이름과 실제 능력은 숨긴다.
            Grade(new Rect(r.x+207,r.y+14,55,29),c.Rarity); // 잠긴 카드도 등급을 식별하게 한다.
            if(amount>0)ElementIcon(new Rect(r.x+10,r.y+10,31,31),c.ElementEn); // 미획득 원화를 공개하지 않고 소유한 카드만 속성을 알린다.
            if(amount>0) // 획득한 카드에만 기본 능력치와 수량을 표시한다.
            {
                Mark(r.x+124,r.y+45,"MP",c.Cost.ToString(),45); // 소환 코스트를 물방울로 표시한다.
                Mark(r.x+171,r.y+45,"Attack",c.Attack.ToString(),45); // 검 오른쪽에 공격력을 표시한다.
                Mark(r.x+218,r.y+45,"HP",c.Hp.ToString(),45); // 하트 오른쪽에 체력을 표시한다.
                Ink(new Rect(r.x+124,r.y+70,140,27),(prefs.English?"Owned ":"보유 ")+amount,15); // 최대 수량과 현재 보유량을 분리한다.
            }
            if(amount==0)continue; // 얻지 못한 카드의 이름과 한도는 공개하지 않는다.
            Ink(new Rect(r.x+16,r.y+101,164,31),c.Name,16); // 길이가 다른 카드명도 테두리 안으로 맞춘다.
            if(GUI.Button(r,"",GUIStyle.none)){opened=c;Cue("01");} // 보유한 카드만 상세 정보에 접근한다.
            string limit=prefs.English?"Max "+Profile.Limit(c):"최대 "+Profile.Limit(c)+"장"; // 영문 표기에 한국어 수량 단위를 섞지 않는다.
            Ink(new Rect(r.x+184,r.y+101,76,31),limit,15); // 이름과 독립된 열에 편성 한도를 맞춘다.
        }
        Fill(new Rect(80,587,1120,2),new Color(.74f,.55f,.27f,.62f)); // 카드와 하단 동작을 금색 선으로 분리한다.
        if(ChoiceButton(new Rect(93,601,434,64),"초과 카드 자동 환산   "+(profile.ConvertExtras?"ON":"OFF"),profile.ConvertExtras,20)){profile.ConvertExtras=!profile.ConvertExtras;Cue("01");} // 새 획득에만 적용될 환산 상태를 표시한다.
        if(Button(new Rect(864,601,323,64),"덱 편성으로"))screen="Deck"; // 덱 화면으로 복귀한다.
    }
}
