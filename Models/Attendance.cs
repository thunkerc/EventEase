namespace EventEase.Models;

public class Attendance
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public bool IsPresent { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int TicketsUsed { get; set; } = 1;

    public TimeSpan? Duration
    {
        get
        {
            if (CheckOutTime.HasValue)
                return CheckOutTime.Value - CheckInTime;
            return null;
        }
    }

    public string FormattedCheckIn => CheckInTime.ToString("MMM dd, yyyy h:mm tt");
    public string FormattedCheckOut => CheckOutTime?.ToString("MMM dd, yyyy h:mm tt") ?? "Not checked out";
    public string FormattedDuration
    {
        get
        {
            if (Duration.HasValue)
            {
                var ts = Duration.Value;
                return $"{ts.Hours}h {ts.Minutes}m";
            }
            return "—";
        }
    }
}

public class AttendanceStats
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public int TotalRegistered { get; set; }
    public int TotalAttendees { get; set; }
    public int TotalAbsent { get; set; }
    public decimal AttendanceRate => TotalRegistered > 0 ? (decimal)TotalAttendees / TotalRegistered * 100 : 0;
    public int AverageAttendanceDurationMinutes { get; set; }

    public string FormattedAttendanceRate => $"{AttendanceRate:F1}%";
}
