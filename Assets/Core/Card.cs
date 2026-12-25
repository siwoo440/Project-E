using System.Collections.Generic; // 저장 ID와 원화 키의 공통 색인을 사용한다.

public enum SummonTrait { Control,Support,Guard,Assault } // 교란·지원·수호·강습의 전투 특징을 구분한다.
public sealed class Card // 변하지 않는 카드 정의를 보관한다.
{
    public readonly string Id,Art,Name,English,Rarity,Faction; // 식별자·표시명·등급·진영을 보관한다.
    public readonly SummonTrait Trait; // 진영과 별개로 고유 능력에 맞는 특징을 지정한다.
    public readonly int Cost,Attack,Hp; // 전투의 기본 비용과 능력치를 기록한다.
    public readonly string ElementKo,ElementEn,SkillKo,SkillEn; // 한글과 영문의 속성 및 능력 설명을 보관한다.
    public readonly int EnrollmentCopies; // 입학 때 받는 소환수별 보유 장수를 기록한다.
    public bool EnrollmentGift => EnrollmentCopies>0; // 입학 카드와 상점 전용 등급을 구분한다.
    public Card(string id,string art,string name,string english,string rarity,string faction,SummonTrait trait,int cost,int attack,int hp,string elementKo,string elementEn,string skillKo,string skillEn,int enrollmentCopies=0) // 전체 카드 정보를 한 번만 등록한다.
    {
        Id=id; Art=art; Name=name; English=english; Rarity=rarity; Faction=faction;Trait=trait; // 표시 정보와 데이터 키를 연결한다.
        Cost=cost; Attack=attack; Hp=hp; // 기본 수치를 저장한다.
        ElementKo=elementKo;ElementEn=elementEn;SkillKo=skillKo;SkillEn=skillEn; // 도감과 카드 화면의 설명을 동일하게 유지한다.
        EnrollmentCopies=enrollmentCopies; // 보유 장수와 실제 편성 장수를 분리한다.
    }
    public static readonly Card[] All=CardCatalog.Create(); // 공개 카드 데이터의 순서를 고정한다.
    static readonly Dictionary<string,Card> byKey=CardCatalog.Index(All); // 입력 데이터를 한 번 검사하고 빠른 조회를 준비한다.
    public static bool TryGet(string key,out Card card){card=null;return key!=null && byKey.TryGetValue(key,out card);} // 불명확한 저장 키는 예외 없이 판별한다.
    public static Card Get(string key) // 구현 단계에서 누락된 키를 바로 확인한다.
    {
        Card result;if(TryGet(key,out result))return result; // 등록된 원본을 돌려준다.
        throw new System.InvalidOperationException("미등록 소환수 "+key); // 확인할 키를 오류 정보로 제공한다.
    }
    public static bool IsSaveId(string key){Card c;return TryGet(key,out c) && c.Id==key;} // 단축 원화 키는 진행 저장에 허용하지 않는다.
    public static bool Valid(Card[] list) => CardCatalog.IsValid(list); // 공개 데이터 검증 인터페이스를 유지한다.
}
