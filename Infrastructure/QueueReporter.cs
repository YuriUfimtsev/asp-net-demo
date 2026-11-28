using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Helpdesk;

public sealed class QueueReportOptions
{
    public int IntervalSeconds { get; set; } = 15;
}

public sealed class QueueReporter(IServiceScopeFactory scopes, IOptionsMonitor<QueueReportOptions> options,
    ILogger<QueueReporter> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var seconds = Math.Clamp(options.CurrentValue.IntervalSeconds, 1, 300);
            await using (var scope = scopes.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<HelpdeskDb>();
                var count = await db.Tickets.CountAsync(t => !t.IsClosed, stoppingToken);
                logger.LogInformation("Open tickets: {Count}. Next report in {Seconds}s", count, seconds);
            }
            await Task.Delay(TimeSpan.FromSeconds(seconds), stoppingToken);
        }
    }
}
