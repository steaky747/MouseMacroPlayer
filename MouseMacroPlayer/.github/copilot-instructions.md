# MouseMacroPlayer - Copilot Instructions

## 중요 구현 사항

### DPI 인식 설정
- `Program.cs`에서 `SetProcessDPIAware()` 호출 필수
- 이를 통해 고해상도 디스플레이에서 정확한 마우스 좌표 캡처/재생 보장

### 녹화 중지 시 이벤트 처리
- 녹화 중지 버튼 클릭 시 **마지막 마우스 클릭 이벤트를 자동 제거**
- `RemoveRecentEvents()` 메서드가 역순으로 검색하여 첫 번째 마우스 클릭 이벤트 제거
- 이를 통해 "녹화 중지" 버튼 클릭이 매크로에 포함되지 않음

### 변경사항 추적 (isModified)
- 매크로 녹화 완료, 이벤트 편집/삭제 시 `isModified = true`
- 파일 저장/불러오기 시 `isModified = false`
- 불러오기 전 또는 프로그램 종료 시 변경사항이 있으면 저장 여부 확인
- 사용자가 Cancel을 선택하면 작업 중단

## 제안 기능

### 1. 기본 매크로 녹화/재생 기능
- **매크로 녹화**: 사용자의 마우스 클릭, 키보드 입력을 실시간으로 기록
  - 마우스 클릭 시, 좌표와 버튼 정보 저장. 절대 좌표로 기록
  - 마우스 이동은 기록하지 않음 (클릭 이벤트의 절대 좌표만 기록)
- **매크로 재생**: 녹화된 매크로를 원하는 횟수만큼 반복 재생
- **녹화 중지**: 녹화를 중단하고 현재까지 기록된 내용 저장

### 2. UI 컴포넌트
- **녹화 버튼**: 매크로 녹화 시작/중지
- **재생 버튼**: 녹화된 매크로 재생
- **정지 버튼**: 재생 중인 매크로 중단
- **반복 횟수 입력**: 매크로를 몇 번 반복할지 설정 (1~1000회)
- **재생 속도 조절**: 매크로 재생 속도 (0.1x ~ 3.0x)
- **반복 간격 입력**: 반복 재생 시 각 반복 사이의 지연 시간 (0~60000ms, 기본값 1000ms)
- **상태 표시**: 현재 녹화 중/재생 중/대기 중 상태 표시
- **매크로 리스트**: 저장된 매크로 목록 표시
  - 더블클릭: 이벤트 편집 (좌표, 키코드, 타임스탬프 수정)
    - X, Y 좌표 옆 Pick 버튼: 마우스 커서 위치 실시간 추적 → Enter로 확정
  - Delete 키: 선택한 이벤트 삭제
- **File 메뉴**:
  - 저장(Ctrl+S): 매크로를 파일로 저장
  - 불러오기(Ctrl+O): 파일에서 매크로 불러오기
  - 종료(Alt+F4): 프로그램 종료

### 3. 매크로 저장/불러오기
- **파일 저장**: 매크로를 XML 형식으로 파일에 저장 (.macro 또는 .xml 확장자)
- **파일 열기**: 저장된 매크로 파일을 불러오기
- **자동 파일명**: 저장 시 `Macro_yyyyMMdd_HHmmss` 형식으로 자동 생성
- **구현**: `MacroStorage.cs` - XmlSerializer를 사용한 직렬화/역직렬화

### 4. 고급 기능
- **핫키 설정**: 전역 단축키로 녹화/재생 제어 (예: F9 녹화, F10 재생)
- **재생 속도 조절**: 매크로 재생 속도를 조절 (0.5x ~ 2.0x)
- **지연 시간 조절**: 각 동작 사이의 딜레이 시간 편집
- **마우스 좌표 편집**: 녹화된 매크로의 마우스 좌표를 수동으로 편집
- **반복 구간 설정**: 특정 구간만 반복 재생

### 5. 이벤트 캡처
```csharp
// 필요한 Win32 API 후킹 기능:
// - SetWindowsHookEx: 전역 마우스/키보드 후킹
// - mouse_event, keybd_event: 마우스/키보드 이벤트 시뮬레이션
// - GetCursorPos: 현재 마우스 좌표 가져오기
```

### 6. 데이터 구조
```csharp
// 매크로 이벤트 데이터 모델:
// - EventType: MouseClick, MouseMove, KeyPress, KeyRelease, Delay
// - X, Y 좌표 (마우스 이벤트)
// - KeyCode (키보드 이벤트)
// - Timestamp (이벤트 발생 시각)
// - Button (마우스 버튼: Left, Right, Middle)
```

## 코딩 가이드라인

### 명명 규칙
- 클래스명: PascalCase (예: `MacroRecorder`, `MacroPlayer`)
- 메서드명: PascalCase (예: `StartRecording`, `PlayMacro`)
- 변수명: camelCase (예: `isRecording`, `macroList`)
- 상수명: PascalCase (예: `DefaultDelay`)

### 구조 제안
- `MacroRecorder.cs`: 매크로 녹화 로직 (마우스 클릭과 키보드만 기록)
- `MacroPlayer.cs`: 매크로 재생 로직
- `MacroEvent.cs`: 매크로 이벤트 데이터 모델
- `MacroEventEditForm.cs`: 이벤트 편집 다이얼로그
- `MacroStorage.cs`: 매크로 파일 저장/불러오기 (XML 직렬화 사용)
- `HotkeyManager.cs`: 전역 단축키 관리 (미구현)
- `Form1.cs`: 메인 UI 및 이벤트 핸들러

### 에러 처리
- 매크로 재생 실패 시 사용자에게 알림
- 파일 저장/불러오기 실패 시 예외 처리
- 권한 문제 발생 시 관리자 권한 요청 안내

### 성능 고려사항
- 매크로 녹화 시 과도한 메모리 사용 방지
- 재생 시 타이머 정확도 고려 (Stopwatch 사용 권장)
- UI 스레드와 매크로 재생 스레드 분리 (async/await 활용)

## 참고 사항
- Windows API 사용 시 `user32.dll` P/Invoke 필요
- 전역 후킹 사용 시 바이러스 백신 프로그램에서 차단될 수 있음
- UAC가 활성화된 환경에서는 관리자 권한이 필요할 수 있음
- 고해상도(HiDPI) 디스플레이에서 정확한 좌표 처리를 위해 DPI Awareness 설정 필수

## 변경 이력
- **DPI 인식 설정**: `Program.cs`에 `SetProcessDPIAware()` 추가
- **좌표 정확도**: `mouse_event(MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE)` 사용으로 정규화된 절대 좌표 처리
- **OperationCanceledException 처리**: 재생 중지 시 Task.Delay 취소 예외를 정상적으로 처리
- **녹화 중지 처리**: 마지막 200ms 제거 대신 마지막 마우스 클릭 이벤트만 제거
- **저장/불러오기 기능**: UI에 File 메뉴 추가 (Ctrl+S, Ctrl+O 단축키 지원)
  - XML 직렬화 방식 사용 (.macro 또는 .xml 파일)
  - SaveFileDialog/OpenFileDialog로 사용자 친화적 인터페이스 제공
  - 저장 시 타임스탬프 포함된 기본 파일명 자동 생성
- **반복 간격 설정**: 반복 재생 시 각 반복 사이의 지연 시간 설정 가능 (기본값 1000ms)
- **변경사항 추적**: 매크로 수정 시 저장 여부 확인 기능 추가
  - 불러오기 전 변경사항 확인
  - 프로그램 종료 시 변경사항 확인
- **좌표 선택 기능**: 이벤트 편집 다이얼로그에서 Pick 버튼 하나로 X, Y 좌표 동시 추적
- Timer(50ms 간격)로 GetCursorPos 호출하여 numX/numY에 실시간 반영
- Enter 키로 추적 중지, 버튼 재클릭(Stop)으로도 중지 가능
- KeyPreview = true로 폼 전체에서 Enter 키 감지
