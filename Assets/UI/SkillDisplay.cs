using UnityEngine; // 투명 이펙트 시트와 상태 표식을 게임 화면에 배치한다.
public sealed partial class Arena // 대상의 위치와 시간은 확정된 전투 기록에서 가져온다.
{
    readonly CombatJournal journal=new CombatJournal(); // 현재 턴의 표시용 행동 기록을 보관한다.
    string statusHint;Rect statusAnchor; // 커서가 가리키는 표식 하나의 설명을 기억한다.
    static void EffectCell(int sheet,int row,int frame,Rect area) // 왼쪽부터 여덟 장씩 그려진 시트에서 한 칸만 그린다.
    {
        var image=ArtTexture("Effects/FX-"+sheet.ToString("00")); // 살펴본 그림은 공용 캐시에 한 번만 올린다.
        if(image==null || frame<0 || frame>=8)return; // 누락된 그림과 재생이 끝난 장면을 건너뛴다.
        float height=image.width/(8f*image.height); // 여러 행이 있어도 정사각형 한 장의 세로 비율을 계산한다.
        var uv=new Rect(frame/8f,1-(row+1)*height,.125f,height); // 위에서 세는 시트 행을 아래에서 세는 텍스처 좌표로 변환한다.
        GUI.DrawTextureWithTexCoords(area,image,uv,true); // 배경과 숫자가 비치도록 알파를 유지한다.
    }
    void MarkStatus(Rect tile,ref int index,int sheet,string message,string art=null) // 켜진 상태에만 작은 아이콘 한 칸을 배정한다.
    {
        var box=new Rect(index<3?tile.xMax-24:tile.x+4,tile.y+4+(index%3)*20,19,19); // 유닛과 능력치를 가리지 않게 양쪽 여백을 사용한다.
        index++;Fill(box,new Color(.025f,.075f,.2f,.86f)); // 반투명한 남색 바탕에 아이콘을 올린다.
        if(art==null)EffectCell(sheet,0,3,new Rect(box.x-1,box.y-1,21,21)); // 효과 중 모양이 가장 분명한 프레임을 고정 표시한다.
        else Art(art,new Rect(box.x+1,box.y+1,17,17),ScaleMode.ScaleToFit); // 별도 원화는 원본 비율을 유지한다.
        if(draft!=null || drag>=0 || !box.Contains(Event.current.mousePosition))return; // 조작 도중에는 설명이 시야를 가리지 않게 한다.
        statusHint=message;statusAnchor=box; // 전체 전장을 그린 뒤 설명이 맨 위에 오게 한다.
    }
    void UnitStatus(Unit u,Rect tile) // 원본 카드와 실전 수치의 차이 및 실제 상태 플래그를 표시한다.
    {
        int count=0;bool en=prefs.English; // 현재 언어와 사용 중인 표식 수를 기억한다.
        if(u.Taunt)MarkStatus(tile,ref count,11,en?"Taunt":"도발"); // 먼저 공격받는 대상임을 알려 준다.
        if(u.Revive)MarkStatus(tile,ref count,15,en?"Revive":"부활"); // 부활 미사용 상태만 표시한다.
        if(u.Hidden)MarkStatus(tile,ref count,12,en?"Hidden":"은신"); // 공격 대상에서 제외된 상태를 구분한다.
        if(u.Pierce)MarkStatus(tile,ref count,10,en?"Pierce":"관통"); // 방어력을 무시하는 공격을 표시한다.
        if(u.Regen>0 && count<6)MarkStatus(tile,ref count,7,(en?"Entry regen +":"진입 재생 +")+u.Regen); // 진입 시에만 적용하는 재생 수치를 알린다.
        if(u.Evade && count<6)MarkStatus(tile,ref count,0,en?"Evade 10%":"회피 10%","Effects/Wing"); // 회피율이 부여된 소환수를 표시한다.
        if(u.Attack>u.Card.Attack && count<6)MarkStatus(tile,ref count,13,(en?"ATK +":"공격 +")+(u.Attack-u.Card.Attack)); // 강화된 공격력의 실제 차이를 표시한다.
        if(u.MaxHp>u.Card.Hp && count<6)MarkStatus(tile,ref count,0,(en?"Max HP +":"최대 체력 +")+(u.MaxHp-u.Card.Hp),"Icon/Defense"); // 최대 체력 강화는 치유와 구분한다.
    }
    void DrawSkills() // 효과와 최근 전투 기록을 숫자 아래에 그린다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 화면 갱신 이외에는 시트와 글자를 계산하지 않는다.
        if(game.Locked && journal.Fight==game.Fight && Time.time>=cutUntil) // 현재 턴의 판정만 사용하며 합체 연출이 끝나기를 기다린다.
        {
            foreach(var fx in journal.Effects) // 공격과 회복이 동시에 발생할 수 있다.
            {
                float age=(BattleClock-fx.Time)*fx.Fps; // 배속과 일시정지를 따르는 프레임 번호를 구한다.
                if(age<0 || age>=8)continue; // 완료된 장면은 재생하지 않는다.
                var tile=Tile(fx.Cell); // 마지막 피해 칸을 중심으로 표시한다.
                EffectCell(fx.Sheet,fx.Row,(int)age,new Rect(tile.center.x-46,tile.y-12,92,92)); // 주변 칸의 글자를 피해 효과를 배치한다.
            }
            RecentActions(); // 관중석 여백에서 최근 세 동작을 읽을 수 있게 한다.
        }
        if(string.IsNullOrEmpty(statusHint))return; // 가리키고 있는 상태가 없으면 아무것도 덮지 않는다.
        var tip=new Rect(statusAnchor.center.x-64,statusAnchor.y<160?statusAnchor.yMax+3:statusAnchor.y-30,128,27); // 첫 행에서는 이름표 대신 아래쪽으로 설명을 펼친다.
        Fill(tip,gold);Fill(new Rect(tip.x+1,tip.y+1,tip.width-2,tip.height-2),navy);Label(tip,statusHint,13); // 짧은 이름과 실제 강화 수치를 표기한다.
    }
}
