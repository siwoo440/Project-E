using UnityEngine; // 전장 좌표와 게임 시간으로 카드의 이동을 그린다.
public sealed partial class Arena // 패의 판정은 한 번만 수행하고 화면에서 이동 과정을 보여 준다.
{
    const float FlightTime=.52f,DealGap=.115f; // 한 장의 비행 시간과 첫 손패를 나누는 간격이다.
    Hand movingHand; // 다른 경기의 연출이 새 판에 이어지지 않도록 현재 패를 기억한다.
    Card leavingCard; // 무덤으로 가는 카드 한 장은 손패에서 사라진 뒤에도 앞면을 유지한다.
    int flightSlot; // 첫 드로우 위치 또는 버리기 전의 손패 위치를 기록한다.
    float flightAge; // 일시정지 중에는 경과 시간을 늘리지 않는다.
    bool endAfterFlight; // 이동 도중 누른 턴 종료는 착지 직후 한 번만 실행한다.
    bool reviewFlight; // 검수 중에는 요청한 시점의 실제 전투 화면을 정지해 촬영한다.
    bool InFlight=>movingHand!=null && game!=null && movingHand==game.Hand && !game.Locked; // 유효한 배치 단계에서만 이동한다.
    float FlightEnd=>FlightTime+(leavingCard==null?(movingHand.Held.Count-flightSlot-1)*DealGap:0f); // 첫 손패는 마지막 장까지 기다린다.
    int VisibleDrawCount // 아직 더미에서 출발하지 않은 카드는 덱 잔량에 포함한다.
    {
        get // 표시할 수량만 계산하고 실제 뽑을 더미는 그대로 둔다.
        {
            int waiting=InFlight && leavingCard==null?Mathf.Max(0,movingHand.Held.Count-flightSlot-1-Mathf.FloorToInt(flightAge/DealGap)):0; // 출발할 때마다 표시 수량을 하나씩 줄인다.
            return game.Hand.DrawPile.Count+waiting; // 상단과 하단에 동일한 수치를 준다.
        }
    }
    int VisibleGraveCount=>game.Hand.Grave.Count+GraveArrivals-(InFlight && leavingCard!=null?1:0); // 버린 카드가 더미에 닿은 후에 수량을 늘린다.
    void ClearFlight() // 완료나 재시작 시 이전 카드와 예약 입력을 잊는다.
    {
        movingHand=null;leavingCard=null;endAfterFlight=false;flightAge=0; // 손패 자체를 다시 바꾸지 않는다.
    }
    void StartFlight(int slot,Card discarded=null) // 실제 이동에 성공한 뒤 표시할 방향을 정한다.
    {
        ClearFlight(); // 기존 화면의 남은 이동을 정리한다.
        if(capturing && !reviewFlight)return; // 기존 정지 화면 검수는 이동이 끝난 상태로 촬영한다.
        if(discarded==null && slot>=game.Hand.Held.Count)return; // 손패가 가득 찼거나 뽑을 카드가 없으면 연출하지 않는다.
        movingHand=game.Hand;leavingCard=discarded;flightSlot=slot; // 같은 종류의 카드가 여럿이어도 위치를 기준으로 움직인다.
        drag=-1;inspectKey=""; // 이동 중에 이전 카드의 상세 설명이 나타나지 않게 한다.
    }
    void AdvanceFlight(float delta) // 한 프레임마다 한 번만 이동을 갱신한다.
    {
        if(movingHand==null)return; // 정지 화면에서는 아무 작업도 하지 않는다.
        if(!InFlight || screen!="Battle"){ClearFlight();return;} // 경기 이탈이나 재시작 시 예약을 취소한다.
        if(draft!=null)return; // 일시정지 상태의 위치와 뒤집힌 각도를 유지한다.
        flightAge+=delta; // 게임 속도 설정을 반영한 경과 시간을 누적한다.
        if(flightAge<FlightEnd)return; // 아직 이동하는 카드가 있으면 자리를 유지한다.
        bool confirm=endAfterFlight;ClearFlight(); // 예약을 먼저 지워 중복 확정을 막는다.
        if(confirm)ConfirmTurn(); // 착지 직후 대기하던 턴 종료를 실행한다.
    }
    void NextWithDraw() // 턴 정산과 다음 손패 갱신을 한곳에서 관찰한다.
    {
        int count=game.Hand.Held.Count; // 남은 패의 수를 먼저 확인한다.
        game.Next(); // 전장 카드를 회수하고 실제 규칙에 따라 한 장 뽑는다.
        if(game.Hand.Held.Count>count)StartFlight(count); // 새 카드만 뽑을 더미에서 출발시킨다.
    }
    static Rect BlendSlot(Rect a,Rect b,float t) // 두 위치와 크기를 동일한 비율로 이어 준다.
    {
        return new Rect(Vector2.Lerp(a.position,b.position,t),Vector2.Lerp(a.size,b.size,t)); // 중간에 한쪽 모서리만 튀지 않도록 한다.
    }
    void PaintHand() // 이동 중인 카드를 정지한 손패와 중복해서 그리지 않는다.
    {
        var held=game.Hand.Held;bool flying=InFlight; // 이번 프레임에 표시할 손패를 읽는다.
        bool discard=flying && leavingCard!=null; // 손패에 남은 카드의 이동 방향을 구한다.
        float slide=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.10f,.84f,flightAge/FlightTime)); // 카드가 들어 올려진 뒤 빈칸을 천천히 정리한다.
        for(int i=0;i<held.Count;i++) // 기존 카드와 이미 도착한 카드를 먼저 그린다.
        {
            var slot=CardSlot(i,held.Count); // 이동을 마친 뒤의 손패 위치다.
            if(discard)slot=BlendSlot(CardSlot(i<flightSlot?i:i+1,held.Count+1),slot,slide); // 버린 슬롯 양쪽을 안쪽으로 모은다.
            else if(flying && i<flightSlot)slot=BlendSlot(CardSlot(i,flightSlot),slot,slide); // 새로 뽑는 카드의 공간을 오른쪽에 만든다.
            else if(flying && flightAge<(i-flightSlot)*DealGap+FlightTime)continue; // 대기 중인 카드와 공중의 카드는 여기서 제외한다.
            bool active=!flying && !game.Locked && (drag==i || slot.Contains(Event.current.mousePosition)); // 도착한 카드에만 선택 테두리를 허용한다.
            Face(slot,held[i],active,!game.Locked && game.Mp<held[i].Cost); // 기존 비용과 강화 테두리를 유지한다.
        }
    }
    void PaintFlight() // 전장의 유닛과 손패 위로 이동하는 카드만 덧그린다.
    {
        if(!InFlight || Event.current.type!=EventType.Repaint)return; // 그리기 외의 입력 이벤트에서는 중복 실행하지 않는다.
        int count=movingHand.Held.Count; // 실제로 남은 장수를 읽는다.
        if(leavingCard!=null) // 버릴 때는 원래 카드 자리에서 오른쪽 무덤으로 향한다.
        {
            MovingFace(leavingCard,CardSlot(flightSlot,count+1),PileRect(true),flightAge/FlightTime,true); // 앞면에서 뒷면으로 뒤집는다.
            return; // 버리는 카드와 드로우를 동시에 그리지 않는다.
        }
        for(int i=flightSlot;i<count;i++) // 첫 손패는 시간차를 두고 차례로 뽑는다.
        {
            float t=(flightAge-(i-flightSlot)*DealGap)/FlightTime; // 각 카드가 출발한 시점을 기준으로 시간을 계산한다.
            if(t>=0 && t<1)MovingFace(movingHand.Held[i],PileRect(false),CardSlot(i,count),t,false); // 왼쪽 뒷면이 도착할 때 앞면으로 바뀐다.
        }
    }
    static Vector2 ReturnCenter(Rect from,Rect to,float t) // 빛과 카드가 같은 곡선을 따라가게 한다.
    {
        var center=Vector2.Lerp(from.center,to.center,Mathf.SmoothStep(0,1,t)); // 출발과 도착에서 이동 속도를 줄인다.
        float arc=Mathf.Min(104,from.center.y-85); // 맨 윗줄의 카드는 화면 위로 잘리지 않게 한다.
        return center-Vector2.up*(arc*Mathf.Sin(Mathf.PI*t)); // 앞면이 살짝 떠올랐다가 더미에 내려앉는다.
    }
    void MovingFace(Card card,Rect from,Rect to,float t,bool discard,bool returning=false) // 하나의 카드가 영점에 가까운 두께를 지나 회전한다.
    {
        float travel=Mathf.SmoothStep(0,1,t),lift=Mathf.Sin(Mathf.PI*t); // 이륙과 착지의 수평 속도를 부드럽게 낮춘다.
        var pose=BlendSlot(from,to,travel); // 손패와 더미의 서로 다른 크기를 연결한다.
        float arc=75f+Mathf.Abs(to.center.x-from.center.x)*.065f; // 멀리 갈수록 조금 더 높은 곡선을 그린다.
        Vector2 center=pose.center-Vector2.up*(lift*arc); // 양쪽 끝에서는 반드시 원래 중심에 도착한다.
        if(returning) // 소환수가 쓰러진 칸에서 무덤으로 이어지는 빛의 꼬리를 그린다.
        {
            center=ReturnCenter(from,to,t); // 위쪽 칸에서는 더 낮은 궤적을 쓴다.
            for(int i=11;i>0;i--) // 먼저 흐린 꼬리를 그린 뒤 그 위에 카드를 얹는다.
            {
                var point=ReturnCenter(from,to,Mathf.Max(0,t-i*.016f)); // 방금 통과한 경로를 찾는다.
                float power=(1-i/12f)*lift; // 착지 직전에는 빛을 약하게 한다.
                Glow(point,26+i*3,26+i*3,spiritBlue,power); // 카드 뒤에 빛이 남는다.
                if(i%2==0)Glint(point+Vector2.up*(23*Mathf.Sin(t*24+i)),28,Mathf.Sqrt(Mathf.Max(0,power))); // 궤적에 작은 금빛 입자를 흩뿌린다.
            }
            Glow(center,156,197,spiritGold,lift*.8f); // 떠오를 때 카드 가장자리를 비춘다.
        }
        float yaw=Mathf.PI*Mathf.SmoothStep(0,1,Mathf.InverseLerp(returning?.28f:.09f,.91f,t)); // 앞뒷면을 수직축으로 반 바퀴 돌린다.
        float cosine=Mathf.Cos(yaw),width=Mathf.Abs(cosine); // 옆면이 보일 때는 투영 폭을 줄인다.
        bool back=discard?cosine<0:cosine>=0; // 회전 중간에 그림을 바꿔 글자와 그림의 좌우 반전을 막는다.
        float roll=(discard?1:-1)*lift*(11f-16f*travel); // 손목으로 살짝 비틀었다가 수평으로 놓는 기울기다.
        float scale=1+.12f*lift; // 카드를 들어 올릴 때 가까워지는 느낌을 준다.
        if(returning)scale*=Mathf.SmoothStep(.08f,1,Mathf.Clamp01(t/.205f)); // 구체 안에서 작은 카드가 펼쳐진다.
        var original=GUI.matrix;var tint=GUI.color; // 해상도별 확대와 다른 UI의 색을 보존한다.
        GUI.matrix=original*Matrix4x4.TRS(center,Quaternion.Euler(0,0,roll),new Vector3(pose.width*scale/124,pose.height*scale/182,1)); // 손패 크기의 로컬 좌표에서 그린다.
        var plane=GUI.matrix;float half=Mathf.Max(1.7f,62*width); // 옆면에도 금빛 두께가 남는다.
        RoundBand(new Rect(-half+3, -87+lift*13,half*2,182),new Color(.01f,.03f,.11f,.32f*lift),6); // 높이에 따라 그림자가 아래로 떨어진다.
        var cardBox=new Rect(-62,-91,124,182); // 앞면과 뒷면이 같은 중심축에서 돈다.
        if(width>.055f) // 얇은 모서리에서는 글자 렌더링을 생략한다.
        {
            GUI.matrix=plane*Matrix4x4.Scale(new Vector3(width,1,1)); // 카드 내부의 숫자와 장식도 함께 회전시킨다.
            if(back)DrawCardBack(cardBox);else Face(cardBox,card,false,!returning && game.Mp<card.Cost); // 착지한 손패와 동일한 그림을 사용한다.
            RoundBand(cardBox,new Color(.04f,.07f,.15f,.42f*(1-width)),7); // 회전하면서 비스듬해진 면의 밝기를 낮춘다.
        }
        GUI.matrix=plane; // 얇은 카드 가장자리에는 앞면의 축소 비율을 적용하지 않는다.
        float rim=1-width;float edge=width>.055f?(back?half-2:-half):-1.7f; // 회전 방향에 따라 빛이 닿는 가장자리를 옮긴다.
        RoundBand(new Rect(edge,-89,3.4f,178),new Color(1,.82f,.39f,rim),1.6f); // 정면이 사라진 순간에도 금색 옆면을 이어 준다.
        RoundBand(new Rect(edge+.6f,-58,1.6f,116),new Color(1,.99f,.89f,rim),.8f); // 옆면의 중심에는 밝은 반사광을 얹는다.
        GUI.matrix=original;GUI.color=tint; // 뒤에 그려지는 턴 버튼과 설정창의 좌표를 복원한다.
    }
}
