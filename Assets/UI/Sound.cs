using UnityEngine; // 프로젝트 전용 오디오 출력을 사용한다.
using System.IO; // 포함된 WAV 데이터를 읽는다.
using System.Collections.Generic; // 재생에 사용한 효과음을 한 번만 읽는다.
public sealed partial class Arena // 메뉴와 전투의 음원을 관리한다.
{
    AudioSource music,effects;string theme; // 반복 음악과 일회성 효과음을 나눈다.
    readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>(); // 이미 해석한 표본을 저장한다.
    AudioClip Clip(string name) // 배포한 음악과 효과를 직접 읽어 재생한다.
    {
        if(sounds.TryGetValue(name,out var value))return value; // 읽었던 파일은 재사용한다.
        var data=File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath,"Sound",name+".wav")); // 해당 게임 파일만 연다.
        var samples=Options.Decode(data); // 스테레오 정수 표본을 실수로 바꾼다.
        value=AudioClip.Create(name,samples.Length/2,2,System.BitConverter.ToInt32(data,24),false); // 녹음 주파수를 유지한다.
        value.SetData(samples,0);sounds.Add(name,value);return value; // 음원 데이터를 설정하고 보관한다.
    }
    void AudioSetup() // 첫 프레임 이전에 설정과 음원을 초기화한다.
    {
        gameObject.AddComponent<AudioListener>(); // 장면의 단일 청취자를 이 오브젝트에 둔다.
        music=gameObject.AddComponent<AudioSource>();effects=gameObject.AddComponent<AudioSource>(); // 재생 채널을 분리한다.
        music.loop=true; // 경기 중 곡이 끝나면 반복한다.
        if(!capturing && PlayerPrefs.HasKey("options")) // 검수 촬영에는 기본값만 사용한다.
        {
            try{prefs=JsonUtility.FromJson<Options>(PlayerPrefs.GetString("options"))??new Options();}catch(System.Exception){prefs=new Options();} // 손상된 설정은 초기값으로 연다.
        }
        RestoreControls(prefs); // 이전 버전이나 손상된 키 설정을 복원한다.
        ApplyAudio(prefs); // 저장 음량을 먼저 반영한다.
    }
    void ApplyAudio(Options o) // 저장 전에도 음량을 미리 듣게 한다.
    {
        music.volume=capturing?0:o.Level(o.Music);effects.volume=capturing?0:o.Level(o.Sfx); // 운영체제와 다른 앱 음량은 건드리지 않는다.
    }
    void Soundtrack() // 현재 장면에 맞는 음악을 선택한다.
    {
        string id=screen=="Battle"?(selectedStage==4?"05":"03"):screen=="Start"?"01":"02"; // 보스·일반전·타이틀·학원 음악을 구별한다.
        if(id==theme)return;theme=id; // 같은 곡을 재생 중인 동안에는 이어 듣는다.
        music.clip=Clip("BGM-"+id);music.Play(); // 화면이 바뀌면 해당 음원으로 전환한다.
    }
    void Cue(string id) => effects.PlayOneShot(Clip("AUD-"+id)); // 효과음의 겹침을 허용한다.
}
