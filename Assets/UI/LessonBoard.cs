using UnityEngine; // 튜토리얼용 전장과 덱 예시를 그린다.
public sealed partial class Arena // 학습 단계의 표시만 맡고 판정은 기존 게임 규칙을 사용한다.
{
    static Rect PracticeCell(int cell) // 실습판의 칸 번호를 화면 위치로 변환한다.
    {
        return new Rect(696+(Board.X(cell)-1)*74,229+(Board.Y(cell)-1)*74,74,74); // 왼쪽 행 번호와 위쪽 열 번호를 위한 여백을 둔다.
    }
    static void PushArrow(Rect cell,Color color,float thickness) // 적이 밀려나기 전 칸에 오른쪽 화살표를 표시한다.
    {
        var p=cell.center;var saved=GUI.matrix; // 셀 중앙 위치와 해상도 배율을 보존한다.
        Fill(new Rect(p.x-21,p.y-thickness*.5f,40,thickness),color); // 화살표의 수평선을 그린다.
        var tip=p+new Vector2(19,0); // 이동한 적을 가리키도록 화살촉을 둔다.
        GUI.matrix=Diagonal(tip); // 화살촉을 위아래 대각선으로 배치한다.
        Fill(new Rect(-20,-thickness*.5f,20+thickness*.5f,thickness),color); // 위쪽 화살촉을 그린다.
        Fill(new Rect(-thickness*.5f,-thickness*.5f,thickness,20+thickness*.5f),color); // 아래쪽 화살촉을 그린다.
        GUI.matrix=saved; // 타일과 다른 조작 화면은 기울이지 않는다.
    }
    static readonly string[] boardHints={ // 사용자가 집중할 위치와 각 단계의 결과를 설명한다.
        "","","두 기 배치 완료   ·   3 MP 사용","첫 번째 턴 정산","","밀어내기     (5, 3)  →  (6, 3)","","배치 취소 완료   ·   2 MP 환급" // 직접 조작을 끝낸 단계의 결과만 표시한다.
    };
    void LessonBoard(int step,Match duel) // 본편과 같은 진영 타일 위에 실습 전투를 보여 준다.
    {
        Art("Frame/Lesson",new Rect(637,82,621,556)); // 설명 패널과 구분된 오른쪽 전장을 배치한다.
        Label(new Rect(736,109,423,61),"연습 전장      TURN "+duel.Turn,23); // 상단에서 현재 턴을 확인한다.
        for(int x=1;x<=Board.Columns;x++)Ink(new Rect(696+(x-1)*74,188,74,39),x.ToString(),17); // 열 번호는 왼쪽에서 오른쪽으로 센다.
        for(int y=1;y<=Board.Rows;y++)Ink(new Rect(665,229+(y-1)*74,32,74),y.ToString(),17); // 행 번호는 위쪽에서 아래쪽으로 센다.
        int focus=school.CanDrag || school.WaitingUndo?school.Target:step==5?Board.Cell(3,3):-1; // 현재 입력을 기다리는 칸과 밀어낸 탄야를 강조한다.
        Fill(new Rect(694,227,522,300),new Color(.74f,.55f,.25f)); // 타일 사이를 금색 테두리로 잇는다.
        for(int cell=0;cell<Board.Count;cell++) // 판정에 쓰는 7열 4행 전체를 그린다.
        {
            string tile=cell==focus?"AllyActive":Board.Home(cell)?"Ally":Board.X(cell)==4?"Neutral":"Enemy"; // 진영과 배치 목표에 맞춰 타일을 고른다.
            Art("Tile/"+tile,PracticeCell(cell)); // 전투 화면과 같은 타일 원화를 재사용한다.
        }
        var units=duel.Locked?duel.Fight.Units:duel.Preview(); // 같은 단계의 전투 예측은 한 번만 계산한다.
        foreach(var unit in units) // 미리보기와 전투가 보여 주는 현재 위치에 유닛을 배치한다.
        {
            var area=PracticeCell(unit.Cell); // 유닛이 있는 칸을 찾는다.
            Creature(unit.Card,unit.Enemy,new Rect(area.x+3,area.y+3,68,68)); // 진영에 따라 서로 마주 보는 방향을 유지한다.
        }
        if(step==5 && !duel.Locked) // 탄야의 밀기 결과에서 이동 방향을 보여 준다.
        {
            var before=PracticeCell(Board.Cell(5,3)); // 원래 적이 있던 위치를 찾는다.
            PushArrow(before,navy,10);PushArrow(before,gold,5); // 붉은 칸 위에서 화살표가 선명하도록 테두리를 더한다.
        }
        if(school.CanDrag || school.WaitingUndo){LessonHand(duel);return;} // 직접 조작 단계에만 여섯 장까지의 실제 손패를 표시한다.
        Art("Control/ListRow",new Rect(685,544,525,50)); // 좌표 안내용 하단 칸을 둔다.
        Ink(new Rect(688,545,519,48),duel.Locked && !duel.Fight.Ended?"자동 전투   ·   "+(duel.Turn==1?"아군 선행":"상대 선행"):boardHints[step],18); // 현재 배치 위치나 결과를 읽을 수 있게 한다.
    }
    void LessonDeck(int count) // 지원 카드 2장과 4장을 나란히 비교할 수 있게 한다.
    {
        Art("Frame/Lesson",new Rect(637,108,621,504)); // 전투판 위치에 별도 덱 예시를 표시한다.
        Label(new Rect(729,132,436,56),"덱 미리보기",24); // 실제 덱과 구분해 예시 화면임을 알린다.
        Art(traitArt[(int)SummonTrait.Support],new Rect(777,212,52,56),ScaleMode.ScaleToFit); // 지원 문장을 표시한다.
        Ink(new Rect(828,212,284,56),"지원   "+count+"장   ·   "+Profile.Level(count)+"단계",21); // 실제 규칙에서 얻은 시너지 단계를 표시한다.
        for(int j=0;j<4;j++) // 4장까지 두 단계의 효과를 비교한다.
        {
            var slot=new Rect(688+132*j,293,121,177); // 네 장의 카드가 한 줄에 놓이게 한다.
            if(j<count)Face(slot,Card.Get(j%2==0?"N-01":"R-08"),false); // 다른 진영에 속한 지원 소환수를 한 장씩 추가한다.
            else AddLessonSlot(slot,j); // 선택할 수 있는 다음 빈자리를 버튼으로 표시한다.
        }
        Ink(new Rect(688,494,520,59),count==3?"한 장을 더 넣어 2단계를 열어 보세요.":count==2?"두 장을 더 넣으면 2단계가 열립니다.":"두 단계 효과를 모두 활성화했습니다.",18); // 다음 목표와 달성 상태를 알려 준다.
    }
}
