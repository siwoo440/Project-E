using UnityEngine; // 전투 시간과 보드 및 카드의 화면 좌표를 사용한다.
using System.Collections.Generic; // 동시에 쓰러지는 소환수의 개별 재생 시점을 기록한다.
public sealed partial class Arena // 전투 판정과 카드의 화면 이동을 분리한다.
{
    const float SoulForm=.39f,SoulTravel=.77f,SoulLand=SoulForm+SoulTravel,SoulFade=.23f; // 응축과 비행 및 착지 후 여운을 전투 시간으로 지정한다.
    struct Soul // 한 장의 카드에 대응하는 퇴장 연출을 나타낸다.
    {
        public DefeatTrace.Fall Fall; // 사망 순간의 소속과 칸 및 원래 카드를 보관한다.
        public float Start; // 한 번에 여러 장을 보낼 때 각 도착 시점을 구분한다.
        public bool Echo; // 합체한 두 장은 같은 자리에서 구체를 하나만 만든다.
    }
    readonly DefeatTrace defeats=new DefeatTrace(); // 원본 카드별 퇴장을 추적한다.
    readonly List<Soul> souls=new List<Soul>(); // 현재 화면에서 이동 중인 카드만 보관한다.
    bool Returning=>game!=null && game.Locked && defeats.Fight==game.Fight && souls.Count!=0; // 다른 턴이나 재시도에 남은 연출은 무시한다.
    int GraveArrivals // 다음 턴에 실제 목록으로 넘어가기 전에 도착한 카드만 더한다.
    {
        get // 전장에 쓰러진 원본과 이동 중인 카드의 차이를 반환한다.
        {
            if(!game.Locked || defeats.Fight!=game.Fight)return 0; // 이미 정산된 카드를 두 번 세지 않는다.
            int count=defeats.Arrivals; // 아군의 원본 카드 수를 읽는다.
            foreach(var spirit in souls)if(!spirit.Fall.Enemy && BattleClock-spirit.Start<SoulLand)count--; // 아직 이동 중인 카드만 제외한다.
            return count; // 적은 아군 무덤에 들어가지 않는다.
        }
    }
    void OpenSouls() // 실제 전투가 확정된 후에만 강제 이동으로 쓰러진 대상을 살핀다.
    {
        souls.Clear();defeats.Open(game);QueueSouls(); // 남은 연출을 비우고 새 전투에 적용한다.
    }
    void QueueSouls() // 한 행동에서 쓰러진 모든 소환수를 처리한다.
    {
        int index=0,previous=-1; // 여러 아군의 착지 시간을 조금씩 나눈다.
        foreach(var fall in defeats.Latest) // 부활로 필드에 남은 소환수는 목록에 없다.
        {
            bool echo=previous==fall.Cell; // 같은 칸에서 나오는 두 번째 재료를 구별한다.
            float delay=fall.Enemy?0:index++*.135f; // 광역 피해도 카드마다 앞뒷면이 보이게 한다.
            souls.Add(new Soul{Fall=fall,Start=BattleClock+delay,Echo=echo}); // 사망 시점의 칸에서 출발한다.
            previous=fall.Cell; // 다음 재료와 같은 칸인지 비교한다.
        }
    }
    void ExpireSouls() // 전투 시계가 멈추면 카드도 제자리에 머문다.
    {
        for(int i=souls.Count-1;i>=0;i--) // 끝난 효과만 역순으로 지운다.
        {
            var spirit=souls[i]; // 처리 중인 카드의 시간을 가져온다.
            if(BattleClock-spirit.Start>=(spirit.Fall.Enemy?.63f:SoulLand+SoulFade))souls.RemoveAt(i); // 도착 뒤 잔광이 사라질 때 정리한다.
        }
    }
    static Vector2 OriginLight(int cell) // 소환수 일러스트의 가운데를 광원으로 쓴다.
    {
        var tile=Tile(cell);return new Vector2(tile.center.x,tile.y+29); // 숫자와 체력 막대의 위쪽에 둔다.
    }
    void PaintSouls() // 타격과 남은 소환수 위에 구체와 카드를 그린다.
    {
        if(!Returning || Event.current.type!=EventType.Repaint)return; // 화면 출력 때만 그린다.
        var grave=PileRect(true); // 손패 오른쪽 무덤 위치를 그대로 참조한다.
        foreach(var spirit in souls) // 개별 퇴장을 병렬로 재생한다.
        {
            var fall=spirit.Fall;float age=BattleClock-spirit.Start; // 배속과 일시정지를 따르는 경과 시간이다.
            if(age<0)continue; // 뒤에 놓일 카드는 잠시 대기한다.
            var origin=OriginLight(fall.Cell); // 마지막 위치는 이동하더라도 바뀌지 않는다.
            float rise=Mathf.SmoothStep(0,1,age/SoulForm); // 쓰러진 자리에서 구체가 조금 떠오른다.
            var light=origin-Vector2.up*(rise*14); // 체력 수치와 겹침을 줄인다.
            if(!spirit.Echo && age<.20f) // 사라지는 소환수를 한 번만 그린다.
            {
                float shrink=Mathf.SmoothStep(0,1,age/.2f); // 타격 직후 중심으로 수축한다.
                var size=new Vector2(103,72)*(1-shrink); // 원래 일러스트 비율을 유지한다.
                var old=GUI.color;GUI.color=new Color(1,1,1,1-shrink); // 빛이 밝아질수록 소환수는 흐려진다.
                Creature(fall.Form,fall.Enemy,new Rect(light-size/2,size));GUI.color=old; // 본체를 빛으로 대체한다.
            }
            if(fall.Enemy || age<SoulForm+.15f) // 적은 붉은빛이 위로 흩어지며 사라진다.
            {
                float fade=fall.Enemy?Mathf.InverseLerp(.24f,.63f,age):Mathf.InverseLerp(SoulForm,SoulForm+.15f,age); // 아군은 카드가 나타날 때까지 빛을 유지한다.
                if(fall.Enemy)light-=Vector2.up*(fade*42); // 적의 이동 방향을 아군 무덤과 분리한다.
                if(!spirit.Echo)SoulLight(light,age,fade,fall.Enemy); // 합체한 소환수도 하나의 구체에서 나온다.
            }
            if(fall.Enemy || age<=SoulForm)continue; // 적에게는 카드 이동을 적용하지 않는다.
            if(age<SoulLand) // 아군 카드의 앞면을 드러낸 뒤 뒤집는다.
            {
                var start=new Rect(light.x-45,light.y-63,90,126); // 소환수가 있던 칸에 앞면이 나타난다.
                MovingFace(fall.Card,start,grave,(age-SoulForm)/SoulTravel,true,true); // 기존 카드의 뒷면과 무덤 위치를 공유한다.
            }
            else LandingLight(grave,(age-SoulLand)/SoulFade); // 장수가 오르는 순간 무덤의 모서리를 비춘다.
        }
    }
}
