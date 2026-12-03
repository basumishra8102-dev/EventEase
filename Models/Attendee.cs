
namespace EventEase.Models;

public class Attendee
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public int EventId { get; set; }

    public bool IsPresent { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}
