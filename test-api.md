# API 테스트 가이드

## 오류 해결 방법

### 1. `/debug` 명령어로 테스트
프로그램을 실행한 후 `/debug`를 입력하여 API 연결을 테스트하세요.
더 자세한 에러 메시지를 확인할 수 있습니다.

### 2. 일반적인 오류 원인

#### A. API 키 문제
- API 키가 올바른지 확인
- Google AI Studio에서 발급받은 키인지 확인
- 키에 공백이나 특수문자가 잘못 포함되지 않았는지 확인

설정 파일 위치: `%APPDATA%\GeminiChatCli\config.json`

#### B. 네트워크 문제
- 방화벽이나 프록시 설정 확인
- 인터넷 연결 확인

#### C. 모델 이름 문제
현재 사용 가능한 모델:
- `gemini-1.5-flash` (기본값, 빠름)
- `gemini-1.5-flash-8b` (더 빠름)
- `gemini-1.5-pro` (더 성능 좋음)
- `gemini-2.0-flash-exp` (실험적)

모델 변경: `/model gemini-1.5-pro`

#### D. API 엔드포인트
현재 사용 중인 엔드포인트:
```
https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={api_key}
```

### 3. 수동 테스트 (curl)

Windows PowerShell에서:
```powershell
$API_KEY = "your-api-key-here"
$body = @{
    contents = @(
        @{
            parts = @(
                @{
                    text = "Hello"
                }
            )
        }
    )
} | ConvertTo-Json -Depth 10

Invoke-RestMethod -Uri "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=$API_KEY" -Method Post -Body $body -ContentType "application/json"
```

### 4. API 키 재설정
설정 파일을 삭제하고 다시 시작:
1. `%APPDATA%\GeminiChatCli\config.json` 파일 삭제
2. 프로그램 재실행
3. API 키 다시 입력

### 5. 자세한 에러 로그 확인
프로그램을 실행할 때 발생하는 모든 에러 메시지를 기록하세요:
- "상세 정보:" 메시지도 확인
- HTTP 상태 코드 확인 (있다면)
