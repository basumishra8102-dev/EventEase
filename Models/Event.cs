
namespace EventEase.Models;

public class Event
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Today;

    public string Location { get; set; } = "";

    public string Description { get; set; } = "";

    public int Capacity { get; set; } = 100;

    public int RegisteredCount { get; set; }

    public int AvailableSeats => Capacity - RegisteredCount;
}
