
using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private int nextAttendeeId = 1;

    public string? CurrentUser { get; private set; }

    public List<Event> Events { get; private set; } = new()
    {
        new Event
        {
            Id = 1,
            Name = "Technology Conference 2026",
            Date = new DateTime(2026, 12, 15),
            Location = "New Delhi",
            Description = "Explore the latest technology and innovations.",
            Capacity = 100
        },
        new Event
        {
            Id = 2,
            Name = "Web Development Workshop",
            Date = new DateTime(2026, 12, 20),
            Location = "Bangalore",
            Description = "Learn modern web development skills.",
            Capacity = 50
        },
        new Event
        {
            Id = 3,
            Name = "AI and Innovation Summit",
            Date = new DateTime(2026, 12, 25),
            Location = "Mumbai",
            Description = "Discover artificial intelligence trends.",
            Capacity = 80
        }
    };

    public List<Attendee> Attendees { get; private set; } = new();

    public void Login(string name)
    {
        CurrentUser = name;
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    public bool RegisterAttendee(
        string name, string email, int eventId)
    {
        var selectedEvent = Events.FirstOrDefault(
            e => e.Id == eventId);

        if (selectedEvent == null ||
            selectedEvent.AvailableSeats <= 0 ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        bool alreadyRegistered = Attendees.Any(
            a => a.EventId == eventId &&
                 a.Email.Equals(
                     email.Trim(),
                     StringComparison.OrdinalIgnoreCase));

        if (alreadyRegistered)
            return false;

        Attendees.Add(new Attendee
        {
            Id = nextAttendeeId++,
            Name = name.Trim(),
            Email = email.Trim(),
            EventId = eventId
        });

        selectedEvent.RegisteredCount++;

        CurrentUser = name.Trim();

        return true;
    }

    public void ToggleAttendance(int attendeeId)
    {
        var attendee = Attendees.FirstOrDefault(
            a => a.Id == attendeeId);

        if (attendee != null)
        {
            attendee.IsPresent = !attendee.IsPresent;
        }
    }

    public void UpdateEvent(Event updatedEvent)
    {
        var existing = Events.FirstOrDefault(
            e => e.Id == updatedEvent.Id);

        if (existing != null)
        {
            existing.Name = updatedEvent.Name;
            existing.Date = updatedEvent.Date;
            existing.Location = updatedEvent.Location;
            existing.Description = updatedEvent.Description;

            existing.Capacity = Math.Max(
                existing.RegisteredCount,
                updatedEvent.Capacity);
        }
    }
}
