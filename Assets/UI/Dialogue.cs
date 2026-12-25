using UnityEngine; // 이름표와 대화창을 현재 화면 배율로 그린다.
using System.Collections.Generic; // 같은 인물의 색과 그림은 화면 사이에서 공유한다.

public sealed partial class Arena // 로비와 실습 및 경기 선택에서 동일한 대화창을 쓴다.
{
    sealed class DialogueTheme // 초상 하나에 대응하는 이름표와 옅은 배경 색을 관리한다.
    {
        public readonly Color Accent; // 원화에서 고른 대표색이다.
        Texture2D strip,paper; // 다시 그릴 때마다 같은 그라데이션을 사용한다.
        public DialogueTheme(byte r,byte g,byte b){Accent=new Color32(r,g,b,255);} // 화면과 언어에 관계없이 같은 색을 만든다.
        Texture2D CreateLayer(bool name) // 사선 이름표와 흰색 대화창의 색 번짐을 각각 만든다.
        {
            int w=name?384:192,h=name?72:48; // 비스듬한 모서리에 더 많은 픽셀을 배정한다.
            var layer=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp}; // 반대쪽 끝의 색이 섞이지 않게 한다.
            var pixels=new Color32[w*h]; // 완성된 이미지를 한 번에 전달한다.
            for(int i=0;i<pixels.Length;i++) // 왼쪽 아래를 기준으로 각 지점의 색을 구한다.
            {
                float x=(i%w+.5f)/w,y=(i/w+.5f)/h; // 이름 폭이 달라도 사선과 반사광의 비율을 유지한다.
                if(name) // 캐릭터의 대표색을 입힌 리본이다.
                {
                    float u=x+.064f*y; // 오른쪽 끝만 위쪽으로 갈수록 짧아진다.
                    float sheen=u>.88f?.19f:u>.835f && u<.858f?.12f:0; // 끝부분에 가느다란 반사 무늬를 더한다.
                    var color=Color.Lerp(Accent,Color.white,.22f*x*x+.06f*y+sheen); // 흰 이름이 놓일 왼쪽은 진한 색으로 남긴다.
                    color.a=Mathf.Clamp01((1-u)*w);pixels[i]=color; // 사선 바깥은 투명하게 비운다.
                }
                else // 흰색 바탕에서 오른쪽 아래만 인물의 색이 번지게 한다.
                {
                    float wash=x*x*x*(1-y); // 문장 뒤의 흰 여백을 확보한다.
                    var color=Color.Lerp(Color.white,Accent,.025f+.29f*wash); // 오른쪽 장식 주위의 채도를 높인다.
                    color.a=.965f;pixels[i]=color; // 뒤쪽 원화가 살짝 비치게 한다.
                }
            }
            layer.SetPixels32(pixels);layer.Apply(false,true);return layer; // 완성된 텍스처만 유지한다.
        }
        public void Panel(Rect box,Rect tag) // 원래 화면과 대화 내용을 시각적으로 분리한다.
        {
            if(strip==null)strip=CreateLayer(true); // 처음 말할 때만 리본을 준비한다.
            if(paper==null)paper=CreateLayer(false); // 같은 인물은 실습에서도 같은 배경을 재사용한다.
            RoundBand(new Rect(box.x+1,box.y+3,box.width,box.height),new Color(.07f,.09f,.23f,.20f),12); // 바닥 쪽에 얕은 그림자를 넣는다.
            RoundBand(box,Color.Lerp(Accent,Color.white,.55f),12); // 테두리에도 대표색을 옅게 넣는다.
            var inside=new Rect(box.x+1.5f,box.y+1.5f,box.width-3,box.height-3); // 모서리에 얇은 외곽선을 남긴다.
            GUI.DrawTexture(inside,paper,ScaleMode.StretchToFill,true,1,Color.white,0,11); // 반투명 배경을 모서리에 맞춰 그린다.
            GUI.DrawTexture(tag,strip); // 배경보다 위에 이름 탭을 겹친다.
        }
    }

    static readonly Dictionary<string,DialogueTheme> dialogueThemes=new Dictionary<string,DialogueTheme> // 번역한 이름 대신 원화 경로로 인물을 구별한다.
    {
        {"Portrait/LumiCampus",new DialogueTheme(63,77,202)}, // 루미의 머리 장식과 어울리는 아이리스 블루다.
        {"Portrait/Yui",new DialogueTheme(211,48,115)}, // 유이의 분홍 머리에서 벚꽃색을 골랐다.
        {"Portrait/FlameStudent",new DialogueTheme(200,76,13)}, // 열정관 학생의 주황빛 머리와 같은 불꽃색이다.
        {"Portrait/NebulaAce",new DialogueTheme(0,121,157)}, // 성운관 에이스의 푸른 옷에서 가져온 청록색이다.
        {"Portrait/Kai",new DialogueTheme(188,36,57)}, // 카이의 머리와 넥타이에 맞춘 루비색이다.
        {"Portrait/Professor",new DialogueTheme(126,60,178)}, // 레이든 교수의 마법과 같은 보라색이다.
        {"Portrait/Headmaster",new DialogueTheme(157,103,12)} // 학원장의 지팡이와 의상에서 가져온 금갈색이다.
    };

    static void DialogueDiamond(float x,float y,float size,Color tint) // 이름 앞과 대사 끝을 같은 마름모 무늬로 꾸민다.
    {
        var saved=GUI.matrix;GUI.matrix=Diagonal(new Vector2(x,y)); // 원래 화면 크기를 유지하며 중심에서 회전한다.
        Fill(new Rect(-size/2,-size/2,size,size),tint);GUI.matrix=saved; // 다음 글자는 회전하지 않게 한다.
    }

    static void Dialogue(Rect area,string portrait,string speaker,string line,int size) // 대사마다 같은 왼쪽 여백과 이름표 높이를 쓴다.
    {
        if(Event.current.type!=EventType.Repaint)return; // 클릭을 가로채지 않고 그리기만 한다.
        var theme=dialogueThemes[portrait]; // 입학 실습과 경기 선택에서 유이의 색을 공유한다.
        bool compact=area.height<90; // 상대 초상 옆에서는 좁은 형태로 표시한다.
        float tabHeight=compact?27:35,indent=compact?14:21; // 글자와 테두리 사이에 여백을 남긴다.
        var tag=new Rect(area.x,area.y,compact?183:211,tabHeight); // 배경 왼쪽에 리본을 겹친다.
        float offset=compact?2:tabHeight*.43f; // 경기 선택에서는 윗선을 상대 체력과 편성 문구보다 위에 둔다.
        var paper=new Rect(area.x,area.y+offset,area.width,area.height-offset); // 대사 상단을 이름표와 겹쳐 끊김 없이 연결한다.
        theme.Panel(paper,tag); // 이름과 본문을 그리기 전에 바탕을 채운다.
        float dot=compact?14:19; // 작은 리본에 맞춰 마름모도 줄인다.
        DialogueDiamond(tag.x+dot,tag.center.y,compact?6:8,Color.white); // 이름 앞에 흰 표식을 놓는다.
        var nameBox=new Rect(tag.x+dot+10,tag.y,tag.width-dot-38,tag.height); // 이름이 사선 장식과 겹치지 않게 한다.
        var previous=GUI.contentColor;GUI.contentColor=Color.white; // 리본에서 이름을 흰색으로 강조한다.
        NumberText.Draw(nameBox,speaker,compact?16:20,true); // 왼쪽부터 인물 이름을 표시한다.
        var content=new Rect(area.x+indent,tag.yMax+2,area.width-indent-(compact?35:53),area.yMax-tag.yMax-9); // 마지막 줄이 바깥으로 나가지 않게 한다.
        GUI.contentColor=new Color(.09f,.13f,.24f); // 밝은 배경 위에 짙은 남색 본문을 표시한다.
        NumberText.Draw(content,line,size,true);GUI.contentColor=previous; // 줄바꿈과 숫자 전용 글꼴을 유지한 채 왼쪽 정렬한다.
        float x=paper.xMax-(compact?16:23),y=paper.yMax-(compact?14:21); // 문장과 떨어진 오른쪽 아래에 빛 장식을 둔다.
        DialogueDiamond(x,y,compact?8:13,Color.white); // 흰색 큰 결정을 표시한다.
        DialogueDiamond(x-(compact?10:17),y-(compact?7:13),compact?4:7,Color.Lerp(theme.Accent,Color.white,.51f)); // 작은 결정에는 인물의 대표색을 넣는다.
        DialogueDiamond(x+7,y-(compact?12:21),compact?3:5,Color.white); // 여백에 가장 작은 빛을 배치한다.
    }
}
