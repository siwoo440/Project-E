using UnityEngine; // 실제 실습 카드와 칸의 좌표로 입력을 검증한다.
public sealed partial class Arena // 개인 저장과 분리한 임시 실습을 진행한다.
{
    void CheckLessonDrop(int slot,int cell) // 손패 누르기부터 마우스 놓기까지 실제 입력 함수를 호출한다.
    {
        var source=MiniSlot(slot,school.BoardView.Hand.Held.Count).center; // 현재 손패 수에 맞춰 카드 가운데를 지정한다.
        TryLessonPointer(EventType.MouseDown,source,0); // 클릭한 카드가 선택되는지 확인한다.
        TryLessonPointer(EventType.MouseUp,PracticeCell(cell).center,0); // 전장에 놓을 때도 실습과 같은 좌표를 사용한다.
    }
    void CheckLessonCase(string key) // 실습 단계마다 거부해야 할 입력과 정상 입력을 같이 검사한다.
    {
        Enroll();string deck=string.Join(",",profile.Deck); // 새 학습을 열고 실사용 덱이 유지되는지 확인한다.
        if(!school.Accept(0,profile) || school.Accept(1,profile))throw new System.InvalidOperationException("배치 건너뛰기 오류"); // 설명만 누르고 배치 단계를 벗어나서는 안 된다.
        CheckLessonDrop(1,Board.Cell(3,2));CheckLessonDrop(0,Board.Cell(4,2)); // 틀린 카드와 중립 칸을 순서대로 시도한다.
        if(school.Duel.Mp!=5 || school.Duel.Hand.Held.Count!=6 || school.Placed!=0)throw new System.InvalidOperationException("잘못된 배치 차감"); // 오입력에 자원을 쓰면 안 된다.
        CheckLessonDrop(0,Board.Cell(3,2)); // 플레임폭스만 먼저 소환한다.
        if(school.Step!=1 || school.Duel.Mp!=3 || school.Accept(1,profile))throw new System.InvalidOperationException("두 번째 소환 생략"); // 두 기가 있어야 첫 턴을 끝낼 수 있다.
        if(key=="LearnPair")return; // 아쿠아슬라임이 표시된 두 번째 배치 안내를 남긴다.
        CheckLessonDrop(1,Board.Cell(2,3)); // 플레임폭스를 쓴 뒤의 손패에서 아쿠아슬라임을 선택한다.
        if(school.Step!=2 || school.Placed!=2 || school.Duel.Mp!=2 || !school.Accept(2,profile) || !school.Accept(3,profile))throw new System.InvalidOperationException("1턴 정산 실패"); // 실제 소환 비용과 첫 턴의 전투를 확인한다.
        CheckLessonDrop(0,Board.Cell(3,3)); // 남겨 둔 탄야로 적을 한 칸 밀어낸다.
        if(school.Step!=5 || !school.Accept(5,profile) || school.Accept(6,profile))throw new System.InvalidOperationException("밀기와 마나 실습 실패"); // 밀기 완료 후 바로 다음 단원으로 건너뛰는 입력을 막는다.
        CheckLessonDrop(1,Board.Cell(3,3)); // 비용 8 카드는 거부되고 현재 마나가 유지되어야 한다.
        if(school.Step!=7 || school.BoardView.Mp!=5 || school.BoardView.Hand.Held.Count!=6)throw new System.InvalidOperationException("비용 초과 처리 오류"); // 실패 시 카드를 사라지게 하지 않는다.
        CheckLessonDrop(0,Board.Cell(3,3)); // 비용 2 카드를 시험 배치한다.
        if(!school.WaitingUndo || school.BoardView.Mp!=3 || school.Accept(7,profile))throw new System.InvalidOperationException("환급 건너뛰기"); // 취소 전까지 환급 처리를 막는다.
        if(key=="LearnRefund")return; // 배치된 아군을 눌러야 하는 단계에서 촬영한다.
        TryLessonPointer(EventType.MouseDown,PracticeCell(Board.Cell(3,3)).center,0); // 전장의 아군을 직접 눌러 마나를 돌려받는다.
        if(key=="LearnUndo" && school.Refunded)return; // 다음 단계로 넘어가기 전에 환급 직후의 대사를 촬영한다.
        if(!school.Refunded || school.BoardView.Mp!=5 || !school.Accept(7,profile) || school.AddSample(3) || !school.AddSample(2) || school.Accept(8,profile))throw new System.InvalidOperationException("환급 또는 덱 표시 오류"); // 세 장에서 두 번째 효과가 열리지 않게 한다.
        if(key=="LearnSynergy")return; // 덱 3장과 남은 1칸을 보여 준다.
        if(!school.AddSample(3) || !school.Accept(8,profile) || profile.Learned || !school.Accept(9,profile) || !profile.Learned || profile.TutorialDone || string.Join(",",profile.Deck)!=deck)throw new System.InvalidOperationException("시너지와 학습 저장 오류"); // 실제 덱을 변경하지 않고 학습과 수료를 구분한다.
        Debug.Log("Lesson actions OK wrong drop pair push cost refund synergy"); // 검수 완료 여부를 로그로 남긴다.
    }
}
