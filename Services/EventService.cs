using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<EventItem> _events = new()
    {
        new EventItem
        {
            Id = 1,
            Name = "Annual Tech Leaders Summit",
            Date = new DateTime(2026, 9, 12, 9, 0, 0),
            Location = "Metro Convention Centre, Toronto",
            Category = "Corporate",
            Description = "A full-day summit bringing together technology executives to discuss innovation, AI strategy, and digital transformation. Includes keynote sessions, panel discussions, and networking lunch.",
            ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800",
            Price = 249.00m,
            // price = $249.00,
            Capacity = 300,
            RegisteredCount = 214
        },
        new EventItem
        {
            Id = 2,
            Name = "Autumn Garden Wedding Showcase",
            Date = new DateTime(2026, 9, 20, 11, 0, 0),
            Location = "Riverstone Gardens, Hamilton",
            Category = "Social",
            Description = "Explore the season's finest wedding vendors, florists, and caterers in a beautifully staged garden setting. Complimentary tastings and styling consultations available.",
            ImageUrl = "https://images.unsplash.com/photo-1519741497674-611481863552?w=800",
            Price = 25.00m,
            Capacity = 150,
            RegisteredCount = 98
        },
        new EventItem
        {
            Id = 3,
            Name = "Startup Founders Networking Night",
            Date = new DateTime(2026, 7, 18, 18, 30, 0),
            Location = "The Loft on King, Toronto",
            Category = "Corporate",
            Description = "An evening of casual networking for founders, investors, and operators. Light appetizers, open bar, and structured icebreaker rounds.",
            ImageUrl = "https://images.unsplash.com/photo-1511578314322-379afb476865?w=800",
            Price = 0.00m,
            Capacity = 120,
            RegisteredCount = 120
        },
        new EventItem
        {
            Id = 4,
            Name = "Charity Gala for Youth Education",
            Date = new DateTime(2026, 10, 3, 19, 0, 0),
            Location = "Grand Ballroom, Fairmont Royal York",
            Category = "Social",
            Description = "A black-tie evening featuring dinner, live auction, and performances, with proceeds supporting youth literacy programs across Ontario.",
            ImageUrl = "https://images.unsplash.com/photo-1519671482749-fd09be7ccebf?w=800",
            Price = 175.00m,
            Capacity = 400,
            RegisteredCount = 267
        },
        new EventItem
        {
            Id = 5,
            Name = "Quarterly Sales & Strategy Offsite",
            Date = new DateTime(2026, 7, 29, 8, 30, 0),
            Location = "Blue Mountain Resort, Collingwood",
            Category = "Corporate",
            Description = "Two-day offsite for regional sales teams covering Q4 strategy, workshops, and team-building activities.",
            ImageUrl = "https://images.unsplash.com/photo-1531482615713-2afd69097998?w=800",
            Price = 0.00m,
            Capacity = 80,
            RegisteredCount = 52
        },
        new EventItem
        {
            Id = 6,
            Name = "Summer Rooftop Music Social",
            Date = new DateTime(2026, 8, 8, 17, 0, 0),
            Location = "Skyline Terrace, Toronto",
            Category = "Social",
            Description = "Live acoustic sets, food trucks, and skyline views. A relaxed evening social open to the public.",
            ImageUrl = "https://images.unsplash.com/photo-1493225457124-a3eb161ffa5f?w=800",
            Price = 15.00m,
            Capacity = 200,
            RegisteredCount = 143
        }
    };

    private readonly List<Registration> _registrations = new();

    public Task<List<EventItem>> GetEventsAsync() => Task.FromResult(_events.OrderBy(e => e.Date).ToList());

    public List<EventItem> GetAllEvents() => _events.OrderBy(e => e.Date).ToList();

    public Task<EventItem?> GetEventByIdAsync(int id) =>
        Task.FromResult(_events.FirstOrDefault(e => e.Id == id));

    public Task<List<string>> GetCategoriesAsync() =>
        Task.FromResult(_events.Select(e => e.Category).Distinct().OrderBy(c => c).ToList());

    public Task<bool> RegisterAsync(Registration registration)
    {
        var evt = _events.FirstOrDefault(e => e.Id == registration.EventId);
        if (evt is null || evt.IsFull) return Task.FromResult(false);

        evt.RegisteredCount += registration.TicketCount;
        _registrations.Add(registration);
        return Task.FromResult(true);
    }
}
