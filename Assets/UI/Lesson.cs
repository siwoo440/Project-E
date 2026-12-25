using UnityEngine; // 튜토리얼 안내와 실습판을 표시한다.
public sealed partial class Arena // 튜토리얼의 진행과 저장을 관리한다.
{
    School school; // 현재 학습 세션을 유지한다.
    void Enroll(){school=new School();screen="Lesson";saveError="";} // 복습할 때도 실습용 프로필로 진입한다.
    static readonly string[] lessonTitles={ // 일곱 단원의 목표를 한 줄로 알려 준다.
        "첫 파트너와의 만남","소환수 배치","자동 전투","탄야의 밀어내기","마나와 배치 취소","진영 시너지","실습 수료" // 학습 단계 순서와 제목을 맞춘다.
    };
    static readonly string[] lessonNotes={ // 세부 행동마다 설명과 다음 행동을 구분한다.
        "루미나리아에 온 걸 환영합니다.\n아크라이트 아카데미에서 첫 파트너와 링크해 보세요.\n소환 대결은 안전한 스포츠입니다.", // 입학과 첫 파트너를 소개한다.
        "첫 손패 5장에 1장을 더 뽑아 6장으로 시작해요.\n플레임폭스를 파란 칸 (3, 2)에 배치해 보세요.", // 첫 배치 위치와 손패를 설명한다.
        "플레임폭스를 소환해 마나 2를 사용했어요.\n이제 턴을 종료해 자동 전투를 지켜보세요.", // 배치 비용을 확인한다.
        "홀수 턴은 아군이, 짝수 턴은 상대가 먼저 움직여요.\n양쪽이 번갈아 행동한 뒤 살아남은 수만큼\n패한 쪽 소환사의 체력이 줄어요.", // 행동 순서와 정산 방법을 안내한다.
        "두 번째 턴에는 (5, 3)에 적 플레임폭스가 있어요.\n탄야를 (3, 3)에 놓아 적을 밀어 보세요.", // 두 칸 떨어진 적을 선택한다.
        "탄야는 두 칸 앞까지 적을 밀 수 있어요.\n플레임폭스가 (5, 3)에서 (6, 3)으로 이동했어요.", // 밀기 전과 후의 위치를 비교한다.
        "기본 최대 마나는 5에서 매 턴 1씩 늘어납니다.\n최대치는 10입니다.\n비용 8인 블레이즈 에이스를 소환해 보세요.", // 자원이 모자란 상황을 재현한다.
        "지금은 마나가 부족합니다.\n턴을 확정하기 전에는 배치를 취소하면\n사용한 마나를 모두 돌려받습니다.", // 확정 전 취소만 가능함을 강조한다.
        "같은 진영 카드를 덱에 2장 넣으면\n첫 번째 진영 효과가 열립니다.", // 첫 번째 시너지 조건을 표시한다.
        "같은 진영 카드 4장으로 두 번째 효과도 열립니다.\n소환학 개론에서는 시너지를 적용하지 않습니다.", // 두 번째 시너지와 학습전 예외를 구분한다.
        "학습 업적을 획득했습니다.\n실습을 마치고 로비에서 첫 경기에 도전하세요." // 실습 수료와 경기 진입을 안내한다.
    };
    static readonly string[] lessonActions={ // 해당 단계의 허용 동작을 버튼에 표시한다.
        "첫 파트너와 링크","플레임폭스 배치   (3, 2)","턴 종료","2턴으로","탄야 배치   (3, 3)","전투 확인","비용 8 소환","환급 규칙 확인","덱에 2장 더 추가","학습 기록","실습 완료" // 기존 입력 순서에 맞춘다.
    };
    static void LessonGuide(int step,int chapter) // 안내 인물과 학습 목표를 한 패널에 묶는다.
    {
        Art("Frame/Lesson",new Rect(22,24,610,672)); // 금테와 남색 제목 영역이 있는 실습 전용 패널을 놓는다.
        Label(new Rect(116,61,422,61),"소환 실습      "+chapter+" / 7",27); // 일곱 단원 가운데 현재 진도를 표시한다.
        bool head=step==0 || step==10; // 입학과 수료 때는 학원장이 인사한다.
        string face=head?"Headmaster":step<6?"Yui":"Professor"; // 실습 진행에 맞는 인물 일러스트를 고른다.
        string speaker=head?"학원장":step<6?"유이":"레이든 교수"; // 인물의 이름을 초상 아래에 표시한다.
        GUI.BeginGroup(new Rect(63,155,184,145)); // 상반신만 보이게 초상 표시 범위를 한정한다.
        Art("Portrait/"+face,new Rect(-98,0,380,380),ScaleMode.ScaleToFit); // 안내자의 얼굴과 상체를 크게 표시한다.
        GUI.EndGroup(); // 아래의 이름표는 잘리지 않게 원래 좌표를 복원한다.
        Art("Control/Tab",new Rect(59,278,193,45)); // 초상 하단을 금테 명패로 마감한다.
        Label(new Rect(65,278,166,45),speaker,18); // 명패 안에 담당자 이름을 중앙 정렬한다.
        string emblem=step>=8 && step<10?"Faction/Nebula":step==10?"Faction/Legacy":step>=6?"Icon/MP":step>=4?"Units/EX-01":"Units/N-01"; // 해당 단원에서 배울 대상을 그림으로 예고한다.
        Art(emblem,new Rect(365,165,117,92),ScaleMode.ScaleToFit); // 소환수 또는 진영 문장을 제목 위에 배치한다.
        Ink(new Rect(250,260,344,53),lessonTitles[chapter-1],26); // 현재 단원의 제목을 강조한다.
        Fill(new Rect(73,337,508,2),new Color(.74f,.55f,.27f,.62f)); // 설명과 인물 영역을 얇은 금색 선으로 구분한다.
        Ink(new Rect(59,346,536,103),lessonNotes[step],19); // 지시문을 밝은 바탕에 남색 글자로 표시한다.
    }
    static void LessonValue(int slot,string icon,string title,string amount) // 상태값별로 같은 크기의 작은 칸을 만든다.
    {
        float x=69+slot*174; // 상태 칸을 세 개씩 일정한 간격으로 배치한다.
        Art("Control/ListRow",new Rect(x,462,168,59)); // 체력과 마나의 배경을 일정하게 맞춘다.
        Art("Icon/"+icon,new Rect(x+12,477,26,27),ScaleMode.ScaleToFit); // 하트와 물방울을 해당 수치 옆에 표시한다.
        Ink(new Rect(x+40,466,116,50),title+"  "+amount,17); // 현재 수치만 숫자 전용 글꼴로 그린다.
    }
    static void LessonStatus(int step,Match duel) // 단원과 관련된 정보만 안내문 밑에 표시한다.
    {
        if(step>0 && step<8) // 전투 실습에서는 실제 판정 결과를 보여 준다.
        {
            LessonValue(0,"HP","내 HP",duel.AllyHp.ToString()); // 아군 소환사의 남은 체력을 표시한다.
            LessonValue(1,"HP","상대 HP",duel.EnemyHp.ToString()); // 상대 소환사의 남은 체력을 표시한다.
            LessonValue(2,"MP","MP",duel.Mp+" / "+duel.MaxMp); // 현재와 최대 마나를 함께 표시한다.
            return; // 전투와 무관한 진도 안내를 생략한다.
        }
        Art("Control/ListRow",new Rect(69,462,516,59)); // 덱과 실습 수료에는 한 줄짜리 정보판을 쓴다.
        int count=step==8?2:4; // 시너지 예시에 넣은 카드 수를 읽는다.
        string info=step==0?"첫 파트너     플레임폭스":step==10?"다음 경기     소환학 개론":"성운관   "+count+"장     ·     "+Profile.Level(count)+"단계"; // 현재 예시와 다음 목적지를 알려 준다.
        Ink(new Rect(80,463,494,56),info,19); // 핵심 정보를 가운데 배치한다.
    }
    void Lesson() // 실습 세션과 현재 패널을 연결한다.
    {
        int step=school.Step;var duel=school.Duel; // 표시와 입력에 동일한 세부 단계를 사용한다.
        Art(step==0 || step==10?"Heroes":"Campus",new Rect(0,0,1280,720)); // 입학과 수료 때는 주인공의 모습을 보여 준다.
        Fill(new Rect(0,0,1280,720),new Color(.025f,.055f,.14f,.19f)); // 밝은 배경 위에서도 설명 패널의 경계를 분명하게 한다.
        LessonGuide(step,school.Number); // 담당자와 현재 학습 내용을 표시한다.
        LessonStatus(step,duel); // 실습 상태를 숫자로 표시한다.
        if(step>0 && step<8)LessonBoard(step,duel); // 실제 배치와 밀기 결과를 좌표가 있는 전장에 표시한다.
        if(step==8 || step==9)LessonDeck(step==8?2:4); // 진영 보너스 해금 과정을 카드로 비교한다.
        if(Button(new Rect(91,544,472,78),lessonActions[step],21)) // 현재 지시한 행동만 진행한다.
        {
            if(school.Accept(step,profile) && step>=9) // 학습 기록과 수료 기록을 각각 저장한다.
            {
                try{profile.Save(SavePath);if(step==10)screen="Lobby";} // 수료 뒤 로비에 진입한다.
                catch(System.Exception){school.Back();saveError="저장에 실패했습니다. 다시 시도하세요.";} // 저장 실패 시 같은 동작을 다시 할 수 있다.
            }
        }
        if(!string.IsNullOrEmpty(saveError))Ink(new Rect(65,624,524,28),saveError,15); // 저장 오류를 버튼 아래 여백에 표시한다.
    }
}
