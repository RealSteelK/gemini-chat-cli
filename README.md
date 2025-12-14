# Gemini Chat CLI

Gemini API를 활용한 커맨드라인 기반 채팅 프로그램입니다.

## 프로젝트 구조

```
GeminiChatCli/
├── GeminiClient/          # Gemini API 연동 라이브러리 (재사용 가능)
│   ├── Models/            # 데이터 모델
│   │   ├── GeminiRequest.cs
│   │   ├── GeminiResponse.cs
│   │   └── ChatMessage.cs
│   ├── GeminiChatClient.cs    # Gemini API 클라이언트
│   ├── IGeminiChatClient.cs   # 클라이언트 인터페이스
│   ├── ChatSession.cs         # 채팅 세션 관리
│   └── SessionManager.cs      # 세션 매니저
│
└── GeminiChatCli/         # CLI 애플리케이션
    ├── Configuration/     # 설정 관리
    │   ├── AppSettings.cs
    │   └── ConfigManager.cs
    ├── UI/                # 콘솔 UI
    │   └── ConsoleUI.cs
    └── Program.cs         # 메인 프로그램
```

## 기능

- ✅ Gemini API와 REST API 통신
- ✅ 대화 컨텍스트 유지 (히스토리 관리)
- ✅ 여러 모델 지원 (gemini-1.5-flash, gemini-1.5-pro 등)
- ✅ Temperature, MaxTokens 등 파라미터 조정
- ✅ API 키 자동 저장 및 관리
- ✅ 다양한 명령어 지원

## 사용법

### 1. 빌드

```bash
dotnet build
```

### 2. 실행

```bash
dotnet run --project GeminiChatCli
```

또는 빌드된 실행 파일 직접 실행:

```bash
cd GeminiChatCli/bin/Debug/net8.0
./GeminiChatCli.exe
```

### 3. API 키 설정

처음 실행 시 Gemini API 키를 입력하라는 메시지가 표시됩니다.
API 키는 자동으로 저장되며, 다음 실행부터는 입력할 필요가 없습니다.

API 키는 다음 위치에 저장됩니다:
- Windows: `%APPDATA%\GeminiChatCli\config.json`
- Linux/Mac: `~/.config/GeminiChatCli/config.json`

## 사용 가능한 명령어

- `/help` - 도움말 표시
- `/clear` - 대화 기록 초기화
- `/history` - 대화 기록 보기
- `/model <name>` - 모델 변경 (예: gemini-1.5-pro, gemini-1.5-flash)
- `/temp <value>` - Temperature 설정 (0.0 ~ 2.0)
- `/tokens <num>` - 최대 출력 토큰 수 설정
- `/config` - 현재 설정 정보 표시
- `/debug` - API 연결 테스트 (문제 진단용)
- `/exit` 또는 `/quit` - 프로그램 종료

## 예제

```
당신: 안녕하세요! 당신은 누구인가요?

Gemini: 안녕하세요! 저는 Google AI의 대규모 언어 모델인 Gemini입니다...

당신: /temp 0.9
[성공] Temperature가 0.9(으)로 설정되었습니다.

당신: /model gemini-1.5-pro
[성공] 모델이 'gemini-1.5-pro'(으)로 변경되었습니다.
```

## 요구사항

- .NET 8.0 SDK
- Gemini API 키 ([Google AI Studio](https://makersuite.google.com/app/apikey)에서 발급)

## GeminiClient 라이브러리 사용

`GeminiClient` 프로젝트는 독립적인 라이브러리로 다른 프로젝트에서도 재사용할 수 있습니다.

```csharp
using GeminiClient;

// 클라이언트 생성
var client = new GeminiChatClient("YOUR_API_KEY", "gemini-1.5-flash");

// 설정
client.SetTemperature(0.7);
client.SetMaxOutputTokens(2048);

// 단일 메시지 전송
var response = await client.SendMessageAsync("안녕하세요!");

// 히스토리와 함께 메시지 전송 (컨텍스트 유지)
var response1 = await client.SendMessageWithHistoryAsync("내 이름은 철수야");
var response2 = await client.SendMessageWithHistoryAsync("내 이름이 뭐였지?");

// 히스토리 확인
var history = client.GetChatHistory();

// 히스토리 초기화
client.ClearHistory();
```

## 문제 해결

### API 통신 오류

만약 "메시지 전송 실패" 오류가 발생한다면:

1. **API 키 확인**
   - Google AI Studio (https://makersuite.google.com/app/apikey)에서 발급받은 올바른 키인지 확인
   - 키에 공백이나 특수문자가 잘못 포함되지 않았는지 확인

2. **디버그 모드로 테스트**
   ```
   /debug
   ```
   이 명령어를 실행하면 자세한 요청/응답 정보를 볼 수 있습니다.

3. **API 키 재설정**
   - 설정 파일 삭제: `%APPDATA%\GeminiChatCli\config.json`
   - 프로그램 재실행 후 API 키 다시 입력

4. **모델 이름 확인**
   - 사용 가능한 모델: `gemini-1.5-flash`, `gemini-1.5-pro`, `gemini-1.5-flash-8b`
   - 모델 변경: `/model gemini-1.5-flash`

5. **네트워크 연결**
   - 인터넷 연결 확인
   - 방화벽 설정 확인

자세한 문제 해결 가이드는 [test-api.md](test-api.md)를 참조하세요.

## 라이선스

MIT License
