using System.ComponentModel.DataAnnotations;
using EventAttendanceApp.Models.Validation;

namespace EventAttendanceApp.Models;

/// <summary>
/// The registration form model. DataAnnotations drive the EditForm validation.
/// </summary>
public class Registration
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose an event.")]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Your name is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 60 characters.")]
    public string AttendeeName { get; set; } = string.Empty;

    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address, for example name@example.com.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "You can book between 1 and 5 seats.")]
    public int Seats { get; set; } = 1;

    [StringLength(200, ErrorMessage = "Notes must be 200 characters or fewer.")]
    public string? Notes { get; set; }

    [MustBeTrue(ErrorMessage = "You must accept the code of conduct to register.")]
    public bool AcceptedCodeOfConduct { get; set; }
}
