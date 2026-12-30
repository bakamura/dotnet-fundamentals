using Api;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false); // dev matches prod
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<SingletonId>();
builder.Services.AddScoped<ScopedId>();
builder.Services.AddTransient<TransientId>();
builder.Services.Configure<GameOptions>(builder.Configuration.GetSection("Game"));
// builder.Services.AddHostedService<Ticker>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();

#region Phase 0

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.MapGet("/ids", (SingletonId s, ScopedId a, ScopedId b, TransientId c, TransientId d) =>
    new { s = s.Id, a = a.Id, b = b.Id, c = c.Id, d = d.Id });

// app.MapGet("/config", (IOptions<GameOptions> options, ILogger<Program> logger) =>
// {
//     logger.LogInformation("Config requested, MaxPlayers {MaxPlayers}", options.Value.MaxPlayers);
//     return options.Value;
// });

app.MapGet("/config", (IOptionsMonitor<GameOptions> options) => options.CurrentValue);

app.MapGet("/slow", async (ILogger<Program> logger, CancellationToken ct) =>
{
    logger.LogInformation("Started on thread {threadId}", Environment.CurrentManagedThreadId);
    await Task.Delay(TimeSpan.FromSeconds(10), ct);
    logger.LogInformation("Finished on thread {threadId}", Environment.CurrentManagedThreadId);
    return "done";
});

// Throws, used in an exercise about debugging breakpoints
app.MapGet("/debug/{n:int}", (int n) =>
{
    int total = 0;
    for (int i = 1; i <= n; i++)
        total += 100 / (n - i);
    return total;
});

app.MapGet("/secret", (IConfiguration config) => config["Demo:Key"]);

#endregion

#region Phase 1

app.MapPost("/min/echo", (EchoRequest echoRequest) => echoRequest);

app.MapGet("/min/echo/constrained/{id:int}", (int id) => id);

app.MapGet("/min/echo/unconstrained/{id}", (int id) => id);

#endregion

app.Run();
