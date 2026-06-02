using AuctionService.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AuctionService.Infrastructure.BackgroundServices;

public class OutboxProcessorBackgroundService
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<
        OutboxProcessorBackgroundService> _logger;

    public OutboxProcessorBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxProcessorBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope =
                _scopeFactory.CreateScope();

            var context =
                scope.ServiceProvider
                    .GetRequiredService<AuctionDbContext>();


            var messages =
                await context.OutboxMessages
                    .Where(x => x.ProcessedUtc == null)
                    .ToListAsync(stoppingToken);


            foreach (var message in messages)
            {
                _logger.LogInformation(
                    "Processing outbox message {Type}",
                    message.Type);

                message.ProcessedUtc =
                    DateTime.UtcNow;
            }

            await context.SaveChangesAsync(
                stoppingToken);

            await Task.Delay(
                5000,
                stoppingToken);
        }
    }
}