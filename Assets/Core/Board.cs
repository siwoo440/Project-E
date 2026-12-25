public static class Board // 전투의 유일한 좌표 기준을 정의한다.
{
    public const int Columns=7, Rows=4, Count=Columns*Rows; // 열과 행으로 전체 칸 수를 계산한다.
    public static int Cell(int x,int y) => x<1 || x>Columns || y<1 || y>Rows ? -1 : (y-1)*Columns+x-1; // 문서의 1부터 세는 좌표를 배열 번호로 바꾼다.
    public static int X(int cell) => cell%Columns+1; // 칸의 열을 구한다.
    public static int Y(int cell) => cell/Columns+1; // 칸의 행을 구한다.
    public static bool Home(int cell) => cell>=0 && cell<Count && X(cell)<=3; // 파란 진영의 12칸만 아군 배치를 허용한다.
    public static int Distance(int a,int b) => System.Math.Abs(X(a)-X(b))+System.Math.Abs(Y(a)-Y(b)); // 대각선을 제외한 이동 거리를 계산한다.
}
