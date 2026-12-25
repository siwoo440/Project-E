using UnityEngine; // 실습의 손패와 클릭 가능한 덱을 표시한다.
public sealed partial class Arena // 수강 중인 플레이어의 조작만 현재 연습판에 전달한다.
{
    int lessonDrag=-1;float lessonDue;string lessonHint=""; // 손패 위치와 다음 행동 시점 및 오입력 안내를 기억한다.
    void ResetLessonInput() // 이전 실습에서 잡은 카드와 경고가 남지 않게 한다.
    {
        lessonDrag=-1;lessonDue=0;lessonHint=""; // 새 실습을 초기 상태로 돌린다.
    }
    string LessonText(int step) // 완료된 세부 행동에 따라 다음 지시를 갱신한다.
    {
        if(step==1 && school.Placed==1)return "이제 아쿠아슬라임을 (2, 3)으로 옮겨 보세요.\n비용은 마나 1입니다."; // 두 번째 소환수를 안내한다.
        if(step==7 && school.Refunded)return "마나 2를 전부 돌려받았어요.\n플레임폭스도 손패로 돌아왔습니다."; // 배치 취소의 결과를 확인한다.
        if(step==7 && school.WaitingUndo)return "마나 2를 사용했습니다.\n(3, 3)에 있는 플레임폭스를 클릭해\n배치를 취소해 보세요."; // 실제 전장 클릭을 유도한다.
        if(step==8 && school.Samples==3)return "성운관 카드 3장으로는 여전히 1단계예요.\n남은 + 칸을 눌러 한 장 더 넣어 보세요."; // 두 임계값 사이의 차이를 설명한다.
        return lessonNotes[step]; // 그 밖의 대사는 기존 실습 문장을 사용한다.
    }
    static Rect MiniSlot(int index,int count) => new Rect(948-count*42+84*index,541,79,58); // 여섯 장이 전장 아래 한 줄에 들어가도록 중앙에 맞춘다.
    void LessonHand(Match duel) // 전투에서 실제로 사용하는 카드를 연습판 아래에 그린다.
    {
        var held=duel.Hand.Held;var e=Event.current; // 현재 손패와 마우스 입력을 읽는다.
        if(draft!=null)lessonDrag=-1; // 일시정지를 열 때 드래그를 취소한다.
        for(int i=0;i<held.Count;i++) // 사용한 카드가 빠진 순서대로 남은 카드만 그린다.
        {
            var slot=MiniSlot(i,held.Count);bool goal=school.CanDrag && held[i].Art==school.RequiredArt; // 지시한 소환수만 금색으로 강조한다.
            if(goal)Fill(new Rect(slot.x-2,slot.y-2,slot.width+4,slot.height+4),gold); // 목표 카드의 외곽선을 표시한다.
            Art("Tile/"+(goal?"AllyActive":"Ally"),slot); // 본편의 아군 칸과 동일한 원화를 쓴다.
            Art("Units/"+held[i].Art,new Rect(slot.x+1,slot.y+3,58,51),ScaleMode.ScaleToFit); // 손패 원화 방향을 유지한다.
            Label(new Rect(slot.x+55,slot.y+5,21,40),held[i].Cost.ToString(),17); // 카드 오른쪽에 마나 비용을 표시한다.
        }
        if(lessonDrag>=0 && lessonDrag<held.Count)Creature(held[lessonDrag],false,new Rect(e.mousePosition.x-34,e.mousePosition.y-34,68,68)); // 마우스를 따라 이동하는 소환수를 그린다.
        if(draft==null && TryLessonPointer(e.type,e.mousePosition,e.button))e.Use(); // 설정창 아래에서는 카드 조작을 차단한다.
    }
    bool TryLessonPointer(EventType type,Vector2 point,int button) // 화면과 자동 검수에 동일한 좌표 판정을 적용한다.
    {
        if(draft!=null || button!=0 || type!=EventType.MouseDown && type!=EventType.MouseUp)return false; // 왼쪽 버튼의 누름과 놓기만 처리한다.
        var held=school.BoardView.Hand.Held;var target=PracticeCell(school.Target); // 현재 단계가 요구하는 손패와 목표 칸을 가져온다.
        if(type==EventType.MouseDown) // 카드 선택과 배치 취소를 분리한다.
        {
            if(school.WaitingUndo && target.Contains(point) && school.Refund(school.Target)){lessonHint="";Cue("02");return true;} // 올바른 칸의 소환수를 눌렀을 때만 취소한다.
            if(!school.CanDrag)return false; // 환급 뒤에는 추가 소환을 막는다.
            for(int i=0;i<held.Count;i++) // 지정된 카드가 아닌 경우 다시 고르도록 안내한다.
            {
                if(!MiniSlot(i,held.Count).Contains(point))continue; // 입력한 카드만 검사한다.
                lessonDrag=held[i].Art==school.RequiredArt?i:-1; // 목표 카드의 손패 위치를 고정한다.
                lessonHint=lessonDrag<0?"금색으로 표시된 카드를 골라 주세요.":"";return true; // 잘못 고른 이유를 바로 보여 준다.
            }
            return false; // 손패 밖의 클릭은 다른 메뉴가 처리한다.
        }
        if(lessonDrag<0)return false; // 드래그하지 않은 마우스 해제는 무시한다.
        int slot=lessonDrag;lessonDrag=-1; // 화면 밖에 놓아도 카드를 계속 들고 있지 않게 한다.
        if(!target.Contains(point) || !school.Drop(slot,school.Target)){lessonHint="빛나는 파란 칸에 놓아 주세요.";Cue("04");return true;} // 잘못된 칸에는 자원을 쓰지 않는다.
        lessonHint="";Cue(school.Step==6?"04":"02"); // 비용 부족과 배치 성공을 다른 소리로 알린다.
        if(school.ReadyForLesson())school.Accept(school.Step,profile); // 단계의 모든 배치를 마쳤을 때만 안내를 넘긴다.
        return true; // 완료된 배치를 다른 버튼이 다시 처리하지 않게 한다.
    }
    bool LessonAction(int step) // 직접 입력하는 단계와 설명 확인 단계를 구별한다.
    {
        var box=new Rect(91,544,472,78); // 기존 실습판 아래의 공통 동작 영역이다.
        if(step==2 || step==5) // 전투의 행동 순서가 보이도록 시간차를 둔다.
        {
            var duel=school.Duel; // 진행 중인 실습 경기만 재생한다.
            if(!duel.Locked) // 실제 턴 종료를 누른 뒤에만 자동으로 움직인다.
            {
                if(Button(box,lessonActions[step],21) && school.ReadyForLesson()){duel.Confirm();lessonDue=Time.time+.4f;Cue("03");} // 배치가 올바르면 전투를 확정한다.
            }
            else // 확정 직후에는 다음 버튼을 조작할 수 없다.
            {
                Art("Control/ListRow",box);Ink(box,duel.Fight.Ended?"턴 결과 확인 중":"자동 전투 진행 중",19); // 행동이 남았는지 안내한다.
                if(draft==null && Event.current.type==EventType.Repaint && Time.time>=lessonDue) // 정지 중이거나 같은 프레임의 중복 호출일 때는 멈춘다.
                {
                    if(duel.Fight.Ended)return true; // 끝난 경기는 기존 수료 처리 경로에서 정산한다.
                    duel.Fight.Act();lessonDue=Time.time+.4f; // 한 번에 한 유닛씩 행동한다.
                    if(duel.Fight.Victim!=null)Cue("05"); // 피해를 준 행동을 소리로 표시한다.
                }
            }
            return false; // 전투가 끝나기 전에는 다음 단계로 이동하지 않는다.
        }
        if(step==1 || step==4 || step==6 || step==7 && !school.Refunded || step==8) // 직접 조작을 안내하는 영역은 버튼으로 건너뛸 수 없다.
        {
            string hint=step==8?"오른쪽 + 칸을 차례로 누르세요":school.WaitingUndo?"플레임폭스를 클릭해 환급받기":Card.Get(school.RequiredArt).Name+"    →    ("+Board.X(school.Target)+", "+Board.Y(school.Target)+")"; // 다음 조작의 대상과 위치를 표시한다.
            Art("Control/ListRow",box);Ink(box,hint,18); // 클릭 버튼과 다른 밝은 색의 안내판을 쓴다.
            if(lessonHint!="")Ink(new Rect(62,624,530,29),lessonHint,15); // 오입력은 실습 진행도를 해치지 않는 한 줄로 알린다.
            return false; // 손패 드래그와 덱 슬롯 입력만 진행도를 바꾼다.
        }
        return Button(box,lessonActions[step],21); // 설명과 학습 기록만 일반 버튼을 사용한다.
    }
    void AddLessonSlot(Rect slot,int index) // 순서가 맞는 덱 칸만 선택할 수 있도록 표시한다.
    {
        if(index!=school.Samples){Art("Frame/Panel",slot);Ink(slot,"+",35);return;} // 아직 채울 수 없는 슬롯을 표시한다.
        if(Button(slot,"+",35) && school.AddSample(index) && school.Samples==4)school.Accept(8,profile); // 네 장의 실제 시너지가 확인되어야 다음 설명으로 넘어간다.
    }
}
