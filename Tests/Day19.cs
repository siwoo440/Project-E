using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 19일차 기능을 검증한다.
{
    static void Day19() // 효과 우선순위와 짝수 턴 선행 수정 결과를 확인한다.
    {
        var h=new Hand(Hand.Starter(),1);h.Start();var m=new Match(h);m.Enemies();m.Confirm();m.Next(); // 첫 턴을 비운다.
        m.Place(0,16);m.Confirm();while(m.Fight.Act()){}m.Settle();Expect(m.AllyHp==9 && m.EnemyHp==2,"짝수 적 선행"); // 2턴 적이 먼저 다가온다.
        h=new Hand(Hand.Starter(),1);h.Start();m=new Match(h);m.Enemies();m.Place(5,9);m.Confirm();while(m.Fight.Act()){} // 퍼피의 첫 공격을 확인한다.
        Expect(m.Fight.Units.Single().Hp==3 && m.OnBoard(Card.Get("N-02"))==0,"장난과 제거"); // 슬라임에 피해 3을 입힌다.
        h=new Hand(Hand.Starter(),1);h.Start();m=new Match(h);m.Place(0,0);m.Place(0,1);m.Undo(0);m.Undo(1);Expect(h.Held[0].Art=="N-01" && h.Held[1].Art=="EX-01","순서"); // 배치 순서대로 취소해도 손패를 보존한다.
        var a=new Unit(Card.All[0],9);var b=new Unit(Card.All[0],10,true){Hidden=true,Taunt=true,DeathBuff=true,Revive=true};var c=new Unit(Card.All[0],2,true); // 정면 은신과 측면 적을 둔다.
        var combat=new Combat(new[]{a,b,c});Expect(combat.Target(a)==c,"은신");b.Hidden=false;Expect(combat.Target(a)==b,"도발"); // 은신 중에만 제외한다.
        combat.Hit(b,9);Expect(b.Hp==1,"부활");combat.Hit(b,1);Expect(!combat.Units.Contains(b),"임종"); // 부활 뒤 다시 쓰러지면 제거한다.
    }
}
