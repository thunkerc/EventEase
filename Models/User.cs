using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;
    public string Role { get; set; } = "Attendee"; // Attendee, Organizer, Admin
}

public class UserSession
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string SessionId { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; } = DateTime.Now;
    public DateTime? LastActivityTime { get; set; }
    public DateTime? LogoutTime { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string DeviceInfo { get; set; } = string.Empty; // Mobile, Desktop, Tablet
    public bool IsActive { get; set; } = true;

    public TimeSpan Duration
    {
        get
        {
            var endTime = LogoutTime ?? DateTime.Now;
            return endTime - LoginTime;
        }
    }

    public string FormattedLoginTime => LoginTime.ToString("MMM dd, yyyy h:mm tt");
    public string FormattedLogoutTime => LogoutTime?.ToString("MMM dd, yyyy h:mm tt") ?? "Active";
    public string FormattedDuration
    {
        get
        {
            var duration = Duration;
            if (duration.TotalHours >= 1)
                return $"{(int)duration.TotalHours}h {duration.Minutes}m";
            return $"{duration.Minutes}m {duration.Seconds}s";
        }
    }
}

public class SessionStats
{
    public int TotalSessions { get; set; }
    public int ActiveSessions { get; set; }
    public int UniqueUsers { get; set; }
    public double AverageSessionDurationMinutes { get; set; }
    public int LongestSessionMinutes { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.Now;

    public string FormattedAverageSessionDuration => $"{(int)AverageSessionDurationMinutes}m";
    public string FormattedLongestSession => $"{LongestSessionMinutes}m";
}
