using System.Linq; // 모든 카드의 설명과 실제 발동을 확인한다.
public static partial class Check // 상세 정보의 누락과 능력 판정을 검사한다.
{
    static void Day38() // 양쪽 언어와 추가한 세 가지 스킬을 검증한다.
    {
        Expect(Card.All.All(c=>CardInfo.Skill(c,false).Length>0 && CardInfo.Skill(c,true).Length>0),"카드별 능력 설명"); // 카드 설명이 비지 않도록 한다.
        var a=new Unit(Card.Get("R-01"),2);var b=new Unit(Card.Get("SSR-01"),3,true);var duel=new Combat(new[]{a,b}); // 붙어 있는 두 소환수를 준비한다.
        duel.Act();Expect(b.Hp==1,"워리어 첫 공격"); // 기본 피해 5에 일격 피해 2를 더한다.
        var spark=new Unit(Card.Get("N-03"),2);var ally=new Unit(Card.Get("N-05"),1); // 옆 칸의 아군을 준비한다.
        var model=new Combat(new[]{spark,ally,new Unit(Card.Get("N-01"),0,true)});model.Act();Expect(ally.Cell==2 && spark.Used,"화염 교대"); // 첫 행동에 교대한다.
        b.Buff(duel.Units);Expect(b.Attack==12 && a.Attack==5,"창세의 불꽃"); // 적군에게 강화가 들어가지 않아야 한다.
    }
}
