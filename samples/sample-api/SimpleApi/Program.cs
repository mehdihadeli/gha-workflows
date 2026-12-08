using SimpleApi;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new HealthStatus("Healthy")));

app.MapGet("/weatherforecast", () =>
{
    var forecasts = Enumerable
        .Range(1, 5)
        .Select(index => new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            WeatherSummaries.Pick(Random.Shared)
        ))
        .ToArray();

    return Results.Ok(forecasts);
});

app.Run();
