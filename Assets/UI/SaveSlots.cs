using UnityEngine; // 타이틀에서 저장 위치를 선택하고 날짜를 표시한다.
using System.IO; // 검수 전용 폴더를 실제 진행 기록과 분리한다.
public sealed partial class Arena // 한 기기에서 세 개의 캠페인을 따로 진행한다.
{
    int saveSlot;bool slotPicker; // 선택한 저장 위치와 목록 표시 여부를 보관한다.
    readonly string[] slotDates=new string[3]; // 마지막 저장 시각은 목록 갱신 시 한 번씩 읽는다.
    float checkDates; // 파일 조회를 초당 한 번으로 제한한다.
    string SlotPath(int index)=>ProfileFiles.FileName(capturing?Path.Combine(Application.temporaryCachePath,"ProjectE-SlotReview"):Application.persistentDataPath,index); // 검수 기록을 사용자 파일과 분리한다.
    void ChooseSlot(int index) // 선택만으로 다른 저장 파일을 변경하지 않는다.
    {
        saveSlot=index;slotPicker=false;replace=false;exitPrompt=false;saveError="";checkDates=0; // 다른 슬롯에서 덮어쓰기 확인을 승계하지 않는다.
        if(!capturing){PlayerPrefs.SetInt("ProjectE.LastSlot",index);PlayerPrefs.Save();} // 마지막으로 고른 슬롯을 다음 실행에도 연다.
    }
    void PrepareProfile(Profile data) // 이전 캠페인의 임시 입력값과 검색 내용을 초기화한다.
    {
        ResetListingOrder();profile=data;selectedStage=1;previewStage=0;deckPage=bookPage=listPage=0;filter=0;query=""; // 새 파일에 이전 검색과 경기 잠금을 섞지 않는다.
        synergyTab=-1;opened=focused=lastCard=null;replace=false;saveError="";game=null;checkDates=0; // 덮어쓰기 경고와 이전 경기 결과를 닫는다.
    }
    void ReadSlots() // 실제 파일과 백업이 있는 칸에만 날짜를 표시한다.
    {
        if(capturing || Time.realtimeSinceStartup<checkDates)return; // 검수 화면은 빈 슬롯으로 유지한다.
        for(int i=0;i<3;i++)slotDates[i]=ProfileFiles.Stamp(SlotPath(i)); // 슬롯 번호별 날짜를 캐시한다.
        checkDates=Time.realtimeSinceStartup+1; // 화면이 열려 있어도 매 프레임 접근하지 않는다.
    }
    string SlotTitle(int index)=>(prefs.English?"Slot ":"저장 슬롯 ")+(index+1); // 화면에는 1부터 번호를 매긴다.
    string SlotDate(int index)=>string.IsNullOrEmpty(slotDates[index])?(prefs.English?"Empty":"빈 슬롯"):slotDates[index]; // 현지 시각으로 최종 저장 여부를 안내한다.
    void PickProfile() // 새 게임과 이어하기에 사용할 위치만 선택한다.
    {
        Ink(new Rect(72,213,394,54),prefs.English?"Select a save slot":"저장 슬롯 선택",24); // 현재 단계에서 할 일을 표시한다.
        for(int i=0;i<3;i++) // 동일한 크기의 세 칸을 표시한다.
        {
            if(ChoiceButton(new Rect(75,273+88*i,388,80),SlotTitle(i)+"   ·   "+SlotDate(i),saveSlot==i,18)){ChooseSlot(i);return;} // 선택한 슬롯을 강조하고 타이틀로 돌아간다.
        }
        if(Button(new Rect(151,552,236,64),prefs.English?"Back":"돌아가기",18))slotPicker=false; // 슬롯 번호를 바꾸지 않고 닫는다.
    }
    void SlotLink() // 타이틀 아래쪽에 현재 슬롯과 변경 버튼을 배치한다.
    {
        Ink(new Rect(65,525,408,43),saveError!=""?saveError:SlotDate(saveSlot),17); // 오류가 있으면 저장 시각보다 우선해 표시한다.
        if(Button(new Rect(94,568,350,62),SlotTitle(saveSlot)+(prefs.English?"    ·    Change":"    ·    변경"),18)){slotPicker=true;replace=false;saveError="";checkDates=0;} // 슬롯을 선택하기 전에는 저장하지 않는다.
    }
}
