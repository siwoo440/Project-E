using UnityEngine; // 구체의 빛과 카드 궤적을 화면에 그린다.
public sealed partial class Arena // 반복 사용할 빛의 농도를 한 번만 계산한다.
{
    Texture2D glowMap; // 부드러운 잔광용 투명 텍스처를 재사용한다.
    static readonly Color spiritBlue=new Color(.16f,.88f,1); // 아군 구체와 이동 경로에 같은 하늘색을 쓴다.
    static readonly Color spiritGold=new Color(1,.81f,.36f); // 테두리와 잔광에는 금색을 쓴다.
    void Glow(Vector2 point,float width,float height,Color tint,float opacity) // 빛의 중심에서 가장자리로 갈수록 투명하게 만든다.
    {
        if(opacity<=0 || width<=0 || height<=0)return; // 완전히 사라진 광원은 그리지 않는다.
        if(glowMap==null) // 처음 필요할 때만 농도를 계산한다.
        {
            const int span=96; // 여러 크기의 광원에 같은 표본을 쓴다.
            glowMap=new Texture2D(span,span,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp}; // 끝에서 반대편의 빛이 새지 않게 한다.
            var pixels=new Color32[span*span]; // 좌표별로 밝기를 저장한다.
            for(int i=0;i<pixels.Length;i++) // 좌우와 상하 대칭을 맞춘다.
            {
                float x=(i%span+.5f)*2/span-1,y=(i/span+.5f)*2/span-1; // 중심에서 떨어진 비율을 계산한다.
                float falloff=Mathf.Max(0,1-x*x-y*y); // 반지름 밖을 완전히 비운다.
                pixels[i]=new Color(1,1,1,falloff*falloff*falloff); // 경계가 자연스럽게 사라지게 한다.
            }
            glowMap.SetPixels32(pixels);glowMap.Apply(false,true); // 화면에 보낸 뒤 원본 배열은 남기지 않는다.
        }
        var saved=GUI.color; tint.a=opacity;GUI.color=tint; // 현재 광원의 색과 세기를 정한다.
        GUI.DrawTexture(new Rect(point.x-width/2,point.y-height/2,width,height),glowMap); // 같은 텍스처를 원이나 별빛으로 펼친다.
        GUI.color=saved; // 다음 카드의 색을 보호한다.
    }
    void Glint(Vector2 point,float size,float opacity) // 별 모양 섬광을 만든다.
    {
        Glow(point,size,size,spiritGold,opacity*.8f); // 주위에 따뜻한 빛을 더한다.
        Glow(point,size*.22f,size*1.65f,Color.white,opacity); // 수직으로 긴 빛을 더한다.
        Glow(point,size*1.3f,size*.23f,Color.white,opacity); // 옆으로 퍼지는 빛을 더한다.
    }
    void SoulLight(Vector2 center,float age,float fade,bool enemy) // 짧게 맥동하는 구체 주위로 별빛이 모였다가 흩어진다.
    {
        float intensity=Mathf.SmoothStep(0,1,age/.16f)*(1-fade); // 소환수가 사라지는 동안 밝기를 올린다.
        float diameter=(39+4*Mathf.Sin(age*20))*Mathf.Sqrt(intensity); // 구체가 잠깐 부풀어 올랐다가 잦아든다.
        var hue=enemy?new Color(1,.37f,.15f):spiritBlue; // 진영별로 빛을 구분한다.
        Glow(center,diameter*3.9f,diameter*3.9f,hue,.75f*intensity); // 퍼지는 외곽의 광채를 만든다.
        Glow(center,diameter*1.85f,diameter*1.85f,Color.white,intensity); // 가운데에 밝은 안개를 더한다.
        if(diameter>0)RoundBand(new Rect(center.x-diameter/2,center.y-diameter/2,diameter,diameter),new Color(hue.r,hue.g,hue.b,intensity),diameter/2); // 가장자리가 선명한 구체를 그린다.
        Glow(center,diameter*1.34f,diameter*1.34f,Color.white,intensity); // 구체 안에 흰 중심을 만든다.
        Glow(center,diameter,diameter,Color.white,intensity); // 작은 화면에서도 빛의 중심이 보이게 한다.
        Glint(center+new Vector2(-.22f,-.26f)*diameter,diameter*.95f,intensity); // 왼쪽 위에 반사광을 둔다.
        for(int i=0;i<12;i++) // 소환수 위치를 중심으로 별 조각을 회전시킨다.
        {
            float angle=age*5+i*2.4f; // 진행 시간에 따라 회전한다.
            float radius=diameter*.7f+9*(i%3)+45*fade+29*(1-Mathf.Clamp01(age/.22f)); // 빛을 모은 뒤 끝에 흩어지게 한다.
            Vector2 point=center+new Vector2(Mathf.Cos(angle),.78f*Mathf.Sin(angle))*radius; // 구체 둘레에 타원형으로 분산한다.
            Glint(point,10+(i%4)*4,(1-fade)*(.72f+.28f*Mathf.Sin(angle*3))); // 별마다 밝기가 바뀌는 시점을 다르게 한다.
        }
    }
    void LandingLight(Rect pile,float t) // 카드가 닿은 더미에 짧은 금빛 여운을 남긴다.
    {
        float opacity=1-Mathf.Clamp01(t); // 착지 후 천천히 밝기를 내린다.
        Glow(pile.center,145+54*t,185+54*t,spiritGold,opacity*.55f); // 쌓인 카드 뒷면을 비춘다.
        for(int i=0;i<4;i++) // 더미 네 모서리에서 빛이 튄다.
        {
            var corner=new Vector2(i%2==0?pile.x:pile.xMax,i<2?pile.y:pile.yMax); // 뒷면 외곽을 따라 위치를 찾는다.
            Glint(Vector2.LerpUnclamped(pile.center,corner,1+t*.22f),38,opacity); // 카드 밖으로 짧게 퍼지게 한다.
        }
    }
}
