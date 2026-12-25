using System.Collections.Generic; // 네 전투 상대의 초상이 중복되지 않는지 확인한다.
public static partial class Check // 실습 수료와 실제 경기 진행만 업적과 다음 경기 안내에 반영한다.
{
    static void Day53() // 신규 계정에서 1막 완료까지 각 구간을 검증한다.
    {
        var profile=new Profile();var lesson=new School(); // 실제 플레이 저장과 분리된 수업을 연다.
        var record=new AcademyRecord(profile); // 수업에 입장하지 않은 상태를 읽는다.
        Expect(!record.Advice && !record.Welcome && record.Wins==0 && record.Upcoming==Match.Names[0],"첫 입학과 다음 경기"); // 아무 조건도 달성하지 않았을 때를 확인한다.
        for(int step=0;step<=9;step++)Expect(lesson.Accept(step,profile),"기초 학습 "+step); // 학습 완료까지만 진행한다.
        record=new AcademyRecord(profile);Expect(record.Advice && !record.Welcome,"조언과 수료 분리"); // 수료 전에 환영 배지를 부여하지 않는다.
        Expect(lesson.Accept(10,profile) && new AcademyRecord(profile).Welcome,"수료 배지"); // 마지막 확인을 거쳐야 두 번째 배지를 연다.
        var portraits=new HashSet<string>(); // 모든 경기의 초상 경로를 기록한다.
        for(int stage=1;stage<=Match.Names.Length;stage++) // 해금 순서에 맞춰 각 상대를 확인한다.
        {
            var rival=Rival.At(stage);Expect(portraits.Add(rival.Portrait),"중복 상대 초상 "+stage); // 각 상대는 별도 원화를 사용한다.
            foreach(bool english in new[]{false,true}) // 첫 만남과 재대결의 대사를 양쪽 언어로 검사한다.
            {
                Expect(rival.Name(english).Length>0 && rival.Greeting(english,false).Length>0 && rival.Greeting(english,true).Length>0,"누락된 인물 대사"); // 대사가 비어 있는지 판별한다.
                Expect(rival.Greeting(english,false)!=rival.Greeting(english,true),"재대결 인사"); // 이미 통과한 경기에서는 다른 인사를 표시한다.
            }
            Expect(new AcademyRecord(profile).Upcoming==Match.Names[stage-1],"다음 경기 오류"); // 잠긴 상대를 다음 경기로 노출하지 않는다.
            var battle=ReviewPath.Play(profile,stage);profile.Award(battle.Attempt,battle.Result,stage); // 합법적인 전투와 보상 정산으로 해금한다.
            record=new AcademyRecord(profile);Expect(record.Wins==stage && record.Complete==(stage==Match.Names.Length),"1막 진도"); // 보스가 열린 것과 승리한 것을 구별한다.
        }
        Expect(record.Upcoming=="" && profile.Gold==375 && profile.Seals==2 && profile.Settled.Length==4,"로비 열람 보상 보호"); // 조회 중 중복 지급이 없어야 한다.
        profile.Award("repeat-53",1,1);Expect(new AcademyRecord(profile).Wins==4,"재승은 진도 제외"); // 재도전에서 1막 분모를 초과하지 않는다.
    }
}
