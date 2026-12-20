using EventAttendanceApp.Models;

namespace EventAttendanceApp.Services;

/// <summary>
/// In-memory event catalog and attendance store.
/// Registered as a singleton so attendance survives navigation and multiple circuits
/// for the lifetime of the server process (no database required for this project).
/// </summary>
public class EventService
{
    private readonly object _gate = new();
    private readonly List<EventItem> _events;
    private readonly Dictionary<int, List<Attendee>> _attendance = new();
    private int _nextAttendeeId = 1;

    public EventService()
    {
        var today = DateTime.Today;

        _events =
        [
            new EventItem
            {
                Id = 1,
                Title = "Intro to Blazor Components",
                Description = "Build your first reusable component and learn how parameters and EventCallback enable two-way binding.",
                StartsAt = today.AddDays(3).AddHours(18),
                Location = "Online - Teams",
                Capacity = 40,
                Category = "Workshop",
                Organizer = "Front-End Guild"
            },
            new EventItem
            {
                Id = 2,
                Title = "Routing Deep Dive",
                Description = "Route parameters, constraints, NavLink matching and what happens when a URL does not match anything.",
                StartsAt = today.AddDays(7).AddHours(17),
                Location = "Campus Hall B",
                Capacity = 60,
                Category = "Talk",
                Organizer = "Ahmed Bakr"
            },
            new EventItem
            {
                Id = 3,
                Title = "Forms, Validation & Accessibility",
                Description = "EditForm, DataAnnotationsValidator, custom validation attributes and accessible error messages.",
                StartsAt = today.AddDays(10).AddHours(16),
                Location = "Online - Meet",
                Capacity = 30,
                Category = "Workshop",
                Organizer = "Accessibility Team"
            },
            new EventItem
            {
                Id = 4,
                Title = "State Management in Blazor",
                Description = "Scoped services, cascading values and event-driven state updates across components.",
                StartsAt = today.AddDays(14).AddHours(19),
                Location = "Campus Hall A",
                Capacity = 80,
                Category = "Talk",
                Organizer = "Ahmed Bakr"
            },
            new EventItem
            {
                Id = 5,
                Title = "Performance Tuning Clinic",
                Description = "Avoid unnecessary renders, use @key, and measure before you optimize. Bring a slow component!",
                StartsAt = today.AddDays(18).AddHours(15),
                Location = "Online - Teams",
                Capacity = 25,
                Category = "Clinic",
                Organizer = "Front-End Guild"
            },
            new EventItem
            {
                Id = 6,
                Title = "Demo Night: Student Projects",
                Description = "Students present their Blazor projects and get peer feedback before submitting on Coursera.",
                StartsAt = today.AddDays(24).AddHours(18),
                Location = "Campus Auditorium",
                Capacity = 120,
                Category = "Showcase",
                Organizer = "Student Chapter"
            }
        ];

        foreach (var evt in _events)
        {
            _attendance[evt.Id] = [];
        }

        // Seed a few attendees so the tracker is not empty on first run.
        AddAttendee(1, "Mona Salah", "mona@example.com", seats: 1);
        AddAttendee(1, "Omar Adel", "omar@example.com", seats: 2);
        AddAttendee(2, "Sara Ibrahim", "sara@example.com", seats: 1);
        AddAttendee(4, "Youssef Hany", "youssef@example.com", seats: 3);
    }

    public IReadOnlyList<EventItem> GetEvents()
    {
        lock (_gate)
        {
            return _events.ToList();
        }
    }

    public EventItem? GetEvent(int id)
    {
        lock (_gate)
        {
            return _events.FirstOrDefault(e => e.Id == id);
        }
    }

    public IReadOnlyList<Attendee> GetAttendees(int eventId)
    {
        lock (_gate)
        {
            return _attendance.TryGetValue(eventId, out var list) ? list.ToList() : [];
        }
    }

    public int GetAttendeeCount(int eventId)
    {
        lock (_gate)
        {
            return _attendance.TryGetValue(eventId, out var list) ? list.Count : 0;
        }
    }

    public int GetSeatsTaken(int eventId)
    {
        lock (_gate)
        {
            return _attendance.TryGetValue(eventId, out var list) ? list.Sum(a => a.Seats) : 0;
        }
    }

    public int RemainingSeats(int eventId)
    {
        lock (_gate)
        {
            var capacity = _events.FirstOrDefault(e => e.Id == eventId)?.Capacity ?? 0;
            var taken = _attendance.TryGetValue(eventId, out var list) ? list.Sum(a => a.Seats) : 0;
            return Math.Max(0, capacity - taken);
        }
    }

    /// <summary>
    /// Adds an attendee if the event exists and enough seats remain. Returns null when it fails.
    /// </summary>
    public Attendee? AddAttendee(int eventId, string name, string email, int seats = 1)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || seats < 1)
        {
            return null;
        }

        lock (_gate)
        {
            var evt = _events.FirstOrDefault(e => e.Id == eventId);
            if (evt is null)
            {
                return null;
            }

            var list = _attendance[eventId];
            if (list.Sum(a => a.Seats) + seats > evt.Capacity)
            {
                return null;
            }

            var attendee = new Attendee
            {
                Id = _nextAttendeeId++,
                EventId = eventId,
                Name = name.Trim(),
                Email = email.Trim(),
                Seats = seats,
                CheckedInAt = DateTime.Now
            };
            list.Add(attendee);
            return attendee;
        }
    }

    public bool RemoveAttendee(int eventId, int attendeeId)
    {
        lock (_gate)
        {
            return _attendance.TryGetValue(eventId, out var list) &&
                   list.RemoveAll(a => a.Id == attendeeId) > 0;
        }
    }

    public int TotalAttendees()
    {
        lock (_gate)
        {
            return _attendance.Values.Sum(list => list.Count);
        }
    }
}
