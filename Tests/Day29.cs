using System.Linq; // 컬렉션 상태를 비교한다.
public static partial class Check // 29일차 기능을 검증한다.
{
    static void Day29() // 네 경기 실전 경로와 보스 정산·저장 복구 검증 결과를 확인한다.
    {
        var field=Match.Create(new Profile(),1);field.Place(5,9); // 우선순위가 낮은 여섯 번째 손패를 소환한다.
        Expect(field.OnBoard(Card.Get("N-02"))==1 && field.Hand.Held.Count==5,"배치한 카드"); // 놓은 카드는 손에서 빠져야 한다.
        field.Undo(9);Expect(field.Hand.Held.Count==6 && field.Hand.Grave.Count==0,"취소와 무덤"); // 취소한 카드는 무덤에 들어가지 않는다.
        var fusion=Match.Create(new Profile(),1);var tanya=Card.Get("EX-01"); // 합체할 두 기를 준비한다.
        fusion.Plans.Add(new Unit(tanya,15));fusion.Plans.Add(new Unit(tanya,16));fusion.Fuse=true;fusion.Confirm(); // 실제 합체를 확정한다.
        Expect(fusion.OnBoard(tanya)==1 && fusion.Fight.Units.Any(u=>!u.Enemy && u.Card.Art=="EX-07"),"합체 후 생존 한 기"); // 합체한 개체를 원래 탄야 한 기로 집계한다.
        var p=new Profile(); // 신규 프로필로 네 경기의 보상을 검사한다.
        for(int stage=1;stage<=4;stage++) // 잠금을 순서대로 해제한다.
        {
            var m=ReviewPath.Play(p,stage);int value=p.Award(m.Attempt,m.Result,stage); // 실제 정산 진입으로 보상을 얻는다.
            Expect(value==new[]{50,100,0,225}[stage-1],"최초 보상"); // 단계별 지정 금액을 검증한다.
            System.Console.WriteLine("Campaign "+stage+" turn "+m.Turn+" HP "+m.AllyHp+"/"+m.EnemyHp+" gold "+p.Gold+" seals "+p.Seals); // 체력과 턴 수를 기록한다.
        }
        Expect(p.Gold==375 && p.Seals==2 && p.Award("again",1,4)==150 && p.Seals==3,"보스 재승"); // 보스 반복 승리와 인장을 확인한다.
        Expect(p.Award("loss",-1,4)==0 && p.Award("again",1,4)==0 && p.Award("draw",0,3)==0,"패배·중복·무승부"); // 잘못된 보상을 막는다.
        var boss=Match.Create(p,4);boss.Turn=4;boss.Mp=8;boss.Plans.Clear();boss.Enemies(); // 네 번째 편성을 불러온다.
        boss.Plans.Add(new Unit(Card.Get("N-01"),9));boss.Plans.Add(new Unit(Card.Get("EX-01"),15)); // 서로 다른 체력의 아군을 놓는다.
        var list=boss.Preview();Expect(!list.Any(u=>u.Cell==9 || u.Cell==15),"전체 교란"); // 두 유닛 모두 이동해야 한다.
        var fight=new Combat(list);fight.Banish();Expect(!fight.Units.Any(u=>u.Card.Art=="EX-01"),"최저 체력 소멸"); // 체력이 가장 낮은 유닛이 사라진다.
        string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),System.Guid.NewGuid().ToString("N")+".xml"); // 사용자의 저장과 분리한다.
        try // 오류가 발생해도 검수용 파일을 정리한다.
        {
            p.Save(path);p.Save(path);var original=System.IO.File.ReadAllText(path); // 검증 가능한 파일과 백업을 만든다.
            var legacy=System.Text.RegularExpressions.Regex.Replace(original,"<Cards>[\\s\\S]*?</Cards>",""); // 획득 목록이 없던 구버전 형식을 재현한다.
            legacy=new System.Text.RegularExpressions.Regex("CARD_N_001").Replace(legacy,"EX-01",1); // 탄야를 세 장 편성했던 초안을 만든다.
            System.IO.File.WriteAllText(path,legacy);var old=Profile.Load(path); // 원래 보유 장수만큼 복원한다.
            Expect(old.Gold==p.Gold && old.Owned(Card.Get("N-03"))==1 && old.Deck.Length==19,"구버전 초안 보존"); // 진행과 합법 편성을 유지한다.
            System.IO.File.WriteAllText(path,original.Replace("CARD_N_001","UNKNOWN")); // 유효하지 않은 카드 ID를 재현한다.
            var restored=Profile.Load(path+".bak");restored.Save(path);Expect(Profile.Load(path+".bak").Gold==p.Gold,"백업 보존"); // 복구 뒤 백업이 유효한지 확인한다.
            System.IO.Directory.CreateDirectory(path+".tmp");bool failed=false; // 임시 쓰기 대상과 같은 이름의 폴더를 만든다.
            try{p.Save(path);}catch(System.UnauthorizedAccessException){failed=true;}catch(System.IO.IOException){failed=true;} // 의도한 쓰기 실패만 허용한다.
            Expect(failed && Profile.Load(path).Gold==p.Gold,"쓰기 실패 후 원본 유지"); // 저장 오류가 기존 진행을 훼손하지 않는지 확인한다.
        }
        finally // 정상·실패 여부와 관계없이 검수 파일을 정리한다.
        {
            if(System.IO.Directory.Exists(path+".tmp"))System.IO.Directory.Delete(path+".tmp"); // 이번 시험의 빈 폴더만 정리한다.
            System.IO.File.Delete(path);System.IO.File.Delete(path+".bak"); // 검사용 저장본만 정리한다.
        }
    }
}
