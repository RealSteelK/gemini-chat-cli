using GeminiClient.Models;

namespace GeminiClient;

public interface IGeminiChatClient
{
    Task<string> SendMessageAsync(string message, CancellationToken cancellationToken = default);
    Task<string> SendMessageWithHistoryAsync(string message, CancellationToken cancellationToken = default);
    List<ChatMessage> GetChatHistory();
    void ClearHistory();
    void SetModel(string modelName);
    void SetTemperature(double temperature);
    void SetMaxOutputTokens(int maxTokens);
    bool DebugMode { get; set; }
}
