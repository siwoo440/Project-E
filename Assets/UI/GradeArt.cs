using UnityEngine; // 모든 카드 화면에 공통 등급 원화를 표시한다.
public sealed partial class Arena // 한글과 영어에서 같은 등급 표식을 쓴다.
{
    static void ElementIcon(Rect area,string key) // 속성은 게임 내부의 언어 독립 키에 맞는 보석으로 표시한다.
    {
        if(string.IsNullOrEmpty(key))return; // 속성이 확정되지 않은 후보는 원화를 그대로 보여 준다.
        Art("Icon/Element"+key,area,ScaleMode.ScaleToFit); // 언어 전환 중에도 동일한 이미지와 비율을 유지한다.
    }
    static void Grade(Rect box,string code) // 텍스트 영역 안에 원본 비율 그대로 그린다.
    {
        var texture=ArtTexture("Icon/Grade"+code); // 등급에 맞는 투명 글자 이미지를 한 번만 읽는다.
        if(texture==null){Ink(box,code,14);return;} // 패키지 손상 시에도 등급은 확인할 수 있게 한다.
        GUI.DrawTexture(box,texture,ScaleMode.ScaleToFit); // 한 글자와 세 글자가 각각 알맞은 폭으로 들어간다.
    }
    static void CornerGrade(Rect box,string code,float height) // 마나 배지 반대편에 등급을 배치한다.
    {
        var texture=ArtTexture("Icon/Grade"+code); // 코드 길이와 관계없이 원본 가로세로 비율을 읽는다.
        float width=texture==null?height*2:height*texture.width/texture.height; // SSR도 글자를 압축하지 않는다.
        Grade(new Rect(box.xMax-width+1,box.y+2,width,height),code); // 그림 가운데와 하단 능력치를 가리지 않는다.
    }
    static void GradeOdds(ShopOffer offer) // 실제 구매 가능한 등급과 확률만 나열한다.
    {
        int valid=0;for(int i=0;i<CardCatalog.Grades.Length;i++)if(offer.OddsAt(i)!=null)valid++; // 진영별로 누락된 등급을 제외한다.
        float left=854-valid*74; // 구매 패널 중앙에 확률표를 정렬한다.
        for(int i=0;i<CardCatalog.Grades.Length;i++) // 추첨 가중치 순서와 동일하게 표시한다.
        {
            var percent=offer.OddsAt(i);if(percent==null)continue; // 없는 등급은 표에서 건너뛴다.
            Grade(new Rect(left,431,63,31),CardCatalog.Grades[i]); // 각 확률 앞에 고유 등급 이미지를 둔다.
            Ink(new Rect(left+58,427,81,42),percent,18);left+=148; // 등급 옆에 실제 백분율을 표시한다.
        }
    }
}
