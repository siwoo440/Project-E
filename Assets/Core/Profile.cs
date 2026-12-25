using System.Linq; // 지급 이력 전체를 검색한다.
using System; // 각 도전에 고유한 번호를 부여한다.
using System.IO; // 저장 파일에 접근한다.
using System.Xml.Serialization; // 외부 패키지 없이 저장 형식을 정의한다.

public sealed partial class Profile // 한 계정의 진행과 지급 이력을 보관한다.
{
    public string[] Settled=Array.Empty<string>(); // 완료한 도전 ID를 순서대로 보관한다.
    public int Seals; // 첫 승리에 받은 분파 인장을 보관한다.
    public int Version=1,Gold,Unlocked=1,FirstCards; // 호환성 정보와 초기 재화를 지정한다.
    public string Id=Guid.NewGuid().ToString("N"),Last=""; // 계정과 마지막 정산을 식별한다.
    static readonly XmlSerializer codec=new XmlSerializer(typeof(Profile)); // 동일 저장 구조를 불러오기에 사용한다.
    public static Profile Load(string path) // 파일 구조와 기본 수치를 확인한다.
    {
        using(var stream=File.OpenRead(path)) // 읽기가 끝나면 파일을 닫는다.
        {
            var data=(Profile)codec.Deserialize(stream); // 새 객체로 내용을 복원한다.
            if(data.Version!=1 || data.Gold<0 || data.Unlocked<1) throw new InvalidDataException(); // 잘못된 상태를 배제한다.
            if(data.Unlocked>=2 && data.FirstCards>0 && data.Owned(Card.Get("N-03"))==0)data.Acquire(Card.Get("N-03")); // 이전 형식에 없던 첫 승리 보상을 복원한다.
            if(data.Deck.Length>20 || data.Unlocked>5 || data.Deck.Concat(data.Cards).Any(id=>!Card.All.Any(c=>c.Id==id)))throw new InvalidDataException(); // 미등록 ID를 차단한다.
            if(Card.All.Any(c=>data.Count(c)>Limit(c) || data.Count(c)>data.Owned(c)))throw new InvalidDataException(); // 잘못된 편성 수량을 거부한다.
            if(data.Last!="" && !data.Settled.Contains(data.Last))data.Settled=data.Settled.Concat(new[]{data.Last}).ToArray(); // 직전 버전의 정산도 보호한다.
            return data; // 정상 프로필을 반환한다.
        }
    }
    public void Save(string path) // 검증된 파일만 기존 저장 위치에 놓는다.
    {
        var tmp=path+".tmp"; // 원본을 덮어쓰기 전에 별도 파일을 쓴다.
        using(var stream=File.Create(tmp)) codec.Serialize(stream,this); // 저장할 내용을 직렬화한다.
        Load(tmp); // 실제로 다시 읽히는지 확인한다.
        if(File.Exists(path)) File.Replace(tmp,path,path+".bak"); else File.Move(tmp,path); // 직전 저장을 백업한다.
    }
    public int Award(string key,int result,int stage) // 도전당 한 번만 재화를 지급한다.
    {
        if(key==Last || result==0 || Settled.Contains(key)) return 0; // 중복 및 무승부에는 지급하지 않는다.
        Settled=Settled.Concat(new[]{key}).ToArray();Last=key;bool first=result>0 && stage==Unlocked; // 최초 승리 여부를 고정한다.
        int gain=result<0?10:stage==2?(first?100:60):stage==3?(first?0:80):50;Gold+=gain; // 스테이지별 보상을 더한다.
        if(first){if(stage==2)Seals++;else{Acquire(Card.Get(stage==1?"N-03":"R-01"));FirstCards++;}Unlocked++;} // 첫 승리 보상과 순차 해금을 기록한다.
        return gain; // 실제 지급액을 전달한다.
    }
}
public sealed partial class Match // 시도마다 별도의 정산을 준비한다.
{
    public readonly string Attempt=Guid.NewGuid().ToString("N"); // 재도전은 다른 식별자를 사용한다.
    public bool Saved; public int Gain; public int Stage=1; // 이번 경기의 저장 상태를 보관한다.
}
