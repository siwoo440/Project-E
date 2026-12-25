using UnityEngine; // 로비에서 기존 금장 메뉴와 캐릭터 원화를 함께 그린다.
public sealed partial class Arena // 현재 프로필의 재화와 실제 수료 기록만 사용한다.
{
    void CampusWallet(bool shop) // 로비와 상점에서 동일한 골드와 인장 수량을 표시한다.
    {
        bool en=prefs.English;var tint=GUI.contentColor; // 현재 언어와 글자색을 보관한다.
        GUI.contentColor=shop?Color.white:navy; // 어두운 상점 머리글과 밝은 로비 상태판을 구별한다.
        var title=shop?new Rect(310,34,250,71):new Rect(104,213,132,49); // 로비의 상태 영역 밖에 글자가 나오지 않게 한다.
        Label(title,shop?(en?"Campus Shop":"아카데미 상점"):(en?"Arclight":"아크라이트"),shop?26:19); // 기존 메뉴의 표시명을 유지한다.
        string seals=en?profile.Seals+(profile.Seals==1?" seal":" seals"):"인장 "+profile.Seals; // 실제 주문에 쓰는 인장 수량을 표시한다.
        Art("Icon/Gold",shop?new Rect(583,47,44,44):new Rect(247,219,36,36),ScaleMode.ScaleToFit); // 골드에는 별 무늬 금화를 사용한다.
        Label(shop?new Rect(626,34,132,71):new Rect(282,214,92,47),profile.Gold.ToString(),shop?25:19); // 숫자가 길면 기존 숫자 글꼴에서 폭을 줄인다.
        Art("Icon/Seal",shop?new Rect(781,47,44,44):new Rect(384,220,34,34),ScaleMode.ScaleToFit); // 인장에는 붉은 봉인 문양을 쓴다.
        Label(shop?new Rect(827,34,152,71):new Rect(419,214,105,47),seals,shop?24:18); // 구매 후 바뀐 잔액을 다시 읽는다.
        GUI.contentColor=tint; // 나머지 메뉴에는 기존 글자색을 사용한다.
    }
    static void AcademyBadge(float y,string art,string title,string task,bool earned) // 달성한 업적과 조건을 충족하지 못한 업적을 따로 나타낸다.
    {
        Art("Control/ListRow",new Rect(896,y,329,87)); // 두 기록에 같은 여백을 사용한다.
        var icon=ArtTexture("Icon/"+art);var tint=GUI.color; // 리소스의 투명도와 기존 색상을 보관한다.
        if(!earned)GUI.color=new Color(.62f,.65f,.76f,.62f); // 미달성 배지는 흐리게 표시하되 문구는 밝게 유지한다.
        if(icon!=null)GUI.DrawTexture(new Rect(910,y+13,61,61),icon,ScaleMode.ScaleToFit,true,1f,Color.white,0,30); // 원화의 팔각 금테를 살리고 사각 모서리를 잘라낸다.
        GUI.color=tint; // 뒤에 그리는 업적명까지 흐려지지 않게 한다.
        Ink(new Rect(976,y+8,233,42),title,16); // 두 줄 이름이 아래 조건과 겹치지 않게 한다.
        string state=earned?(prefs.English?"Done":"달성"):(prefs.English?"Pending":"미달성"); // 색에 의존하지 않고 달성 여부를 적는다.
        var old=GUI.contentColor;GUI.contentColor=earned?new Color(.02f,.38f,.26f):new Color(.34f,.31f,.38f); // 달성 상태의 글자색을 구분한다.
        Label(new Rect(973,y+51,239,27),task+"  ·  "+state,14);GUI.contentColor=old; // 실제 학습 완료 조건을 함께 안내한다.
    }
    void CampusPanel() // 로비 오른쪽의 비어 있던 창가에 주인공과 진행 기록을 배치한다.
    {
        var record=new AcademyRecord(profile);bool en=prefs.English; // 보상을 다시 지급하지 않고 기존 학습 여부를 읽는다.
        Art("Portrait/LumiCampus",new Rect(514,42,460,460),ScaleMode.ScaleToFit); // 투명 여백이 있는 루미의 발을 실내 바닥에 맞춘다.
        Art("Frame/Archive",new Rect(874,32,373,447)); // 로비와 경기 선택에 같은 금장 패널을 사용한다.
        Art("Icon/Achievement",new Rect(923,54,47,41),ScaleMode.ScaleToFit); // 업적 목록에는 트로피 메달을 붙인다.
        Label(new Rect(975,52,232,46),en?"Lumi   ·   Achievements":"루미   ·   실습 업적",19); // 업적의 범위가 실습 두 종류임을 표시한다.
        AcademyBadge(118,"Advice",en?"Yui’s advice":"유이의 조언",en?"Lesson 6":"실습 6단계",record.Advice); // 여섯 단계 학습 완료 여부를 읽는다.
        AcademyBadge(211,"Welcome",en?"Welcome to Arclight":"아크라이트에 오신 걸\n환영합니다",en?"Orientation":"실습 수료",record.Welcome); // 마지막 수료 확인을 별도 업적으로 표시한다.
        Fill(new Rect(910,316,300,2),new Color(.73f,.54f,.27f,.64f)); // 수업과 정식 경기의 진도를 분리한다.
        Ink(new Rect(900,328,321,37),(en?"Act 1 wins":"1막 경기 승리")+"     "+record.Wins+" / "+Match.Names.Length,19); // 보스가 열렸을 때와 실제 이겼을 때를 구분한다.
        for(int i=0;i<Match.Names.Length;i++) // 재승이나 패배 때문에 네 칸이 잘못 채워지지 않게 한다.
        {
            var piece=new Rect(912+i*76,374,70,12);Fill(piece,navy); // 네 경기의 경계가 분명한 남색 테두리를 만든다.
            Fill(new Rect(piece.x+2,piece.y+2,66,8),i<record.Wins?gold:new Color(.73f,.8f,.89f)); // 실제 통과한 각 경기의 구간만 금색으로 채운다.
        }
        string next=record.Complete?(en?"All matches cleared":"모든 경기 승리"):(en?"Next   ·   ":"다음 경기   ·   ")+record.Upcoming; // 마지막 경기 뒤에는 새 전투가 생긴 것처럼 안내하지 않는다.
        Ink(new Rect(900,398,321,42),next,16); // 선행 경기 승리로 해금한 다음 과제를 보여 준다.
        if(record.Complete)return; // 완료 저장은 기존 1막 완료 배너가 같은 위치를 사용한다.
        string line=!record.Welcome?(en?"Let’s practise our first link!":"파트너와 첫 링크를 연습해 보자!"):(en?"Let’s play one more match together!":"오늘도 파트너랑 한 경기 더 뛰어 볼까?"); // 루미의 인사를 수료 상태에 맞춘다.
        Art("Control/Tab",new Rect(659,495,572,94)); // 배너가 주인공의 얼굴과 업적을 가리지 않게 둔다.
        Label(new Rect(675,496,511,93),(en?"Lumi":"루미")+"    “"+line+"”",18); // 장면 전환이나 추가 확인 없이 한 줄로 읽게 한다.
    }
}
