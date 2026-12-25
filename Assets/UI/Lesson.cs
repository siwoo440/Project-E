using UnityEngine; // 튜토리얼 안내와 실습판을 표시한다.
public sealed partial class Arena // 튜토리얼의 진행과 저장을 관리한다.
{
    School school; // 현재 학습 세션을 유지한다.
    void Enroll(bool manual=true){school=new School{Manual=manual};ResetLessonInput();screen="Lesson";saveError="";} // 실습 입력을 초기화하고 사용자의 직접 조작을 기본으로 한다.
    static readonly string[] lessonTitles={ // 일곱 단원의 목표를 한 줄로 알려 준다.
        "첫 파트너와의 만남","소환수 배치","자동 전투","탄야의 밀어내기","마나와 배치 취소","특징 시너지","실습 수료" // 학습 단계 순서와 제목을 맞춘다.
    };
    static readonly string[] lessonNotes={ // 세부 행동마다 설명과 다음 행동을 구분한다.
        "루미나리아에 온 걸 환영합니다.\n아크라이트 아카데미에서 첫 파트너와 링크해 보세요.\n소환 대결은 안전한 스포츠입니다.", // 입학과 첫 파트너를 소개한다.
        "처음 받은 5장에 1장을 더 뽑았어요.\n아래 손패의 플레임폭스를 드래그해서\n파란 칸 (3, 2)에 놓아 보세요.", // 드래그 조작과 기본 드로우를 소개한다.
        "아군 두 기를 소환해 마나 3을 썼어요.\n턴 종료를 누르면 아군부터 번갈아 행동해요.", // 두 기 배치 결과를 강조한다.
        "홀수 턴은 아군이, 짝수 턴은 상대가 먼저 움직여요.\n양쪽이 번갈아 행동한 뒤 살아남은 수만큼\n패한 쪽 소환사의 체력이 줄어요.", // 행동 순서와 정산 방법을 안내한다.
        "두 번째 턴에는 (5, 3)에 적 플레임폭스가 있어요.\n탄야를 (3, 3)에 놓아 적을 밀어 보세요.", // 두 칸 떨어진 적을 선택한다.
        "탄야는 두 칸 앞까지 적을 밀 수 있어요.\n플레임폭스가 (5, 3)에서 (6, 3)으로 이동했어요.", // 밀기 전과 후의 위치를 비교한다.
        "새 연습판의 기본 마나는 5입니다.\n매 턴 1씩 늘어나 최대 10까지 쓸 수 있어요.\n비용 8인 블레이즈 에이스를 (3, 3)에 놓아 보세요.", // 마나 부족이 일어날 조건을 제시한다.
        "마나 부족으로 카드를 쓰지 않았어요.\n이번에는 비용 2인 플레임폭스를\n(3, 3)에 놓아 보세요.", // 배치 취소에 사용할 소환수를 안내한다.
        "지원 카드 2장으로 매 턴 MP를 1 더 받아요.\n오른쪽 덱의 빈자리에 두 장을 더 넣어 보세요.", // 실습용 덱의 목표를 설명한다.
        "지원 카드 4장이면 지원 소환수는 10% 확률로 회피해요.\n소환학 개론에서는 시너지를 적용하지 않습니다.", // 두 번째 시너지와 학습전 예외를 구분한다.
        "학습 업적을 획득했습니다.\n실습을 마치고 로비에서 첫 경기에 도전하세요." // 실습 수료와 경기 진입을 안내한다.
    };
    static readonly string[] lessonActions={ // 해당 단계의 허용 동작을 버튼에 표시한다.
        "첫 파트너와 링크","","턴 종료","2턴으로","","턴 종료","","환급 완료   ·   다음","","학습 기록","실습 완료" // 직접 실습을 해야 하는 단계에서는 확인 버튼을 넣지 않는다.
    };
    void LessonGuide(int step,int chapter) // 안내 인물과 학습 목표를 한 패널에 묶는다.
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
        string emblem=step>=8 && step<10?traitArt[(int)SummonTrait.Support]:step==10?"Faction/Legacy":step>=6?"Icon/MP":step>=4?"Units/EX-01":"Units/N-01"; // 해당 단원에서 배울 대상을 그림으로 예고한다.
        Art(emblem,new Rect(365,165,117,92),ScaleMode.ScaleToFit); // 소환수 또는 진영 문장을 제목 위에 배치한다.
        Ink(new Rect(250,260,344,53),lessonTitles[chapter-1],26); // 현재 단원의 제목을 강조한다.
        Fill(new Rect(73,337,508,2),new Color(.74f,.55f,.27f,.62f)); // 설명과 인물 영역을 얇은 금색 선으로 구분한다.
        Ink(new Rect(59,346,536,103),LessonText(step),19); // 지시문을 밝은 바탕에 남색 글자로 표시한다.
    }
    static void LessonValue(int slot,string icon,string title,string amount) // 상태값별로 같은 크기의 작은 칸을 만든다.
    {
        float x=69+slot*174; // 상태 칸을 세 개씩 일정한 간격으로 배치한다.
        Art("Control/ListRow",new Rect(x,462,168,59)); // 체력과 마나의 배경을 일정하게 맞춘다.
        Art("Icon/"+icon,new Rect(x+12,477,26,27),ScaleMode.ScaleToFit); // 하트와 물방울을 해당 수치 옆에 표시한다.
        Ink(new Rect(x+40,466,116,50),title+"  "+amount,17); // 현재 수치만 숫자 전용 글꼴로 그린다.
    }
    void LessonStatus(int step,Match duel) // 단원과 관련된 정보만 안내문 밑에 표시한다.
    {
        if(step>0 && step<8) // 전투 실습에서는 실제 판정 결과를 보여 준다.
        {
            LessonValue(0,"HP","내 HP",duel.AllyHp.ToString()); // 아군 소환사의 남은 체력을 표시한다.
            LessonValue(1,"HP","상대 HP",duel.EnemyHp.ToString()); // 상대 소환사의 남은 체력을 표시한다.
            LessonValue(2,"MP","MP",duel.Mp+" / "+duel.MaxMp); // 현재와 최대 마나를 함께 표시한다.
            return; // 전투와 무관한 진도 안내를 생략한다.
        }
        Art("Control/ListRow",new Rect(69,462,516,59)); // 덱과 실습 수료에는 한 줄짜리 정보판을 쓴다.
        int count=school.Samples; // 시범 덱에 실제로 들어간 카드 수를 읽는다.
        string info=step==0?"첫 파트너     플레임폭스":step==10?"다음 경기     소환학 개론": "지원   "+count+"장     ·     "+Profile.Level(count)+"단계"; // 현재 예시와 다음 목적지를 알려 준다.
        Ink(new Rect(80,463,494,56),info,19); // 핵심 정보를 가운데 배치한다.
    }
    void Lesson() // 실습 세션과 현재 패널을 연결한다.
    {
        int step=school.Step;var duel=school.BoardView; // 표시와 입력에 동일한 세부 단계를 사용한다.
        Art(step==0 || step==10?"Heroes":"Campus",new Rect(0,0,1280,720)); // 입학과 수료 때는 주인공의 모습을 보여 준다.
        Fill(new Rect(0,0,1280,720),new Color(.025f,.055f,.14f,.19f)); // 밝은 배경 위에서도 설명 패널의 경계를 분명하게 한다.
        LessonGuide(step,school.Number); // 담당자와 현재 학습 내용을 표시한다.
        LessonStatus(step,duel); // 실습 상태를 숫자로 표시한다.
        if(step>0 && step<8)LessonBoard(step,duel); // 실제 배치와 밀기 결과를 좌표가 있는 전장에 표시한다.
        if(step==8 || step==9)LessonDeck(school.Samples); // 진영 보너스 해금 과정을 카드로 비교한다.
        if(LessonAction(step)) // 설명과 전투 확인만 버튼으로 넘기고 나머지는 직접 실습한다.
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
