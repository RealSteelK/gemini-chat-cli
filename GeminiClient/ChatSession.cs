using GeminiClient.Models;

namespace GeminiClient;

public class ChatSession
{
    public string Id { get; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; }
    public DateTime LastMessageAt { get; set; }
    public List<ChatMessage> Messages { get; }

    public ChatSession(string? name = null)
    {
        Id = Guid.NewGuid().ToString();
        Name = name ?? $"Chat_{DateTime.Now:yyyyMMdd_HHmmss}";
        CreatedAt = DateTime.Now;
        LastMessageAt = DateTime.Now;
        Messages = new List<ChatMessage>();
    }

    public void AddMessage(ChatMessage message)
    {
        Messages.Add(message);
        LastMessageAt = DateTime.Now;
    }

    public void ClearMessages()
    {
        Messages.Clear();
    }

    public int MessageCount => Messages.Count;
}
