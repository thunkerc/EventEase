using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class EventItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Corporate, Social
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public int RegisteredCount { get; set; }

    public int SpotsLeft => Capacity - RegisteredCount;
    public bool IsFull => SpotsLeft <= 0;
    public string FormattedDate => Date.ToString("dddd, MMMM d, yyyy");
    public string FormattedTime => Date.ToString("h:mm tt");
}

public class Registration
{
    public int EventId { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^[\d\s\-\(\)\+]{10,}$", ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;

    [Range(1, 50, ErrorMessage = "Ticket count must be between 1 and 50")]
    public int TicketCount { get; set; } = 1;

    public DateTime SubmittedAt { get; set; } = DateTime.Now;
}
