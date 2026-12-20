using EventAttendanceApp.Models;

namespace EventAttendanceApp.Services;

/// <summary>
/// Scoped service that holds the current user and their registrations for one
/// Blazor Server circuit (one browser session). Components can subscribe to
/// <see cref="Changed"/> to refresh when the session state is updated.
/// </summary>
public class SessionService
{
    private readonly List<Registration> _registrations = [];

    public string? UserName { get; private set; }
    public string? UserEmail { get; private set; }

    public bool IsSignedIn => !string.IsNullOrWhiteSpace(UserName);

    public IReadOnlyList<Registration> Registrations => _registrations;

    public int TotalSeats => _registrations.Sum(r => r.Seats);

    /// <summary>Raised whenever the session changes, so the nav menu can re-render.</summary>
    public event Action? Changed;

    public void SignIn(string name, string email)
    {
        UserName = name.Trim();
        UserEmail = email.Trim();
        NotifyChanged();
    }

    public void SignOut()
    {
        UserName = null;
        UserEmail = null;
        _registrations.Clear();
        NotifyChanged();
    }

    public bool IsRegistered(int eventId) => _registrations.Any(r => r.EventId == eventId);

    public int SeatsFor(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).Sum(r => r.Seats);

    public void AddRegistration(Registration registration)
    {
        _registrations.Add(registration);
        SignIn(registration.AttendeeName, registration.Email);
    }

    public bool RemoveRegistration(int eventId)
    {
        var removed = _registrations.RemoveAll(r => r.EventId == eventId) > 0;
        if (removed)
        {
            NotifyChanged();
        }

        return removed;
    }

    private void NotifyChanged() => Changed?.Invoke();
}
