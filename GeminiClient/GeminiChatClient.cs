using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GeminiClient.Models;

namespace GeminiClient;

public class GeminiChatClient : IGeminiChatClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly List<ChatMessage> _chatHistory;
    private string _modelName;
    private double _temperature;
    private int _maxOutputTokens;
    public bool DebugMode { get; set; }

    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";

    public GeminiChatClient(string apiKey, string modelName = "gemini-1.5-flash")
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("API key cannot be null or empty", nameof(apiKey));

        _apiKey = apiKey;
        _modelName = modelName;
        _temperature = 0.7;
        _maxOutputTokens = 8192;
        _chatHistory = new List<ChatMessage>();
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2)
        };
    }

    public void SetModel(string modelName)
    {
        if (string.IsNullOrWhiteSpace(modelName))
            throw new ArgumentException("Model name cannot be null or empty", nameof(modelName));

        _modelName = modelName;
    }

    public void SetTemperature(double temperature)
    {
        if (temperature < 0 || temperature > 2)
            throw new ArgumentOutOfRangeException(nameof(temperature), "Temperature must be between 0 and 2");

        _temperature = temperature;
    }

    public void SetMaxOutputTokens(int maxTokens)
    {
        if (maxTokens <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxTokens), "Max tokens must be greater than 0");

        _maxOutputTokens = maxTokens;
    }

    public List<ChatMessage> GetChatHistory()
    {
        return new List<ChatMessage>(_chatHistory);
    }

    public void ClearHistory()
    {
        _chatHistory.Clear();
    }

    public async Task<string> SendMessageAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be null or empty", nameof(message));

        var request = new GeminiRequest
        {
            Contents = new List<Content>
            {
                new Content
                {
                    Role = "user",
                    Parts = new List<Part>
                    {
                        new Part { Text = message }
                    }
                }
            },
            GenerationConfig = new GenerationConfig
            {
                Temperature = _temperature,
                MaxOutputTokens = _maxOutputTokens
            }
        };

        return await SendRequestAsync(request, cancellationToken);
    }

    public async Task<string> SendMessageWithHistoryAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be null or empty", nameof(message));

        var userMessage = new ChatMessage
        {
            Role = "user",
            Text = message,
            Timestamp = DateTime.Now
        };
        _chatHistory.Add(userMessage);

        var request = new GeminiRequest
        {
            Contents = _chatHistory.Select(msg => new Content
            {
                Role = msg.Role,
                Parts = new List<Part>
                {
                    new Part { Text = msg.Text }
                }
            }).ToList(),
            GenerationConfig = new GenerationConfig
            {
                Temperature = _temperature,
                MaxOutputTokens = _maxOutputTokens
            }
        };

        var response = await SendRequestAsync(request, cancellationToken);

        var assistantMessage = new ChatMessage
        {
            Role = "model",
            Text = response,
            Timestamp = DateTime.Now
        };
        _chatHistory.Add(assistantMessage);

        return response;
    }

    private async Task<string> SendRequestAsync(GeminiRequest request, CancellationToken cancellationToken)
    {
        var url = $"{BaseUrl}{_modelName}:generateContent?key={_apiKey}";

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        var json = JsonSerializer.Serialize(request, options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        if (DebugMode)
        {
            Console.WriteLine($"[DEBUG] Request URL: {url.Replace(_apiKey, "***")}");
            Console.WriteLine($"[DEBUG] Request Body: {json}");
        }

        try
        {
            var httpResponse = await _httpClient.PostAsync(url, content, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorContent = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Gemini API request failed with status {httpResponse.StatusCode}. Response: {errorContent}");
            }

            var responseJson = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            if (DebugMode)
            {
                Console.WriteLine($"[DEBUG] Response: {responseJson}");
            }

            var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseJson, options);

            if (geminiResponse?.Candidates == null || geminiResponse.Candidates.Count == 0)
            {
                throw new InvalidOperationException("No response candidates received from Gemini API");
            }

            var firstCandidate = geminiResponse.Candidates[0];
            if (firstCandidate.Content?.Parts == null || firstCandidate.Content.Parts.Count == 0)
            {
                throw new InvalidOperationException("No content parts in the response");
            }

            return firstCandidate.Content.Parts[0].Text;
        }
        catch (HttpRequestException ex)
        {
            var innerMessage = ex.InnerException?.Message ?? ex.Message;
            throw new InvalidOperationException($"Failed to communicate with Gemini API: {innerMessage}", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new OperationCanceledException("Request to Gemini API was cancelled", ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Failed to parse Gemini API response: {ex.Message}", ex);
        }
    }
}
