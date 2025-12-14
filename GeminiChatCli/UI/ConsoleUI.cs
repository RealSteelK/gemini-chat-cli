namespace GeminiChatCli.UI;

public static class ConsoleUI
{
    public static void PrintWelcome()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║          Gemini Chat CLI - Command Line Interface          ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void PrintHelp()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n사용 가능한 명령어:");
        Console.WriteLine("  /help          - 도움말 표시");
        Console.WriteLine("  /clear         - 대화 기록 초기화");
        Console.WriteLine("  /history       - 대화 기록 보기");
        Console.WriteLine("  /model <name>  - 모델 변경 (예: gemini-1.5-pro, gemini-1.5-flash)");
        Console.WriteLine("  /temp <value>  - Temperature 설정 (0.0 ~ 2.0)");
        Console.WriteLine("  /tokens <num>  - 최대 출력 토큰 수 설정");
        Console.WriteLine("  /config        - 설정 파일 위치 표시");
        Console.WriteLine("  /debug         - API 연결 테스트");
        Console.WriteLine("  /exit          - 프로그램 종료");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[오류] {message}");
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[성공] {message}");
        Console.ResetColor();
    }

    public static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"[정보] {message}");
        Console.ResetColor();
    }

    public static void PrintUserPrompt()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("\n당신: ");
        Console.ResetColor();
    }

    public static void PrintAssistantLabel()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\nGemini: ");
        Console.ResetColor();
    }

    public static void PrintThinking()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("생각 중");
        Console.ResetColor();
    }

    public static void ClearThinking()
    {
        Console.Write("\r        \r");
    }

    public static void PrintSeparator()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(new string('─', 60));
        Console.ResetColor();
    }
}
