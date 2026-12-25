using UnityEngine; // 로비에서 기존 금장 메뉴와 캐릭터 원화를 함께 그린다.
public sealed partial class Arena // 현재 프로필의 재화와 실제 수료 기록만 사용한다.
{
    static void LobbyCurrency(Rect panel,string icon,string title,int amount) // 금화와 인장의 그림, 이름, 수량을 같은 간격으로 표시한다.
    {
        Art("HUD/Roster",panel); // 전장과 같은 금장 바탕을 사용한다.
        float y=panel.center.y; // 그림과 글자의 세로 중심을 맞춘다.
        Art("Icon/"+icon,new Rect(panel.x+36,y-26,52,52),ScaleMode.ScaleToFit); // 금화와 인장의 원래 비율을 유지한다.
        Ink(new Rect(panel.x+92,y-23,77,46),title,21); // 두 재화의 이름을 구분한다.
        Fill(new Rect(panel.x+177,y-17,1,34),new Color(.68f,.48f,.25f,.60f)); // 이름 옆에 얇은 구분선을 넣는다.
        Ink(new Rect(panel.x+184,y-27,panel.width-214,54),amount.ToString(),26); // 보유량이 길어져도 패널 안에 맞춘다.
    }
    void CampusWallet(bool shop) // 로비와 상점에서 같은 저장 데이터의 잔액을 사용한다.
    {
        bool en=prefs.English; // 현재 언어를 확인한다.
        if(!shop) // 로비에서만 오른쪽 상단의 독립된 재화 패널을 사용한다.
        {
            LobbyCurrency(new Rect(612,35,313,86),"Gold",en?"Gold":"골드",profile.Gold); // 루미 위에 금화를 둔다.
            LobbyCurrency(new Rect(935,35,313,86),"Seal",en?"Seals":"인장",profile.Seals); // 업적 패널 위에 인장을 둔다.
            return; // 왼쪽 메뉴나 상점 머리글에 잔액을 중복 표시하지 않는다.
        }
        var tint=GUI.contentColor;GUI.contentColor=Color.white; // 상점의 남색 머리글에서는 밝은 글자를 사용한다.
        Label(new Rect(310,34,250,71),en?"Campus Shop":"아카데미 상점",26); // 상점의 제목 위치를 유지한다.
        string seals=en?profile.Seals+(profile.Seals==1?" seal":" seals"):"인장 "+profile.Seals; // 인장 수량과 단위를 표시한다.
        Art("Icon/Gold",new Rect(583,47,44,44),ScaleMode.ScaleToFit); // 상점의 금화 아이콘을 그린다.
        Label(new Rect(626,34,132,71),profile.Gold.ToString(),25); // 현재 골드 보유량을 표시한다.
        Art("Icon/Seal",new Rect(781,47,44,44),ScaleMode.ScaleToFit); // 상점의 인장 아이콘을 그린다.
        Label(new Rect(827,34,152,71),seals,24); // 구매 후 인장 잔액을 다시 읽는다.
        GUI.contentColor=tint; // 다른 메뉴의 색상을 복원한다.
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
    void CampusPanel() // 재화 아래의 한 영역에 루미, 실습 기록, 진행 안내를 정렬한다.
    {
        var record=new AcademyRecord(profile);bool en=prefs.English; // 보상을 다시 지급하지 않고 저장된 진행 상황을 읽는다.
        var panel=new Rect(874,136,373,447); // 오른쪽 위 재화 패널 아래에 업적판을 고정한다.
        Art("Portrait/LumiCampus",new Rect(514,panel.y-8,460,460),ScaleMode.ScaleToFit); // 투명 여백을 감안해 머리와 발을 업적판 양 끝에 맞춘다.
        Art("Frame/Archive",panel); // 업적과 승리 기록을 하나의 금장 패널에 표시한다.
        Art("Icon/Achievement",new Rect(923,panel.y+22,47,41),ScaleMode.ScaleToFit); // 제목 왼쪽에 트로피를 놓는다.
        Label(new Rect(975,panel.y+20,232,46),en?"Lumi   ·   Achievements":"루미   ·   실습 업적",19); // 업적판 윗줄에 제목을 표시한다.
        AcademyBadge(panel.y+86,"Advice",en?"Yui’s advice":"유이의 조언",en?"Lesson 6":"실습 6단계",record.Advice); // 기초 학습 달성 여부를 보여 준다.
        AcademyBadge(panel.y+179,"Welcome",en?"Welcome to Arclight":"아크라이트에 오신 걸\n환영합니다",en?"Orientation":"실습 수료",record.Welcome); // 실습 수료 여부를 따로 표시한다.
        Fill(new Rect(910,panel.y+284,300,2),new Color(.73f,.54f,.27f,.64f)); // 실습과 경기 기록을 나눈다.
        string progress=record.Wins+" / "+Match.Names.Length; // 승리 기록과 완료 안내에 같은 수치를 사용한다.
        Ink(new Rect(900,panel.y+296,321,37),(en?"Act 1 wins":"1막 경기 승리")+"     "+progress,19); // 승리한 경기 수를 표시한다.
        for(int i=0;i<Match.Names.Length;i++) // 경기마다 진행 칸 하나를 그린다.
        {
            var piece=new Rect(912+i*76,panel.y+342,70,12);Fill(piece,navy); // 각 진행 칸의 테두리를 그린다.
            Fill(new Rect(piece.x+2,piece.y+2,66,8),i<record.Wins?gold:new Color(.73f,.8f,.89f)); // 완료한 경기만 금색으로 표시한다.
        }
        string next=record.Complete?(en?"All matches cleared":"모든 경기 승리"):(en?"Next   ·   ":"다음 경기   ·   ")+record.Upcoming; // 다음 상대나 완료 상태를 고른다.
        Ink(new Rect(900,panel.y+366,321,42),next,16); // 업적판 하단에 다음 목표를 표시한다.
        var banner=new Rect(612,panel.yMax+6,636,100); // 재화 패널의 좌우 끝과 같은 폭을 사용하는 안내 영역이다.
        if(record.Complete) // 완료 기록은 인물 대사와 별개로 유지한다.
        {
            Art("Control/Tab",banner); // 네 경기의 완료 상태를 기존 배너로 표시한다.
            var caption=new Rect(banner.x+17,banner.y,banner.width-65,banner.height); // 완료 수치를 배너 중앙에 둔다.
            Label(caption,(en?"Act 1 cleared":"1막 경기 완료")+"   ·   "+progress,25); // 완료 문구도 같은 위치에 표시한다.
            return; // 대사와 성적이 겹치지 않게 한다.
        }
        string line=!record.Welcome?(en?"Let’s practise our first link!":"파트너와 첫 링크를 연습해 보자!"):(en?"Let’s play one more match together!":"오늘도 파트너랑 한 경기 더 뛰어 볼까?"); // 실습 진행에 맞는 인사를 고른다.
        Dialogue(new Rect(617,582,621,102),"Portrait/LumiCampus",en?"Lumi":"루미",line,22); // 루미의 이름과 대사를 분리해 실습 기록 아래에 표시한다.
    }
}
