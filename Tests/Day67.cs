using System; // 저장 형식과 지원 키 검사를 확인한다.
using System.IO; // 사용자의 설정 파일을 열지 않고 메모리에서 읽고 쓴다.
using System.Xml.Serialization; // 엔진에 의존하지 않고 공개 저장 필드의 왕복을 확인한다.

public static partial class Check // 입력 설정과 조작의 우선순위를 확인한다.
{
    static void Day67() // 구버전 설정 복구부터 수정 취소와 단축키 충돌까지 검사한다.
    {
        const ControlAction discard=ControlAction.Discard,confirm=ControlAction.Confirm,pause=ControlAction.Pause,balance=ControlAction.Balance; // 조작 이름으로 입력을 비교한다.
        var codec=new XmlSerializer(typeof(Options)); // 설정 전체와 새 키 항목을 함께 검사한다.
        Options prefs; // 구버전 설정을 불러온 결과를 보관한다.
        using(var old=new StringReader("<Options><Master>67</Master></Options>"))prefs=(Options)codec.Deserialize(old); // 키 필드가 없던 설정을 재현한다.
        var keys=prefs.Keys; // 빈 값 형식의 기본 동작을 확인한다.
        Expect(typeof(KeyBindings).IsValueType && typeof(KeyBindings).IsSerializable && prefs.Master==67,"키 설정 이전 저장 복원"); // 기존 설정의 다른 값이 보존돼야 한다.
        Expect(keys.Get(discard)=="Mouse1" && keys.Get(confirm)=="Return" && keys.Get(pause)=="Escape" && keys.Get(balance)=="F8","네 가지 기본 조작"); // 키 항목이 없어도 예전 방식으로 바로 조작한다.
        Expect(keys.Matches(discard,"Delete") && keys.Matches(confirm,"KeypadEnter"),"이전 보조 키"); // 기본 설정에서는 보조 키가 모두 작동한다.
        var edit=prefs.Copy(); // 설정창에서 변경한 값을 원본과 분리한다.
        Expect(edit.Keys.TryAssign(pause,"Delete") && edit.Keys.TryAssign(balance,"KeypadEnter"),"보조 키 직접 지정"); // 보조 입력은 다른 동작에 명시적으로 지정할 수 있다.
        Expect(edit.Keys.Matches(pause,"Delete") && !edit.Keys.Matches(discard,"Delete") && edit.Keys.Matches(discard,"Mouse1"),"삭제 키 우선순위"); // 직접 지정된 키가 버리기와 동시에 처리되지 않아야 한다.
        Expect(edit.Keys.Matches(balance,"KeypadEnter") && !edit.Keys.Matches(confirm,"KeypadEnter") && edit.Keys.Matches(confirm,"Return"),"숫자패드 엔터 우선순위"); // 일반 엔터의 주 동작은 유지한다.
        Expect(prefs.Keys.Matches(discard,"Delete") && prefs.Keys.Matches(confirm,"KeypadEnter") && prefs.Keys.Get(pause)=="Escape","미확정 키 수정 격리"); // 취소할 설정은 실제 입력을 바꾸지 않는다.
        var before=edit.Keys; // 거부한 입력이 어떤 슬롯도 변경하지 않는지 대조한다.
        foreach(string invalid in new[]{null,""," ","None","Mouse0","Mouse2","MouseDrag","Drag","WheelUp","Joystick1Button0","13","Ctrl+A"," F8","Delete","Return"}) // 사용 금지 입력과 다른 동작의 주 키를 함께 넣는다.
        {
            Expect(!edit.Keys.TryAssign(discard,invalid) && edit.Keys.Equals(before),"잘못되거나 중복된 키 거절 "+invalid); // 이전 값을 먼저 해제하는 오류도 검출한다.
        }
        Expect(!edit.Keys.TryAssign((ControlAction)99,"Q") && !edit.Keys.Matches((ControlAction)99,"Q") && edit.Keys.Equals(before),"정의 밖의 동작 거절"); // 잘못된 슬롯을 다른 동작으로 처리하지 않는다.
        Expect(keys.TryAssign(discard,"D") && keys.TryAssign(confirm,"KeypadEnter") && !keys.Matches(confirm,"Return"),"숫자패드 단독 지정"); // 숫자패드 엔터에서 일반 엔터로 역방향 연동하지 않는다.
        Expect(keys.TryAssign(confirm,"C") && keys.TryAssign(pause,"Mouse1") && keys.TryAssign(balance,"Return"),"기존 주 키를 다른 동작으로 이동"); // 우클릭과 일반 엔터를 새 동작에 지정한다.
        Expect(keys.Matches(pause,"Mouse1") && !keys.Matches(pause,"Delete") && !keys.Matches(discard,"Delete"),"새 동작으로 삭제 키 미전파"); // 삭제 키는 기본 버리기에만 연동한다.
        Expect(keys.Matches(balance,"Return") && !keys.Matches(balance,"KeypadEnter") && !keys.Matches(confirm,"KeypadEnter"),"새 동작으로 숫자패드 엔터 미전파"); // 숫자패드 엔터는 기본 턴 종료에만 연동한다.
        var broken=new KeyBindings{Discard="Return",Confirm="F8",Pause="Q",Balance="UnknownKey"}; // 손상된 슬롯을 복원하면 다른 두 슬롯도 충돌하는 상황을 만든다.
        broken.Normalize(key=>key!="UnknownKey"); // 현재 환경에서 사용할 수 없는 키만 외부 판정으로 제외한다.
        Expect(broken.Get(discard)=="Mouse1" && broken.Get(confirm)=="Return" && broken.Get(pause)=="Q" && broken.Get(balance)=="F8","기본 키 복구 연쇄 충돌 해소"); // 충돌에 관여하지 않은 사용자 지정을 보존한다.
        var duplicate=new KeyBindings{Discard="A",Confirm="A",Pause="Mouse0",Balance=" "}; // 사용자 키 중복과 금지된 입력, 공백을 함께 불러온다.
        duplicate.Normalize(key=>true); // 화면이 통과시켜도 모델의 예약 입력은 복원해야 한다.
        Expect(duplicate.Get(discard)=="A" && duplicate.Get(confirm)=="Return" && duplicate.Get(pause)=="Escape" && duplicate.Get(balance)=="F8","손상된 슬롯만 기본값 복원"); // 첫 사용자 지정이 정상인 경우 유지한다.
        edit.Keys=new KeyBindings{Discard="Return",Confirm="Mouse1",Pause="P",Balance="F9"}; // 유효하게 맞바꾼 키와 겹치지 않는 사용자 지정 값을 저장한다.
        using(var memory=new MemoryStream()) // 검사용 직렬화는 디스크에 쓰지 않는다.
        {
            codec.Serialize(memory,edit);memory.Position=0; // 네 개의 문자열 필드를 같은 설정 안에 저장한다.
            var restored=(Options)codec.Deserialize(memory); // 별도 객체에 기록된 값을 복원한다.
            restored.Keys.Normalize(key=>true); // 지원되는 키의 유효한 맞교환은 변경하지 않는다.
            Expect(restored.Keys.Equals(edit.Keys) && restored.Master==67,"맞교환 유지와 설정 왕복"); // 입력과 기존 설정이 함께 유지되는지 검사한다.
        }
    }
}
