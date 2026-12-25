using System.Collections; // 녹화 중 한 프레임씩 실제 화면 출력을 기다린다.
using System.IO; // 검수 폴더에만 화면을 저장한다.
using UnityEngine; // 플레이어의 전투 시계와 렌더링 프레임을 확인한다.
public sealed partial class Arena // 별도 검수 실행에서만 실전과 같은 피해 처리를 사용한다.
{
    void PrepareFall(bool enemy) // 연습전에서 아군 또는 적의 사망 직전까지 진행한다.
    {
        selectedStage=1;OpenGame(); // 실제 시작 손패와 첫 번째 상대를 불러온다.
        if(!game.Place(0,9))throw new System.Exception("플레임폭스 검수 배치 실패"); // 아군 한 기를 가운데로 보낸다.
        if(enemy && (!game.Place(1,8) || !game.Place(1,16) || !game.Place(2,2)))throw new System.Exception("상대 퇴장 검수 배치 실패"); // 승리 가능한 연습 배치를 만든다.
        ConfirmTurn(); // 일반 전투와 같은 확정 경로를 사용한다.
        due=Time.time+120; // 검수 화면의 시간을 임의로 넘기지 않는다.
        for(int i=0;i<32 && !game.Fight.Ended;i++) // 실제 전투 기록에서 원하는 순간을 찾는다.
        {
            journal.Effects.Clear();trace.Visible.Clear(); // 건너뛴 행동의 시각 효과만 걷어낸다.
            if(!enemy && i==3) // 첫 세 행동 후 다음 타격이 결정타다.
            {
                reviewFight=game.Fight;reviewTime=due+1; // 전투 직전의 화면에서 이동을 마친다.
                return; // 결정타는 선택한 프레임에 적용한다.
            }
            ResolveBeat(); // 일반 전투의 체력과 퇴장 관찰을 실행한다.
            if(enemy && defeats.Latest.Exists(f=>f.Enemy)) // 상대만 쓰러지는 장면을 검수한다.
            {
                reviewFight=game.Fight;reviewTime=Time.time+.27f; // 붉은 구체의 중심이 밝아진 순간이다.
                if(VisibleGraveCount!=0 || defeats.Arrivals!=0)throw new System.Exception("적이 아군 무덤에 포함됨"); // 상대 카드는 획득할 수 없다.
                Debug.Log("Enemy soul OK grave 0");return; // 진영 분리 검증을 남긴다.
            }
        }
        throw new System.Exception("사망 검수 장면에 도달하지 못함"); // 전투 규칙이 달라졌다면 실제 결과를 점검한다.
    }
    float ResolveFall() // 네 번째 행동으로 아군 플레임폭스의 체력을 소진시킨다.
    {
        reviewTime=Time.time;ResolveBeat();due=reviewTime+.42f; // 실제 공격 애니메이션 길이를 맞춘다.
        if(!game.Fight.Ended || !Returning || souls.Count!=1 || souls[0].Fall.Cell!=10 || souls[0].Fall.Card.Art!="N-01" || VisibleGraveCount!=0)throw new System.Exception("사망 직후 위치 또는 수량 오류"); // 이동 뒤의 칸과 원본을 검사한다.
        return reviewTime; // 타격 시각을 기준으로 연출을 재현한다.
    }
    void ReviewFall(string key) // 요청한 화면에서만 전투 시각을 고정한다.
    {
        prefs.English=key.EndsWith("EN",System.StringComparison.Ordinal); // 같은 전투를 다른 언어로 대조한다.
        bool enemy=key=="EnemySoul";PrepareFall(enemy); // 적의 사망은 아군 무덤 수량을 올리지 않는다.
        if(enemy || key=="SoulClip")return; // 연속 검수에서는 결정타를 나중에 처리한다.
        float start=ResolveFall(); // 사망과 입장 처리를 한 번만 수행한다.
        reviewTime=start+(key.StartsWith("SoulOrb")?.275f:key.StartsWith("SoulFront")?.555f:key.StartsWith("SoulBack")?.98f:1.21f); // 구체와 앞면 및 뒷면과 착지 시점을 선택한다.
        if(VisibleGraveCount!=(reviewTime-start<SoulLand?0:1) || !Returning || game.Scored)throw new System.Exception("묘지 표시 시점 오류"); // 결과 창은 착지 효과가 끝난 뒤에 열린다.
        if(key=="SoulCheck") // 시각 검수와 별도로 턴 정산과 일시정지를 확인한다.
        {
            reviewTime=start+.66f;Settings(true); // 비행 중에 일시정지한다.
            if(Time.timeScale!=0 || !Returning || VisibleGraveCount!=0)throw new System.Exception("사망 연출 일시정지 실패"); // 창 안에서 카드가 사라지지 않는다.
            Settings(false);reviewTime=start+SoulLand-.01f; // 도착 직전의 수량을 확인한다.
            if(VisibleGraveCount!=0 || game.Hand.Grave.Count!=0)throw new System.Exception("조기 무덤 증가"); // 무덤 원본은 턴 정산 때만 바뀐다.
            reviewTime=start+SoulLand+.01f; // 착지한 첫 프레임의 장수를 확인한다.
            if(VisibleGraveCount!=1 || game.Hand.Grave.Count!=0)throw new System.Exception("도착 수량 불일치"); // 다음 턴에 들어갈 카드가 먼저 보인다.
            reviewTime=start+2;ExpireSouls(); // 여운을 정리하고 다음 턴으로 넘어간다.
            if(Returning || VisibleGraveCount!=1)throw new System.Exception("사망 표시 누락"); // 잔광을 없애도 수량은 유지한다.
            ResolveBeat(true);NextWithDraw(); // 원래 정산과 카드 보충 경로를 실행한다.
            if(game.Turn!=2 || VisibleGraveCount!=1 || game.Hand.Grave.Count!=1 || game.Hand.Grave[0].Art!="N-01" || game.Hand.Held.Count+game.Hand.DrawPile.Count+VisibleGraveCount!=20)throw new System.Exception("사망 후 중복 정산"); // 실제 원본 스무 장을 대조한다.
            Debug.Log("Soul checks OK pause 0 landing 1 next 1 total 20"); // 재생 이후의 수량을 남긴다.
        }
    }
    IEnumerator LiveFall() // 검수용 시각을 고정하지 않고 실제 게임 속도의 퇴장을 검사한다.
    {
        selectedStage=1;OpenGame(); // 기본 속도의 연습전을 준비한다.
        if(!game.Place(0,9))throw new System.Exception("실시간 퇴장 배치 오류"); // 플레임폭스를 가운데로 보낸다.
        ConfirmTurn();float deadline=Time.realtimeSinceStartup+18; // 실제 플레이처럼 자동 전투로 진행한다.
        while(!Returning && Time.realtimeSinceStartup<deadline)yield return null; // 첫 사망을 기다린다.
        if(!Returning || VisibleGraveCount!=0 || game.Scored)throw new System.Exception("전투 중 사망 감지 오류"); // 결과 화면이 먼저 표시되지 않아야 한다.
        Settings(true);yield return null; // 설정 창에서 전투를 일시정지한다.
        float frozen=BattleClock;yield return new WaitForSecondsRealtime(.28f); // 실제 시간이 흘러도 같은 위치인지 확인한다.
        if(BattleClock!=frozen || !Returning || game.Scored)throw new System.Exception("일시정지 중 사망 시계 진행"); // 화면 재생이 함께 멈춰야 한다.
        SelectSpeed(2);Settings(false,true); // 사용자 설정을 덮어쓰지 않고 검수 세션에서만 두 배로 재개한다.
        if(Time.timeScale!=2)throw new System.Exception("전투 재개 배속 오류"); // 실제 시간 배율을 검사한다.
        while(!game.Scored && Time.realtimeSinceStartup<deadline) // 마지막 퇴장 후 자동 정산을 기다린다.
        {
            if(Returning && VisibleGraveCount!=(BattleClock-souls[0].Start<SoulLand?0:1))throw new System.Exception("실시간 무덤 수량 오류"); // 화면이 그려지는 시각에 맞춰 장수를 비교한다.
            yield return null; // 다음 렌더링에서 상태를 다시 읽는다.
        }
        if(Returning || !game.Scored || VisibleGraveCount!=1)throw new System.Exception("결과 또는 착지 오류"); // 뒤집힌 카드가 도착한 뒤에만 결과가 보인다.
        Debug.Log("Live soul OK pause resume 2x grave 1"); // 실제 재생 검사 결과를 기록한다.
    }
    IEnumerator SoulFrames(string dir) // 사망 직전부터 턴 결과까지 초당 서른 장을 저장한다.
    {
        var target=Path.Combine(dir,"SoulFrames");Directory.CreateDirectory(target); // 손패 녹화와 폴더를 분리한다.
        var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false); // 플레이어 화면 크기의 버퍼를 재사용한다.
        float start=0; // 결정타가 적용된 시각을 보관한다.
        for(int i=0;i<78;i++) // 준비 장면과 착지 후의 숫자까지 포함한다.
        {
            if(i==16)start=ResolveFall(); // 원래 전투의 결정타를 처리한다.
            if(i>=16)reviewTime=start+(i-16)/30f; // 컴퓨터의 저장 속도와 무관하게 시각을 고정한다.
            yield return new WaitForEndOfFrame(); // 전투와 효과가 모두 그려진 순간을 기다린다.
            if(i>=16 && (VisibleGraveCount!=(i<51?0:1) || i<57 && game.Scored))throw new System.Exception("연속 검수 수량 또는 결과 오류 "+i); // 실제 장면에서 표시 시점을 비교한다.
            frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);frame.Apply(); // 다른 창을 제외한 렌더 결과를 읽는다.
            File.WriteAllBytes(Path.Combine(target,i.ToString("D3")+".png"),frame.EncodeToPNG()); // 재생 순서를 보존한다.
        }
        Destroy(frame); // 캡처 버퍼를 반납한다.
        if(!game.Scored || Returning || VisibleGraveCount!=1)throw new System.Exception("사망 후 결과 창이 열리지 않음"); // 연출 종료 후 턴 결과를 확인한다.
        Debug.Log("Soul movie OK 78 frames"); // 완성된 영상 원본 수를 확인한다.
    }
}
