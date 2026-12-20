using EventAttendanceApp.Components;
using EventAttendanceApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// In-memory data store shared by every circuit (singleton).
builder.Services.AddSingleton<EventService>();

// Per-circuit user session (current user + registrations).
builder.Services.AddScoped<SessionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

// Unmatched URLs return an empty 404; re-execute them through the NotFound page
// while preserving the 404 status code. Must run before UseAntiforgery so the
// re-executed endpoint still sees the antiforgery middleware.
app.UseStatusCodePagesWithReExecute("/not-found");

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
