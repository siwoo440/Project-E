using System; // 오디오와 저장 설정의 경계를 확인한다.
[Serializable] // Unity 설정 저장 시 모든 공개 필드를 유지한다.
public sealed class Options // 수정 중인 옵션과 저장한 옵션을 분리한다.
{
    public int Master=100,Music=75,Sfx=85,Speed; // 백분율과 배속 선택 번호를 보관한다.
    public bool English,Mute; // 언어와 음소거 여부를 저장한다.
    public VideoOptions Video; // 화면 옵션은 값 형식으로 보관해 확인 전 변경을 격리한다.
    public KeyBindings Keys; // 입력 설정은 값으로 복사해 편집을 취소하면 기존 키를 그대로 유지한다.
    public float Rate => Speed==2?2f:Speed==1?1.5f:1f; // 배속 번호에서 실제 전투 시간 배율을 구한다.
    public float Level(int value) => Mute?0:Math.Max(0,Math.Min(100,Master))*Math.Max(0,Math.Min(100,value))/10000f; // 음원별 음량에 전체 음량을 곱한다.
    public Options Copy() => (Options)MemberwiseClone(); // 취소 시 원래 값을 복원할 수 있도록 얕은 복사한다.
    public static float[] Decode(byte[] source) // 게임에 포함된 PCM16 스테레오 WAV만 해석한다.
    {
        if(source.Length<44 || BitConverter.ToInt16(source,20)!=1 || BitConverter.ToInt16(source,22)!=2 || BitConverter.ToInt16(source,34)!=16 || source.Length%4!=0)throw new FormatException(); // 정해진 인코딩인지 확인한다.
        var samples=new float[(source.Length-44)/2]; // 각 채널 표본을 함께 담을 공간을 정한다.
        for(int i=0;i<samples.Length;i++)samples[i]=BitConverter.ToInt16(source,44+2*i)/32768f; // 부호 있는 정수에서 음원 표본으로 변환한다.
        return samples; // 원본의 채널 순서를 보존한다.
    }
}
