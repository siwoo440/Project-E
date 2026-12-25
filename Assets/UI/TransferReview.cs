using System.Collections; // 게임이 그려진 프레임을 순서대로 읽는다.
using System.IO; // 촬영본을 실행 파일 아래 검수 폴더에만 둔다.
using UnityEngine; // 실제 게임과 동일한 입력, 카드, 화면을 사용한다.
public sealed partial class Arena // 게임 저장 파일을 건드리지 않고 이동 중의 장면을 재현한다.
{
    void SampleTransfer(string key) // 서로 다른 카드 이동을 결정된 시점에 확인한다.
    {
        reviewFlight=true;selectedStage=1;OpenGame(); // 실습 덱을 일반 경기와 같은 방식으로 연다.
        if(!InFlight || movingHand.Held.Count!=6 || VisibleDrawCount!=19)throw new System.Exception("첫 손패 출발 오류"); // 출발한 한 장만 제외한다.
        if(key=="DealMotion" || key=="FlightClip"){AdvanceFlight(key=="DealMotion"?.69f:0);return;} // 배분 중의 그림과 연속 촬영을 구분한다.
        AdvanceFlight(2); // 첫 손패 여섯 장을 모두 받는다.
        if(VisibleDrawCount!=14 || InFlight)throw new System.Exception("첫 손패 착지 오류"); // 잔량이 제자리로 돌아왔는지 검사한다.
        var point=CardSlot(0,6).center;var first=game.Hand.Held[0]; // 같은 칸을 마우스와 키보드로 검수한다.
        bool keyboard=key=="DrawMotion"; // 뽑기 예시는 삭제 키로 먼저 빈자리를 만든다.
        Handle(keyboard?EventType.KeyDown:EventType.MouseDown,point,1,keyboard?KeyCode.Delete:KeyCode.None); // 실제 입력 처리기를 거친다.
        if(!InFlight || leavingCard!=first || VisibleGraveCount!=0 || movingHand.Grave.Count!=1 || movingHand.Held.Count!=5)throw new System.Exception("버리기 출발 오류"); // 중복 복사와 조기 무덤 표시를 검사한다.
        if(key=="DiscardMotion"){AdvanceFlight(FlightTime*.71f);return;} // 뒤집힌 카드가 무덤으로 향하는 순간이다.
        if(key=="FlightCheck") // 연타, 일시정지, 예약 처리와 첫 교환을 함께 확인한다.
        {
            AdvanceFlight(.12f);Settings(true);AdvanceFlight(1);Settings(false); // 일시정지한 동안에는 위치가 바뀌지 않는다.
            if(!InFlight || Mathf.Abs(flightAge-.12f)>.001f)throw new System.Exception("일시정지 위치 변경"); // 복귀한 프레임에서 이어지는지 검사한다.
            if(Handle(EventType.MouseDown,CardSlot(1,5).center,1,KeyCode.None))throw new System.Exception("이동 중 중복 입력"); // 뒤에 있는 카드를 다시 버릴 수 없어야 한다.
            ConfirmTurn();ConfirmTurn(); // 착지 전에 연속으로 확정해도 턴은 한 번만 전환한다.
            if(game.Locked || !endAfterFlight)throw new System.Exception("조기 턴 종료"); // 착지 전에는 자동 진행을 막는다.
            AdvanceFlight(1);var fight=game.Fight;AdvanceFlight(1); // 예약 처리가 다음 프레임에 반복되지 않아야 한다.
            if(fight==null || game.Fight!=fight || !game.Locked || VisibleGraveCount!=1)throw new System.Exception("예약 종료 중복"); // 전투 한 건과 버린 한 장만 남긴다.
            selectedStage=2;game=Match.Create(profile,2,true,3636);picks.Add(1);FinishExchange(true); // 일반전의 실제 선택 교환도 확인한다.
            if(!InFlight || flightSlot!=0 || game.Hand.Held.Count!=6)throw new System.Exception("교환 후 배분 오류"); // 교환 완료 전의 그림은 남기지 않는다.
            AdvanceFlight(2);StartFlight(game.Hand.Held.Count); // 여섯 장이면 없는 드로우를 그리지 않는다.
            if(InFlight)throw new System.Exception("빈 드로우 연출"); // 실제로 늘어난 수량만 처리한다.
            Debug.Log("Transfer checks OK pause queued confirm exchange full hand");return; // 무결성 검사를 통과한 경우에만 알린다.
        }
        AdvanceFlight(1); // 무덤으로 보낸 카드의 착지를 기다린다.
        if(VisibleGraveCount!=1 || InFlight)throw new System.Exception("무덤 수량 오류"); // 표시와 실제 판정이 다시 일치한다.
        ReviewNextDraw();AdvanceFlight(FlightTime*.69f); // 새 카드가 앞면을 보이는 구간을 확인한다.
    }
    void ReviewNextDraw() // 전투와 정산을 정상 처리해 새 손패를 받는다.
    {
        game.Confirm();while(game.Fight.Act()){}game.Settle(); // 중간 행동만 생략하고 판정은 그대로 적용한다.
        int before=game.Hand.Held.Count;var drawn=game.Hand.DrawPile[0]; // 맨 위의 카드와 남은 슬롯 수를 기록한다.
        NextWithDraw(); // 다음 턴 버튼과 같은 처리 경로를 확인한다.
        if(!InFlight || flightSlot!=before || game.Hand.Held[before]!=drawn || game.Turn!=2)throw new System.Exception("다음 턴 보충 오류"); // 새 카드만 오른쪽 빈자리에 붙인다.
        Debug.Log("Transfer draw OK turn 2 held "+game.Hand.Held.Count+" draw "+VisibleDrawCount+" grave "+VisibleGraveCount); // 화면과 실제 수량을 대조한다.
    }
    IEnumerator TransferFrames(string dir) // 게임의 실제 렌더링 결과를 초당 30장 기준으로 남긴다.
    {
        var target=Path.Combine(dir,"HandFlights");Directory.CreateDirectory(target); // 실행본 안에서 검수용 프레임만 별도 관리한다.
        var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false); // 같은 버퍼를 재사용한다.
        for(int i=0;i<132;i++) // 첫 손패, 버리기, 다음 턴 드로우를 시간 순서대로 본다.
        {
            if(i==54)Handle(EventType.MouseDown,CardSlot(0,6).center,1,KeyCode.None); // 첫 카드를 오른쪽 무덤으로 보낸다.
            else if(i==91)ReviewNextDraw(); // 일반 전투 진행 부분을 건너뛰고 다음 턴 보충을 확인한다.
            else if(i>0)AdvanceFlight(1f/30); // 느린 파일 저장이 동작 속도에 영향을 주지 않게 한다.
            yield return new WaitForEndOfFrame(); // 실제로 출력된 프레임만 기록한다.
            frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);frame.Apply(); // 게임 화면 외의 창과 바탕화면은 읽지 않는다.
            File.WriteAllBytes(Path.Combine(target,i.ToString("D3")+".png"),frame.EncodeToPNG()); // 원래 해상도와 순서를 유지한다.
        }
        Destroy(frame); // 검수용 텍스처를 반환한다.
        Debug.Log("Hand movie OK 132 frames"); // 연속 촬영을 마친 경우에만 알린다.
    }
}
