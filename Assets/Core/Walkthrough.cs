using System; // 검수 결과와 고유 임시 경로를 생성한다.
using System.IO; // 실제 플레이와 분리한 저장소에 기록한다.
public static class Walkthrough // 최종 배포 파일과 콘솔에서 동일한 경로를 검사한다.
{
    public static Profile Check(Action<string> log) // 시연 범위를 처음부터 마친다.
    {
        var path=Path.Combine(Path.GetTempPath(),"ProjectE-"+Guid.NewGuid().ToString("N")+".xml"); // 사용자 진행과 무관한 저장 이름을 생성한다.
        try // 완료 여부와 관계없이 시험용 저장을 정리한다.
        {
            var player=new Profile();player.Save(path); // 완전히 새로운 저장에서 출발한다.
            var school=new School(); // 본편과 분리된 입학 실습을 준비한다.
            for(int i=0;i<=10;i++) // 학습과 수료 시점을 따로 점검한다.
            {
                if(!school.Accept(i,player))throw new InvalidOperationException("실습 단계 "+i); // 지정한 동작이 유효한지 확인한다.
                if(i<9)continue;player.Save(path);player=Profile.Load(path); // 여섯 번째와 마지막 과정에서 저장과 불러오기를 반복한다.
                if(!player.Learned || player.TutorialDone!=(i==10))throw new InvalidDataException("수료 분리"); // 두 상태가 구별되는지 확인한다.
            }
            var last=Card.Get(player.Deck[19]); // 덱 마지막 한 장을 편집 대상으로 고른다.
            if(!player.Change(last,-1) || player.ValidDeck)throw new InvalidOperationException("초안 판정"); // 열아홉 장으로 출전할 수 없어야 한다.
            player.Save(path);player=Profile.Load(path); // 초안을 다시 불러온다.
            if(!player.Change(last,1) || !player.ValidDeck)throw new InvalidOperationException("덱 복구"); // 스무 장으로 출전할 수 있어야 한다.
            player.Save(path);log("DEMO lesson and deck OK"); // 소환 실습과 덱 구성의 통과를 남긴다.
            for(int stage=1;stage<=4;stage++) // 실제 경기 순서대로 진행한다.
            {
                player=Profile.Load(path);var match=ReviewPath.Play(player,stage); // 저장된 보유 카드와 해금 상태로 다음 경기를 연다.
                player.Award(match.Attempt,match.Result,stage);player.Save(path); // 첫 승리 보상과 다음 경기를 저장한다.
                player=Profile.Load(path);int prior=player.Gold; // 게임을 다시 연 경우와 같이 진행을 읽는다.
                if(player.Award(match.Attempt,match.Result,stage)!=0 || prior!=player.Gold || player.Unlocked!=stage+1)throw new InvalidDataException("보상 재진입"); // 중복 지급과 진행 잠금을 검사한다.
                log("DEMO stage "+stage+" turn "+match.Turn+" HP "+match.AllyHp+"/"+match.EnemyHp+" gold "+player.Gold+" seals "+player.Seals); // 최종 판정 수치를 기록한다.
            }
            if(player.Gold!=375 || player.Seals!=2 || player.Cards.Length!=34 || !player.TutorialDone)throw new InvalidDataException("최종 상태"); // 골드와 인장, 추가 카드, 수료를 확인한다.
            log("DEMO COMPLETE");return player; // 복원된 최종 로비 상태를 반환한다.
        }
        finally // 개인 저장이 아닌 검수 전용 파일만 제거한다.
        {
            File.Delete(path);File.Delete(path+".bak");File.Delete(path+".tmp"); // 이번 호출에서 만든 세 경로만 정리한다.
        }
    }
}
