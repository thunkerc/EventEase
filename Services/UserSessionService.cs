using EventEase.Models;

namespace EventEase.Services;

public class UserSessionService
{
    private readonly List<User> _users = new();
    private readonly List<UserSession> _sessions = new();
    private int _userIdCounter = 1;
    private int _sessionIdCounter = 1;

    public UserSessionService()
    {
        InitializeSampleData();
    }

    // User Management
    public User? RegisterUser(User user)
    {
        if (_users.Any(u => u.Username == user.Username || u.Email == user.Email))
            return null;

        user.Id = _userIdCounter++;
        _users.Add(user);
        return user;
    }

    public User? GetUserByUsername(string username)
    {
        return _users.FirstOrDefault(u => u.Username == username);
    }

    public User? GetUserById(int userId)
    {
        return _users.FirstOrDefault(u => u.Id == userId);
    }

    public List<User> GetAllUsers()
    {
        return _users;
    }

    // Session Management
    public UserSession? CreateSession(User user, string ipAddress = "127.0.0.1", string userAgent = "", string deviceInfo = "Desktop")
    {
        if (user == null) return null;

        var session = new UserSession
        {
            Id = _sessionIdCounter++,
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            DeviceInfo = deviceInfo,
            LoginTime = DateTime.Now,
            LastActivityTime = DateTime.Now,
            IsActive = true
        };

        _sessions.Add(session);
        return session;
    }

    public UserSession? GetSessionBySessionId(string sessionId)
    {
        return _sessions.FirstOrDefault(s => s.SessionId == sessionId && s.IsActive);
    }

    public List<UserSession> GetSessionsByUserId(int userId)
    {
        return _sessions.Where(s => s.UserId == userId).OrderByDescending(s => s.LoginTime).ToList();
    }

    public List<UserSession> GetActiveSessions()
    {
        return _sessions.Where(s => s.IsActive).OrderByDescending(s => s.LastActivityTime).ToList();
    }

    public void UpdateLastActivity(string sessionId)
    {
        var session = GetSessionBySessionId(sessionId);
        if (session != null)
        {
            session.LastActivityTime = DateTime.Now;
        }
    }

    public void EndSession(string sessionId)
    {
        var session = GetSessionBySessionId(sessionId);
        if (session != null)
        {
            session.IsActive = false;
            session.LogoutTime = DateTime.Now;
        }
    }

    public void EndUserSessions(int userId)
    {
        var userSessions = GetSessionsByUserId(userId);
        foreach (var session in userSessions.Where(s => s.IsActive))
        {
            EndSession(session.SessionId);
        }
    }

    // Statistics
    public SessionStats GetSessionStats()
    {
        var activeSessions = GetActiveSessions();
        var allSessions = _sessions;

        var avgDuration = allSessions.Count > 0
            ? allSessions.Average(s => s.Duration.TotalMinutes)
            : 0;

        var longestSession = allSessions.Count > 0
            ? (int)allSessions.Max(s => s.Duration.TotalMinutes)
            : 0;

        return new SessionStats
        {
            TotalSessions = allSessions.Count,
            ActiveSessions = activeSessions.Count,
            UniqueUsers = activeSessions.Select(s => s.UserId).Distinct().Count(),
            AverageSessionDurationMinutes = avgDuration,
            LongestSessionMinutes = longestSession,
            LastUpdated = DateTime.Now
        };
    }

    public List<UserSession> GetSessionHistory(int limit = 50)
    {
        return _sessions.OrderByDescending(s => s.LoginTime).Take(limit).ToList();
    }

    private void InitializeSampleData()
    {
        var users = new[]
        {
            new User
            {
                Username = "john_admin",
                Email = "john@eventease.com",
                Password = "Admin123!", // In production, this should be hashed
                FullName = "John Administrator",
                Role = "Admin",
                IsActive = true
            },
            new User
            {
                Username = "sarah_org",
                Email = "sarah@eventease.com",
                Password = "Org123!",
                FullName = "Sarah Organizer",
                Role = "Organizer",
                IsActive = true
            },
            new User
            {
                Username = "mike_attendee",
                Email = "mike@example.com",
                Password = "Attend123!",
                FullName = "Mike Attendee",
                Role = "Attendee",
                IsActive = true
            },
            new User
            {
                Username = "emily_attendee",
                Email = "emily@example.com",
                Password = "Attend123!",
                FullName = "Emily Attendee",
                Role = "Attendee",
                IsActive = true
            }
        };

        foreach (var user in users)
        {
            RegisterUser(user);
        }

        // Create sample sessions
        CreateSession(_users[0], "192.168.1.100", "Mozilla/5.0", "Desktop");
        CreateSession(_users[1], "192.168.1.101", "Mozilla/5.0", "Mobile");
        CreateSession(_users[2], "192.168.1.102", "Chrome/90", "Tablet");

        // Simulate a past session
        var pastSession = new UserSession
        {
            Id = _sessionIdCounter++,
            UserId = _users[3].Id,
            Username = _users[3].Username,
            Email = _users[3].Email,
            IpAddress = "192.168.1.103",
            UserAgent = "Safari",
            DeviceInfo = "Mobile",
            LoginTime = DateTime.Now.AddHours(-2),
            LastActivityTime = DateTime.Now.AddHours(-2),
            LogoutTime = DateTime.Now.AddHours(-1),
            IsActive = false
        };
        _sessions.Add(pastSession);
    }
}
