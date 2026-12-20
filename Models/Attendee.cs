namespace EventAttendanceApp.Models;

/// <summary>
/// A person checked in to an event. Stored in memory by <see cref="Services.EventService"/>.
/// </summary>
public class Attendee
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Seats { get; set; } = 1;
    public DateTime CheckedInAt { get; set; } = DateTime.Now;
}
