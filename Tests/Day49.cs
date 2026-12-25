using System; // 저장과 복원에 임시 파일 이름을 이용한다.
using System.IO; // 입학 카드가 없던 이전 진행을 별도 슬롯에 기록한다.
using System.Linq; // 진영과 보유 수량 및 타격 대상을 세어 본다.

public static partial class Check // 열두 소환수의 고유한 적용 범위와 추가 지급을 검증한다.
{
    static void CheckBoon(string art,int attack,int health,bool all) // 효과 시전자와 인접·원거리·적군을 독립적으로 비교한다.
    {
        var actor=new Unit(Card.Get(art),9);var friend=new Unit(Card.Get("N-01"),8); // 시전자와 좌측 아군을 둔다.
        var far=new Unit(Card.Get("N-01"),0);var foe=new Unit(Card.Get("N-01"),10,true); // 거리 밖 아군과 인접 적을 추가한다.
        actor.Buff(new System.Collections.Generic.List<Unit>{actor,friend,far,foe}); // 실전 배치 효과를 한 번 실행한다.
        Expect(friend.Attack==3+attack && friend.Hp==4+health && friend.MaxHp==4+health,"인접 강화 "+art); // 체력 상한과 현재값을 비교한다.
        Expect(far.Attack==3+(all?attack:0) && far.Hp==4+(all?health:0) && foe.Hp==4 && foe.Attack==3,"범위 구분 "+art); // 적과 원거리 대상에 대한 적용 여부를 구분한다.
        Expect(actor.Attack==actor.Card.Attack+(all?attack:0) && actor.Hp==actor.Card.Hp+(all?health:0),"본인 포함 "+art); // 인접 효과는 자신을 강화하지 않는다.
    }
    static void Day49() // 실제 카드 정의와 전투 및 저장을 함께 검사한다.
    {
        var group=new[]{new Unit(Card.Get("SR-16"),9),new Unit(Card.Get("N-09"),10,true),new Unit(Card.Get("N-05"),23,true)}; // 첫 공격과 광역 피해가 동시에 발생하게 한다.
        var splash=new Combat(group);var hits=new HealthTrace();var notes=new CombatJournal(); // 같은 사건을 두 기록에 남긴다.
        notes.Before(splash);hits.Before(splash);splash.Act();hits.After(1);notes.After(hits,false,1); // 광역 공격 후 기록을 읽는다.
        Expect(notes.Recent[0].Target==splash.Victim && notes.Recent[0].Damage==3 && group[2].Hp==4,"광역 피해의 주 대상 유지"); // 부가 피해가 주 타격의 기록을 바꾸지 않는다.
        var attacker=new Unit(Card.Get("N-01"),2);var fragile=new Unit(Card.Get("N-05"),3,true){Hp=1}; // 체력을 넘는 치명타를 준비한다.
        Expect(FirstAction.Predict(new[]{attacker,fragile},0,false,false).Damage==1,"남은 체력만큼 피해 예측"); // 사망할 때 초과 피해를 두 번 빼지 않는다.
        var p=new Profile();var added=Card.All.Where(c=>c.EnrollmentGift).ToArray(); // 신규 프로필과 입학 선물을 조회한다.
        Expect(Card.All.Length==24 && added.Length==7 && Card.All.Count(c=>c.Rarity=="SR")==5 && Profile.Factions.All(f=>Card.All.Count(c=>c.Faction==f)==6),"진영 균형"); // 네 진영이 여섯 종씩인지 확인한다.
        Expect(p.Cards.Length==32 && p.ValidDeck && added.All(c=>p.Owned(c)==c.EnrollmentCopies && p.Count(c)==0),"32장 보유와 20장 덱"); // 지급과 편성을 분리한다.
        Expect(Profile.MixedReviewDeck(true).Deck.Distinct().Count()==20 && Profile.MixedReviewDeck().Deck.Distinct().Count()==15,"덱 편성 20종"); // 검수와 실제 출전의 한도가 같은지 확인한다.
        Expect(added.All(c=>Unit.Mirror(c.Art,false)==(c.Art=="N-07" || c.Art=="N-16")),"신규 원화 방향"); // 왼쪽을 보는 두 원화를 아군 쪽에서 반전한다.
        CheckBoon("N-07",0,1,false);CheckBoon("N-14",1,0,false);CheckBoon("N-16",1,1,false); // 각 일반 소환수의 인접 능력을 확인한다.
        CheckBoon("R-04",2,0,false);CheckBoon("SR-01",2,0,true);CheckBoon("SR-13",1,1,true); // 레어와 고등급 소환수의 부여 범위를 대조한다.
        var knight=new Unit(Card.Get("R-05"),9);var phoenix=new Unit(Card.Get("SR-02"),8); // 보호와 부활을 분리해 확인한다.
        var life=new Combat(new[]{knight,phoenix});knight.Buff(life.Units);phoenix.Buff(life.Units); // 실제 효과로만 보호와 부활을 부여한다.
        Expect(knight.Hp==8 && knight.MaxHp==8 && phoenix.Hp==5,"아쿠아 나이트 자기 보호"); // 주변 아군에게는 영향을 주지 않는다.
        life.Hit(phoenix,9);Expect(phoenix.Hp==4 && !phoenix.Revive && life.Units.Contains(phoenix),"피닉스 체력 4 부활"); // 첫 치명타를 복구한다.
        life.Hit(phoenix,4);Expect(!life.Units.Contains(phoenix),"부활 1회 한도"); // 두 번째 치명타에서는 제거한다.
        foreach(var art in new[]{"R-10","R-12","SR-04","SR-16"}) // 네 종류의 공격 효과를 실전 행동 순서로 검사한다.
        {
            var caster=new Unit(Card.Get(art),9){Hp=2};var friend=new Unit(Card.Get("N-05"),8){Hp=2}; // 치료가 가능한 공격자와 아군을 둔다.
            var victim=new Unit(Card.Get("SSR-01"),10,true){Hp=20,MaxHp=20};var side=new Unit(Card.Get("N-01"),2,true); // 정면과 인접한 위쪽 적을 둔다.
            var bottom=new Unit(Card.Get("N-01"),16,true);var far=new Unit(Card.Get("N-01"),20,true); // 인접 적 한 기와 멀리 있는 적을 더한다.
            var combat=new Combat(new[]{caster,friend,victim,side,bottom,far});combat.Act(); // 전방의 아군이 첫 공격을 실행한다.
            int extra=art=="SR-16"?1:art=="SR-04"?3:2; // 기본 공격 이외의 첫 추가 피해를 기록한다.
            Expect(victim.Hp==20-caster.Attack-extra && caster.Used,"첫 대상 추가 피해 "+art); // 기본 공격과 추가 피해를 합산한다.
            Expect(side.Hp==(art=="SR-04"?1:art=="SR-16"?3:4) && bottom.Hp==(art=="SR-16"?3:4) && far.Hp==bottom.Hp,"광역 대상 제한 "+art); // 두 기 한도와 전체 범위를 구분한다.
            Expect(caster.Hp==(art.StartsWith("R-")?3:2) && friend.Hp==(art=="R-12"?3:2),"자신과 전체 치료 "+art); // 자신의 회복과 아군 전체 회복을 구분한다.
            int prior=victim.Hp;var next=new Combat(new[]{caster,victim});next.Act();Expect(prior-victim.Hp==caster.Attack,"같은 유닛 추가 공격 반복 차단 "+art); // 발동을 소진한 유닛은 일반 피해만 준다.
        }
        var path=Path.Combine(Path.GetTempPath(),"ProjectE-Gifts-"+Guid.NewGuid().ToString("N")+".xml"); // 이전 버전의 카드 목록을 확인할 시험 경로를 만든다.
        try // 저장 데이터와 상점에서 신규 카드를 확인한다.
        {
            p.Cards=p.Deck.ToArray();p.Gold=300;p.Save(path);p=Profile.Load(path); // 입학 선물이 없는 20장 보유 계정을 복원한다.
            Expect(p.Cards.Length==32 && p.Gold==300 && p.ValidDeck,"기존 사용자 지급"); // 재화나 덱을 바꾸지 않고 빠진 카드만 준다.
            ShopReceipt receipt;var sr=new ShopOffer(p,ShopGoods.SuperRare); // 신규 등급의 단품 가격과 지급을 확인한다.
            Expect(p.Buy(sr,path,out receipt) && p.Gold==0 && receipt.Cards.Single().Rarity=="SR","슈퍼 레어 300골드"); // 한 장을 더 받을 수 있어야 한다.
            p=Profile.Load(path);Expect(p.Cards.Length==33 && p.Owned(sr.Single)==1 && p.Gold==0,"추가 구매와 재접속"); // 두 번째 로드에서 입학 지급을 반복하지 않는다.
            Expect(new ShopOffer(p,ShopGoods.Pack).Odds=="N 60%   R 25%   SR 12%   SSR 3%","네 등급 팩 가중치"); // 일반 팩의 표기와 등급 구성을 확인한다.
        }
        finally // 사용한 임시 슬롯만 정리한다.
        {
            File.Delete(path);File.Delete(path+".bak");File.Delete(path+".tmp"); // 사용자 파일에 영향을 주지 않는다.
        }
    }
}
