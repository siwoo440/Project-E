using System; // 저장 가능한 값 형식과 플랫폼별 키 검사 함수를 사용한다.

public enum ControlAction { Discard,Confirm,Pause,Balance } // 손패 버리기, 턴 종료, 일시정지, 밸런스 검사를 구분한다.

[Serializable] // 키 이름 네 개를 다른 설정과 함께 저장한다.
public struct KeyBindings // 편집 중인 단축키가 저장된 설정에 영향을 주지 않게 값으로 복사한다.
{
    public string Discard,Confirm,Pause,Balance; // 실제 입력에서 사용하는 KeyCode 이름만 기록한다.

    static bool Allowed(string key) // 실제 키 목록은 화면에서 확인하고 여기서는 예약 입력과 잘못된 이름만 차단한다.
    {
        if(key=="Mouse1")return true; // 마우스 오른쪽 버튼은 네 동작 모두에 지정할 수 있다.
        if(string.IsNullOrEmpty(key) || key=="None" || key[0]<'A' || key[0]>'Z')return false; // 누락된 이름과 숫자 코드, 빈 입력을 거절한다.
        if(key.StartsWith("Mouse",StringComparison.Ordinal) || key.StartsWith("Drag",StringComparison.Ordinal))return false; // 주 클릭과 끌기, 추가 마우스 버튼을 보호한다.
        if(key.StartsWith("Joystick",StringComparison.Ordinal) || key.StartsWith("Wheel",StringComparison.Ordinal) || key.StartsWith("Touch",StringComparison.Ordinal))return false; // 조이스틱과 스크롤, 터치 동작을 배제한다.
        foreach(char c in key) // 키 코드명에 허용되는 문자만 통과시킨다.
        {
            if(!(c>='A' && c<='Z' || c>='a' && c<='z' || c>='0' && c<='9'))return false; // 공백과 조합식, 구두점이 섞인 값을 거부한다.
        }
        return true; // 조작에 사용 가능한 형식의 단일 키 이름이다.
    }

    public static string DefaultFor(ControlAction action) // 조작을 처음 설정하거나 복원할 때 사용할 기본 키를 반환한다.
    {
        switch(action) // 등록된 네 가지 동작만 처리한다.
        {
            case ControlAction.Discard:return "Mouse1"; // 마우스 오른쪽 버튼으로 카드를 버린다.
            case ControlAction.Confirm:return "Return"; // 일반 엔터로 턴을 종료한다.
            case ControlAction.Pause:return "Escape"; // 탈출 키로 일시정지한다.
            case ControlAction.Balance:return "F8"; // 로비에서 밸런스 검사를 연다.
            default:return string.Empty; // 정의되지 않은 동작은 어느 키에도 연결하지 않는다.
        }
    }

    public string Get(ControlAction action) // 키 항목이 없던 저장도 별도 변환 없이 읽는다.
    {
        string key; // 요청한 동작에 저장된 원래 키를 임시 보관한다.
        switch(action) // 다른 동작의 단축키를 대신 사용하지 않는다.
        {
            case ControlAction.Discard:key=Discard;break; // 버리기 키를 읽는다.
            case ControlAction.Confirm:key=Confirm;break; // 턴 종료 키를 읽는다.
            case ControlAction.Pause:key=Pause;break; // 일시정지 키를 읽는다.
            case ControlAction.Balance:key=Balance;break; // 밸런스 검사 키를 읽는다.
            default:return string.Empty; // 범위 밖 동작에는 입력을 허용하지 않는다.
        }
        return string.IsNullOrWhiteSpace(key)?DefaultFor(action):key; // 비어 있는 필드에는 이전 조작 방식을 적용한다.
    }

    void Set(ControlAction action,string key) // 충돌 검사나 복원을 마친 키 한 개만 반영한다.
    {
        switch(action) // 해당하는 저장 필드만 변경한다.
        {
            case ControlAction.Discard:Discard=key;break; // 버리기 키를 기록한다.
            case ControlAction.Confirm:Confirm=key;break; // 턴 종료 키를 기록한다.
            case ControlAction.Pause:Pause=key;break; // 일시정지 키를 기록한다.
            case ControlAction.Balance:Balance=key;break; // 밸런스 검사 키를 기록한다.
        }
    }

    bool TakenByOther(ControlAction action,string key) // 보조 입력은 예약하지 않고 실제 지정한 키끼리만 비교한다.
    {
        for(var other=ControlAction.Discard;other<=ControlAction.Balance;other++) // 네 동작의 사용 여부를 확인한다.
        {
            if(other!=action && Get(other)==key)return true; // 기본 키를 포함해 이미 사용 중인 슬롯을 찾는다.
        }
        return false; // 다른 동작이 선점하지 않았다.
    }

    public bool TryAssign(ControlAction action,string key) // 지원하지 않는 요청은 기존 설정을 변경하지 않고 거절한다.
    {
        if(DefaultFor(action)==string.Empty || !Allowed(key) || TakenByOther(action,key))return false; // 유효한 동작과 입력인지 확인한 뒤 충돌을 검사한다.
        Set(action,key); // 모든 조건을 통과한 키만 반영한다.
        return true; // 화면에서 새 설정을 표시할 수 있게 한다.
    }

    public bool Matches(ControlAction action,string key) // 입력 하나가 두 동작을 동시에 실행하지 않도록 명시적인 지정을 우선한다.
    {
        if(!Allowed(key))return false; // 빈 키와 클릭, 드래그, 장치 전용 입력을 제외한다.
        string main=Get(action); // 이번 동작의 현재 기본 입력을 조회한다.
        if(main==key)return true; // 직접 지정한 키로 동작을 실행한다.
        bool discard=action==ControlAction.Discard && main=="Mouse1" && key=="Delete"; // 마우스로 버리는 기본 설정일 때만 삭제 키를 함께 쓴다.
        bool confirm=action==ControlAction.Confirm && main=="Return" && key=="KeypadEnter"; // 일반 엔터가 턴 종료 키일 때만 숫자패드 엔터를 함께 쓴다.
        return (discard || confirm) && !TakenByOther(action,key); // 보조 키를 따로 설정한 다른 동작에는 양보한다.
    }

    public void Normalize(Func<string,bool> supported) // 저장된 키를 실행 환경에 맞추고 중복된 슬롯만 복구한다.
    {
        for(var action=ControlAction.Discard;action<=ControlAction.Balance;action++) // 누락된 항목과 손상된 이름을 먼저 정리한다.
        {
            string key=Get(action); // 이전 저장에서 비어 있던 값은 기본 조작으로 해석한다.
            bool valid=Allowed(key) && (supported==null || supported(key)); // 게임이 인식하는 키 중 현재 환경에서 동작하는 키만 인정한다.
            Set(action,valid?key:DefaultFor(action)); // 유효한 사용자 설정은 보존한다.
        }
        bool changed; // 기본값을 복구할 때 새로 생긴 충돌이 있는지 추적한다.
        do // 한 번 고친 슬롯은 자기 기본 키를 계속 유지하므로 최대 네 슬롯만 바뀐다.
        {
            changed=false; // 이번 순회에서 발생한 충돌만 집계한다.
            for(var a=ControlAction.Discard;a<ControlAction.Balance;a++) // 네 슬롯의 모든 조합을 한 번씩 대조한다.
            {
                for(var b=a+1;b<=ControlAction.Balance;b++) // 이미 검사한 순서쌍은 반복하지 않는다.
                {
                    if(Get(a)!=Get(b))continue; // 유효하게 맞바꾼 키는 건드리지 않는다.
                    var restore=Get(b)==DefaultFor(b)?a:b; // 원래 기본 키의 소유자를 우선하고 그 외에는 먼저 등록된 동작을 남긴다.
                    Set(restore,DefaultFor(restore)); // 충돌한 다른 동작만 자체 기본값으로 되돌린다.
                    changed=true; // 앞서 검사한 조합에 영향을 주었는지 다시 확인한다.
                }
            }
        }while(changed); // 중복이 없어졌을 때만 입력 설정을 확정한다.
    }
}
