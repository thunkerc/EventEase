using EventEase.Models;

namespace EventEase.Services;

public class AttendanceService
{
    private readonly List<Attendance> _attendanceRecords = new();

    public AttendanceService()
    {
        // Initialize with sample data
        InitializeSampleData();
    }

    public List<Attendance> GetAttendanceByEvent(int eventId)
    {
        return _attendanceRecords.Where(a => a.EventId == eventId).OrderByDescending(a => a.CheckInTime).ToList();
    }

    public Attendance? GetAttendanceRecord(int attendanceId)
    {
        return _attendanceRecords.FirstOrDefault(a => a.Id == attendanceId);
    }

    public Attendance AddAttendance(Attendance attendance)
    {
        attendance.Id = _attendanceRecords.Count > 0 ? _attendanceRecords.Max(a => a.Id) + 1 : 1;
        attendance.CheckInTime = DateTime.Now;
        attendance.IsPresent = true;
        _attendanceRecords.Add(attendance);
        return attendance;
    }

    public void UpdateAttendance(Attendance attendance)
    {
        var existing = _attendanceRecords.FirstOrDefault(a => a.Id == attendance.Id);
        if (existing != null)
        {
            existing.FullName = attendance.FullName;
            existing.Email = attendance.Email;
            existing.Phone = attendance.Phone;
            existing.IsPresent = attendance.IsPresent;
            existing.Notes = attendance.Notes;
            existing.TicketsUsed = attendance.TicketsUsed;
            existing.CheckOutTime = attendance.CheckOutTime;
        }
    }

    public void CheckOut(int attendanceId)
    {
        var record = _attendanceRecords.FirstOrDefault(a => a.Id == attendanceId);
        if (record != null)
        {
            record.CheckOutTime = DateTime.Now;
        }
    }

    public void MarkAbsent(int attendanceId)
    {
        var record = _attendanceRecords.FirstOrDefault(a => a.Id == attendanceId);
        if (record != null)
        {
            record.IsPresent = false;
            record.CheckInTime = DateTime.Now;
        }
    }

    public void DeleteAttendance(int attendanceId)
    {
        var record = _attendanceRecords.FirstOrDefault(a => a.Id == attendanceId);
        if (record != null)
        {
            _attendanceRecords.Remove(record);
        }
    }

    public AttendanceStats GetAttendanceStats(int eventId, EventItem eventItem)
    {
        var attendances = GetAttendanceByEvent(eventId);
        var presentCount = attendances.Count(a => a.IsPresent);
        var absentCount = attendances.Count(a => !a.IsPresent);
        var avgDuration = attendances
            .Where(a => a.Duration.HasValue)
            .Select(a => (int)a.Duration!.Value.TotalMinutes)
            .DefaultIfEmpty(0)
            .Average();

        return new AttendanceStats
        {
            EventId = eventId,
            EventName = eventItem.Name,
            TotalRegistered = eventItem.RegisteredCount,
            TotalAttendees = presentCount,
            TotalAbsent = absentCount,
            AverageAttendanceDurationMinutes = (int)avgDuration
        };
    }

    public List<AttendanceStats> GetAllAttendanceStats(List<EventItem> events)
    {
        var stats = new List<AttendanceStats>();
        foreach (var evt in events)
        {
            stats.Add(GetAttendanceStats(evt.Id, evt));
        }
        return stats;
    }

    public bool CheckInByEmail(int eventId, string email)
    {
        var existing = _attendanceRecords.FirstOrDefault(a => a.EventId == eventId && a.Email == email);
        if (existing == null)
        {
            return false;
        }
        existing.IsPresent = true;
        existing.CheckInTime = DateTime.Now;
        return true;
    }

    private void InitializeSampleData()
    {
        _attendanceRecords.AddRange(new[]
        {
            new Attendance
            {
                Id = 1,
                EventId = 1,
                FullName = "John Smith",
                Email = "john.smith@example.com",
                Phone = "416-555-0101",
                CheckInTime = new DateTime(2026, 9, 12, 8, 45, 0),
                CheckOutTime = new DateTime(2026, 9, 12, 17, 30, 0),
                IsPresent = true,
                TicketsUsed = 1,
                Notes = "VIP attendee"
            },
            new Attendance
            {
                Id = 2,
                EventId = 1,
                FullName = "Sarah Johnson",
                Email = "sarah.j@example.com",
                Phone = "416-555-0102",
                CheckInTime = new DateTime(2026, 9, 12, 9, 00, 0),
                CheckOutTime = new DateTime(2026, 9, 12, 16, 45, 0),
                IsPresent = true,
                TicketsUsed = 1,
                Notes = "Attendee"
            },
            new Attendance
            {
                Id = 3,
                EventId = 1,
                FullName = "Michael Chen",
                Email = "mchen@example.com",
                Phone = "416-555-0103",
                CheckInTime = new DateTime(2026, 9, 12, 9, 15, 0),
                IsPresent = true,
                TicketsUsed = 1,
                Notes = "Speaker"
            },
            new Attendance
            {
                Id = 4,
                EventId = 2,
                FullName = "Emily Davis",
                Email = "emily.d@example.com",
                Phone = "905-555-0104",
                CheckInTime = new DateTime(2026, 9, 20, 10, 50, 0),
                CheckOutTime = new DateTime(2026, 9, 20, 13, 30, 0),
                IsPresent = true,
                TicketsUsed = 1,
                Notes = "Vendor inquiry"
            }
        });
    }
}
