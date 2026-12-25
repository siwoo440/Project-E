using System.Linq; // 진영별 장수를 계산한다.
public sealed partial class Profile // 덱 미리보기에 쓰이는 수치를 정의한다.
{
    public static readonly string[] Factions=CardCatalog.Teams; // 검증과 편성 표시에 공통 진영 목록을 사용한다.
    public double Average => Deck.Length==0?0:Deck.Average(id=>Card.Get(id).Cost); // 빈 덱의 평균 비용은 0으로 취급한다.
    public static int Level(int copies) => copies>=4?2:copies>=2?1:0; // 두 단계 문턱을 한곳에서 판정한다.
    public int Tier(string name) => Level(Deck.Count(id=>Card.Get(id).Faction==name)); // 덱의 중복 장수를 포함한다.
}
public sealed partial class Match // 전장으로 이동한 카드도 경기 시작 수량에 포함한다.
{
    public bool Training=true; // 첫 수업은 보너스를 끈다.
    public int Tier(string name) => Training?0:Profile.Level(Deck.Count(c=>c.Faction==name)); // 고정한 덱에서 단계를 구한다.
    public int ManaBonus => Tier("성운관")==2?1:0; // 기본 회복 이후 임시 마나를 적용한다.
    void Synergy(System.Collections.Generic.List<Unit> list) // 예측과 실제 결과에 같은 진영 효과를 적용한다.
    {
        foreach(var u in list.Where(u=>!u.Enemy)) // 아군 전체 보정을 계산한다.
        {
            if(Tier("유산관")>0) u.Attack++; // 유산관의 공격 강화를 적용한다.
            if(Tier("해류관")>0) u.Regen++; // 해류관 재생 수치를 늘린다.
            u.Heal(u.Regen); // 전투에 들어갈 때 재생을 한 번 처리한다.
        }
    }
}
public sealed partial class Unit {public int Regen;} // 전투 중 재생량을 기록한다.
