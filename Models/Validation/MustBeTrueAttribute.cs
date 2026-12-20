using System.ComponentModel.DataAnnotations;

namespace EventAttendanceApp.Models.Validation;

/// <summary>
/// Custom DataAnnotations rule: the value must be the boolean <c>true</c>.
/// Used for the "I accept the code of conduct" checkbox.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class MustBeTrueAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is true;
}
