var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new {
    App = "hotel-reservation-suite-dotnet-api-v50",
    Category = "Hotel Booking & Reservation Engine",
    Tech = "C# / .NET 8 Web API",
    Status = "Online"
});

app.Run();
