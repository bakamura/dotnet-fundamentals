namespace Api;

public sealed class Ticker(ILogger<Ticker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            logger.LogInformation("Tick {tick}", DateTime.UtcNow);
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
        }
    }
}

// public sealed class Ticker(ILogger<Ticker> logger, IServiceScopeFactory scopeFactory) : BackgroundService
// {
//     protected override async Task ExecuteAsync(CancellationToken ct)
//     {
//         while (!ct.IsCancellationRequested)
//         {
//             using var scope = scopeFactory.CreateScope();
//             var scoped = scope.ServiceProvider.GetRequiredService<ScopedId>();
//             logger.LogInformation("Tick {Id}", scoped.Id);
//             await Task.Delay(TimeSpan.FromSeconds(10), ct);
//         }
//     }
// }