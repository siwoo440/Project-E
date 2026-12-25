using System.Linq; // 교란 후 보이는 아군을 찾는다.
public static partial class Check // 아군 좌표와 입력 결과의 일치 여부를 확인한다.
{
    static void Day35() // 첫 턴의 여섯 장을 열정관과 카이전에서 각각 세 열에 배치한다.
    {
        foreach(int stage in new[]{2,4})for(int col=1;col<=3;col++)for(int i=0;i<6;i++) // 재현한 36가지 조건을 모두 확인한다.
        {
            var m=Match.Create(new Profile{Unlocked=4},stage);var held=m.Hand.Held.ToArray();int mp=m.Mp; // 배치 전 상태를 기억한다.
            int at=Board.Cell(col,stage==2?2:1);Expect(m.Place(i,at),"교란 대상 배치"); // 교란을 받는 행에 배치한다.
            var shown=m.Preview().Single(u=>!u.Enemy); // 화면에서 보이는 유닛을 찾는다.
            Expect(shown.Cell!=at && !m.UndoVisible(at) && m.UndoVisible(shown.Cell),"표시 위치 취소"); // 비어 보이는 원래 칸에서 다른 배치를 취소하지 않는다.
            Expect(m.Mp==mp && held.SequenceEqual(m.Hand.Held) && !m.UndoVisible(shown.Cell),"한 번만 환급"); // 손패 순서와 마나를 복원한다.
        }
    }
}
