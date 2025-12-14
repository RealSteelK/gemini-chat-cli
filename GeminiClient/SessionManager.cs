namespace GeminiClient;

public class SessionManager
{
    private readonly List<ChatSession> _sessions;
    private ChatSession? _currentSession;

    public SessionManager()
    {
        _sessions = new List<ChatSession>();
    }

    public ChatSession CreateSession(string? name = null)
    {
        var session = new ChatSession(name);
        _sessions.Add(session);
        _currentSession = session;
        return session;
    }

    public ChatSession GetCurrentSession()
    {
        if (_currentSession == null)
        {
            _currentSession = CreateSession();
        }
        return _currentSession;
    }

    public void SetCurrentSession(string sessionId)
    {
        var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
        if (session == null)
        {
            throw new ArgumentException($"Session with ID {sessionId} not found", nameof(sessionId));
        }
        _currentSession = session;
    }

    public List<ChatSession> GetAllSessions()
    {
        return new List<ChatSession>(_sessions);
    }

    public bool DeleteSession(string sessionId)
    {
        var session = _sessions.FirstOrDefault(s => s.Id == sessionId);
        if (session == null)
        {
            return false;
        }

        _sessions.Remove(session);
        if (_currentSession?.Id == sessionId)
        {
            _currentSession = _sessions.LastOrDefault();
        }
        return true;
    }

    public void ClearAllSessions()
    {
        _sessions.Clear();
        _currentSession = null;
    }
}
