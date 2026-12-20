using System.ComponentModel.DataAnnotations;

namespace EventAttendanceApp.Models;

/// <summary>
/// An event in the catalog. Kept deliberately small so the whole app runs in memory.
/// </summary>
public class EventItem
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(400)]
    public string Description { get; set; } = string.Empty;

    public DateTime StartsAt { get; set; }

    [Required, StringLength(120)]
    public string Location { get; set; } = string.Empty;

    [Range(1, 500)]
    public int Capacity { get; set; } = 50;

    [Required, StringLength(40)]
    public string Category { get; set; } = "General";

    [StringLength(80)]
    public string Organizer { get; set; } = "Event Team";
}
