using CinemaBooking.Application.RepositoryContracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CinemaBooking.Infrastructure.BackgroundJobs;

public class ExpiredHoldsCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ExpiredHoldsCleanupService> _logger;

    public ExpiredHoldsCleanupService(IServiceScopeFactory serviceScopeFactory,
    ILogger<ExpiredHoldsCleanupService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var seatHoldRepository = scope.ServiceProvider.GetRequiredService<ISeatHoldRepository>();
                int count = await seatHoldRepository.ExpireHolds(DateTime.UtcNow, stoppingToken);
                if (count > 0)
                {
                    _logger.LogInformation("Expired {Count} holds", count);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Cleaning up expired holds failed");
            }
        }
    }
}

