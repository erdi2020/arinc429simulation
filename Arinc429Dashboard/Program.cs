var builder = WebApplication.CreateBuilder(args);

// ✅ Register SignalR services
builder.Services.AddSignalR();

var app = builder.Build();

// ✅ Serve static files (like index.html)
app.UseDefaultFiles();
app.UseStaticFiles();

// ✅ Map the SignalR hub
app.MapHub<ArincHub>("/arincHub");

app.Run();
