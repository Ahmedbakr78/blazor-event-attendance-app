# Blazor Event Attendance App

A peer-reviewed project for **Blazor for Front-End Development** (Coursera · Microsoft Front-End Development).

An event catalog and attendance tracker built with **.NET 8 Blazor Web App** using **Interactive Server** rendering. It demonstrates reusable components with two-way binding, routing (including route parameters and a NotFound page), form validation, scoped session state and an in-memory attendance tracker.

> No database is required. Events and attendance live in memory in `EventService` for the lifetime of the server process, and the current user session lives in a scoped `SessionService` for one browser circuit.

---

## Overview

| Item | Value |
| --- | --- |
| Framework | .NET 8 · Blazor Web App (Interactive Server) |
| UI | Bootstrap 5 (ships with the Blazor template) |
| Persistence | In-memory services (no database) |
| Entry point | `Program.cs` |
| Root component | `Components/App.razor` |

The app has four main flows:

1. **Browse events** – a grid of reusable Event Cards with selection and seat pickers.
2. **View an event** – details page reached through `/event/{id}`.
3. **Register** – a validated registration form that creates a session and a booking.
4. **Track attendance** – add, check in and remove attendees per event.

---

## Features

- **Event Card component** with typed parameters and **two-way binding** (`@bind-IsSelected`, `@bind-Seats`).
- **Routing** with `NavLink` navigation, a route parameter page (`/event/{Id:int}`), an optional route parameter (`/register/{EventId:int}`) and a **NotFound** page.
- **Input validation** with DataAnnotations, a custom validation attribute and extra business rules.
- **Session state** in a scoped service shared by the nav menu, home page and forms.
- **Attendance tracker** that adds/removes attendees per event, with capacity tracking and a progress bar.
- **Registration form** that updates both the session and the attendance store.

---

## Event Card & two-way data binding

`Components/EventCard.razor` is a reusable component with these parameters:

| Parameter | Type | Direction |
| --- | --- | --- |
| `Event` | `EventItem` | one-way (required) |
| `IsSelected` / `IsSelectedChanged` | `bool` / `EventCallback<bool>` | **two-way** |
| `Seats` / `SeatsChanged` | `int` / `EventCallback<int>` | **two-way** |
| `AttendeeCount` | `int` | one-way |
| `OnRegister` | `EventCallback<EventItem>` | event |

The parent page uses the framework's `@bind-<Parameter>` syntax:

```razor
<EventCard Event="evt"
           @bind-IsSelected="_selected[evt.Id]"
           @bind-Seats="_seats[evt.Id]"
           AttendeeCount="EventService.GetAttendeeCount(evt.Id)"
           OnRegister="GoToRegister" />
```

Inside the card, the checkbox and number input raise the matching `EventCallback`, for example:

```csharp
private Task OnSeatsChanged(ChangeEventArgs args)
{
    var parsed = int.TryParse(args.Value?.ToString(), out var seats) ? Math.Clamp(seats, 1, 5) : Seats;
    return SeatsChanged.InvokeAsync(parsed);
}
```

Blazor wires `@bind-Seats` to `Seats` + `SeatsChanged`, so the parent dictionary is updated and both components re-render. The selection summary at the top of `/events` updates live as a result.

---

## Routing

| Route | Component | Notes |
| --- | --- | --- |
| `/` | `Home.razor` | Dashboard and session summary |
| `/events` | `Events.razor` | Event Card grid |
| `/event/{Id:int}` | `EventDetails.razor` | Route parameter with an `int` constraint |
| `/register` | `Register.razor` | Registration form |
| `/register/{EventId:int}` | `Register.razor` | Same page, event preselected |
| `/attendance` | `Attendance.razor` | Attendance tracker |
| `/not-found` | `NotFound.razor` | Friendly 404 page |
| anything else | Router `NotFound` fragment | Client-side navigation to unknown URLs |

Routing behaviour that was implemented and verified:

- **Route constraints** – `/event/{Id:int}` only matches integers. `/event/abc` is treated as an unknown URL.
- **NotFound page** – `Routes.razor` renders `NotFound` in the Router's `<NotFound>` fragment. In addition, `Program.cs` uses `UseStatusCodePagesWithReExecute("/not-found")` so a deep link to an unknown URL returns **HTTP 404 with the friendly page** instead of an empty response.
- **Invalid entity id** – `/event/999` matches the route but no event exists, so `EventDetails` renders the same `NotFound` component with an explanatory message.
- **NavLink** – the Home link uses `Match="NavLinkMatch.All"` so it is only active on `/`; other links are active for their sub-paths.
- **Parameter changes** – `EventDetails` loads data in `OnParametersSet` (not `OnInitialized`) so navigating from `/event/1` to `/event/2` reuses the component correctly.

### Routing bugs found and fixed

1. **Relative links broke on nested pages.** `href="events"` from `/event/1` resolves to `/event/events`. All internal links are now root-relative (`/events`, `/event/{id}`, ...).
2. **Empty server 404s.** Unmatched URLs initially returned an empty body. The status-code page re-execute now renders the NotFound page while keeping the 404 status.
3. **Stale details page.** Loading the event in `OnInitialized` left the old event on screen when only the route parameter changed. Moved to `OnParametersSet`.
4. **Antiforgery ordering.** The status-code re-execute originally ran after `UseAntiforgery`, which made the re-executed endpoint throw. It now runs before it.

---

## Validation

The registration form (`Register.razor`) uses `EditForm`, `DataAnnotationsValidator`, `ValidationSummary` and a `ValidationMessage` per field.

`Models/Registration.cs` declares:

- `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range(1, 5)]` for the standard rules.
- A **custom attribute**, `MustBeTrueAttribute`, for the "I accept the code of conduct" checkbox.
- **Business rules** checked on submit: the event must exist, the email must not already be registered for that event, and enough seats must remain.

The attendance form uses **manual validation** (name, email shape, seat range, remaining capacity) and shows inline alerts, which shows both approaches side by side.

---

## State management

`Services/SessionService.cs` is registered as **scoped** in `Program.cs`:

```csharp
builder.Services.AddSingleton<EventService>(); // shared in-memory data
builder.Services.AddScoped<SessionService>();  // one per browser circuit
```

It stores the current user, their registrations and the seats booked. It exposes a `Changed` event; `NavMenu` subscribes in `OnInitialized`, refreshes with `InvokeAsync(StateHasChanged)` and unsubscribes in `Dispose`. That keeps the sidebar session badge in sync with the registration form without any JavaScript.

`EventService` is a **singleton**, so attendance survives page navigation and is shared by all circuits while the server runs. Its mutating methods are guarded by a lock.

---

## Attendance Tracker

The `/attendance` page lets you:

- pick an event from a dropdown;
- see seats taken vs. capacity (progress bar that turns warning/danger as it fills);
- add an attendee with name, email and seats (manual validation);
- check in the current session user with one click;
- remove an attendee from the table.

All changes are persisted in memory by `EventService` (`AddAttendee`, `RemoveAttendee`, `GetAttendees`, `RemainingSeats`). Seeded attendees are added on startup so the page is not empty on first run.

---

## How Copilot Assisted

AI pair-programming was used step by step, with every suggestion reviewed, built and tested.

| Step | Prompt | Outcome |
| --- | --- | --- |
| **1. Generate code** | "Scaffold a .NET 8 Blazor Web App for an event attendance project with an event card component." | Used `dotnet new blazor` as a starting point, then replaced the Counter/Weather sample pages with the event domain (`EventItem`, `Attendee`, `Registration`). |
| **2. Event Card** | "Create an EventCard component with parameters and two-way binding using EventCallback." | Generated the `IsSelected`/`IsSelectedChanged` and `Seats`/`SeatsChanged` pairs and the `@bind-...` usage on the Events page. Reviewed the generated `OnSeatsChanged` parser and added clamping and a fallback value. |
| **3. Debug routing** | "Why do links break on nested routes and why is the 404 page empty?" | Traced the relative-link bug (`/event/events`), switched to root-relative links, moved details loading to `OnParametersSet`, added `UseStatusCodePagesWithReExecute` for deep-link 404s and fixed the antiforgery middleware ordering error that followed. |
| **4. Optimize / robustness** | "Add validation to the registration form and handle unknown event ids." | Produced the DataAnnotations model, the custom `MustBeTrue` attribute, the duplicate-email/capacity checks and the inline NotFound handling for `/event/999`. |
| **5. Add features** | "Add a scoped session service and an attendance tracker with add/remove." | Produced `SessionService` + `EventService`, the `Changed` event pattern for the nav menu, the registration success flow and the attendance table with a capacity bar. |
| **6. Polish** | "Review the app for warnings and dead ends." | Removed template pages, fixed the remaining routing edge cases, and the final `dotnet build` reports **0 warnings, 0 errors**. |

All generated code was checked with `dotnet build`, and every route (`/`, `/events`, `/event/1`, `/event/999`, `/register`, `/register/2`, `/attendance`, `/not-found` and an unknown URL) was requested and verified.

---

## Project structure

```
EventAttendanceApp.csproj
Program.cs                        # DI + middleware + Blazor endpoints
Components/
  App.razor                       # Root document, InteractiveServer render mode
  Routes.razor                    # Router + NotFound fragment
  _Imports.razor                  # Shared usings
  EventCard.razor                 # Reusable card with two-way binding
  Layout/
    MainLayout.razor
    NavMenu.razor                 # NavLinks + live session badge
  Pages/
    Home.razor                    # /
    Events.razor                  # /events
    EventDetails.razor            # /event/{Id:int}
    Register.razor                # /register and /register/{EventId:int}
    Attendance.razor              # /attendance
    NotFound.razor                # /not-found (+ reused inline)
    Error.razor                   # Unhandled exception page
Models/
  EventItem.cs
  Registration.cs
  Attendee.cs
  Validation/MustBeTrueAttribute.cs
Services/
  EventService.cs                 # In-memory events + attendance (singleton)
  SessionService.cs               # Per-circuit user session (scoped)
wwwroot/                          # Bootstrap, app.css, favicon
```

---

## Running the app

```bash
# Requires the .NET 8 SDK
dotnet restore
dotnet build
dotnet run
```

Then open the URL printed by Kestrel (for example `http://localhost:5150`).

Useful routes: `/events`, `/event/1`, `/event/999` (NotFound), `/register`, `/attendance`, `/does-not-exist` (404 page).

---

## Rubric checklist

| Rubric item | Where |
| --- | --- |
| GitHub repository | This repository |
| Copilot-generated Event Card with fields + two-way binding | `Components/EventCard.razor`, used in `Components/Pages/Events.razor` |
| Routing implemented and debugged | `Components/Routes.razor`, `Components/Pages/EventDetails.razor`, `Components/Pages/Register.razor`, `Program.cs` (see *Routing bugs found and fixed*) |
| Optimized app: input validation, routing errors | `Models/Registration.cs`, `Models/Validation/MustBeTrueAttribute.cs`, `Components/Pages/Register.razor`, `Components/Pages/NotFound.razor`, `Components/Pages/Attendance.razor` |
| Advanced: registration form with validation | `Components/Pages/Register.razor` |
| Advanced: session state management | `Services/SessionService.cs`, `Components/Layout/NavMenu.razor` |
| Advanced: attendance tracker | `Services/EventService.cs`, `Components/Pages/Attendance.razor` |
| Summary of Copilot assistance | *How Copilot Assisted* above |
