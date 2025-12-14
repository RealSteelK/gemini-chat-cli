using GeminiClient;
using GeminiChatCli.Configuration;
using GeminiChatCli.UI;

namespace GeminiChatCli;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ConsoleUI.PrintWelcome();

        var configManager = new ConfigManager();
        var settings = configManager.LoadSettings();

        if (string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            ConsoleUI.PrintInfo("API 키가 설정되지 않았습니다.");
            Console.Write("Gemini API 키를 입력하세요: ");
            var apiKey = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                ConsoleUI.PrintError("API 키가 필요합니다. 프로그램을 종료합니다.");
                return;
            }

            settings.ApiKey = apiKey;
            configManager.SaveSettings(settings);
            ConsoleUI.PrintSuccess("API 키가 저장되었습니다.");
        }

        IGeminiChatClient geminiClient;
        try
        {
            geminiClient = new GeminiChatClient(settings.ApiKey, settings.ModelName);
            geminiClient.SetTemperature(settings.Temperature);
            geminiClient.SetMaxOutputTokens(settings.MaxOutputTokens);
        }
        catch (Exception ex)
        {
            ConsoleUI.PrintError($"클라이언트 초기화 실패: {ex.Message}");
            return;
        }

        ConsoleUI.PrintSuccess($"모델: {settings.ModelName}");
        ConsoleUI.PrintInfo("채팅을 시작합니다. '/help'를 입력하면 사용 가능한 명령어를 볼 수 있습니다.");
        ConsoleUI.PrintSeparator();

        while (true)
        {
            ConsoleUI.PrintUserPrompt();
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            if (input.StartsWith("/"))
            {
                var shouldExit = await HandleCommand(input, geminiClient, configManager, settings);
                if (shouldExit)
                {
                    break;
                }
                continue;
            }

            try
            {
                ConsoleUI.PrintAssistantLabel();
                ConsoleUI.PrintThinking();

                var response = await geminiClient.SendMessageWithHistoryAsync(input);

                ConsoleUI.ClearThinking();
                Console.WriteLine(response);
                ConsoleUI.PrintSeparator();
            }
            catch (Exception ex)
            {
                ConsoleUI.ClearThinking();
                ConsoleUI.PrintError($"메시지 전송 실패: {ex.Message}");

                if (ex.InnerException != null)
                {
                    ConsoleUI.PrintError($"상세 정보: {ex.InnerException.Message}");
                }
            }
        }

        ConsoleUI.PrintInfo("프로그램을 종료합니다. 안녕히 가세요!");
    }

    static async Task<bool> HandleCommand(string command, IGeminiChatClient client, ConfigManager configManager, AppSettings settings)
    {
        var parts = command.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var cmd = parts[0].ToLower();

        switch (cmd)
        {
            case "/exit":
            case "/quit":
                return true;

            case "/help":
                ConsoleUI.PrintHelp();
                break;

            case "/clear":
                client.ClearHistory();
                ConsoleUI.PrintSuccess("대화 기록이 초기화되었습니다.");
                break;

            case "/history":
                var history = client.GetChatHistory();
                if (history.Count == 0)
                {
                    ConsoleUI.PrintInfo("대화 기록이 없습니다.");
                }
                else
                {
                    Console.WriteLine("\n=== 대화 기록 ===");
                    foreach (var msg in history)
                    {
                        var role = msg.Role == "user" ? "당신" : "Gemini";
                        Console.ForegroundColor = msg.Role == "user" ? ConsoleColor.Green : ConsoleColor.Cyan;
                        Console.WriteLine($"\n[{msg.Timestamp:HH:mm:ss}] {role}:");
                        Console.ResetColor();
                        Console.WriteLine(msg.Text);
                    }
                    ConsoleUI.PrintSeparator();
                }
                break;

            case "/model":
                if (parts.Length < 2)
                {
                    ConsoleUI.PrintError("사용법: /model <모델명>");
                    ConsoleUI.PrintInfo("예: /model gemini-1.5-pro");
                }
                else
                {
                    var modelName = parts[1].Trim();
                    client.SetModel(modelName);
                    settings.ModelName = modelName;
                    configManager.SaveSettings(settings);
                    ConsoleUI.PrintSuccess($"모델이 '{modelName}'(으)로 변경되었습니다.");
                }
                break;

            case "/temp":
            case "/temperature":
                if (parts.Length < 2 || !double.TryParse(parts[1], out var temp))
                {
                    ConsoleUI.PrintError("사용법: /temp <0.0 ~ 2.0>");
                }
                else if (temp < 0 || temp > 2)
                {
                    ConsoleUI.PrintError("Temperature는 0.0에서 2.0 사이여야 합니다.");
                }
                else
                {
                    client.SetTemperature(temp);
                    settings.Temperature = temp;
                    configManager.SaveSettings(settings);
                    ConsoleUI.PrintSuccess($"Temperature가 {temp}(으)로 설정되었습니다.");
                }
                break;

            case "/tokens":
                if (parts.Length < 2 || !int.TryParse(parts[1], out var tokens))
                {
                    ConsoleUI.PrintError("사용법: /tokens <숫자>");
                }
                else if (tokens <= 0)
                {
                    ConsoleUI.PrintError("토큰 수는 0보다 커야 합니다.");
                }
                else
                {
                    client.SetMaxOutputTokens(tokens);
                    settings.MaxOutputTokens = tokens;
                    configManager.SaveSettings(settings);
                    ConsoleUI.PrintSuccess($"최대 출력 토큰이 {tokens}(으)로 설정되었습니다.");
                }
                break;

            case "/config":
                ConsoleUI.PrintInfo($"설정 파일 위치: {configManager.GetConfigPath()}");
                ConsoleUI.PrintInfo($"현재 모델: {settings.ModelName}");
                ConsoleUI.PrintInfo($"Temperature: {settings.Temperature}");
                ConsoleUI.PrintInfo($"최대 출력 토큰: {settings.MaxOutputTokens}");
                break;

            case "/debug":
                ConsoleUI.PrintInfo("API 연결 테스트 중...");
                client.DebugMode = true;
                try
                {
                    var testResponse = await client.SendMessageAsync("Hi");
                    ConsoleUI.PrintSuccess("API 연결 성공!");
                    ConsoleUI.PrintInfo($"응답: {testResponse.Substring(0, Math.Min(100, testResponse.Length))}...");
                }
                catch (Exception ex)
                {
                    ConsoleUI.PrintError($"API 연결 실패: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        ConsoleUI.PrintError($"세부 사항: {ex.InnerException.Message}");
                    }
                }
                finally
                {
                    client.DebugMode = false;
                }
                break;

            default:
                ConsoleUI.PrintError($"알 수 없는 명령어: {cmd}");
                ConsoleUI.PrintInfo("'/help'를 입력하여 사용 가능한 명령어를 확인하세요.");
                break;
        }

        return false;
    }
}
