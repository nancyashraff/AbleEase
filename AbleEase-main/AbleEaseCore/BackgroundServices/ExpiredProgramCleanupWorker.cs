using AbleEaseCore.IServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class ExpiredProgramCleanupWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ExpiredProgramCleanupWorker> _logger;

    public ExpiredProgramCleanupWorker(IServiceProvider serviceProvider, ILogger<ExpiredProgramCleanupWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ExpiredProgramCleanupWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var cleanupService = scope.ServiceProvider.GetRequiredService<IProgramCleanupService>();
                await cleanupService.DeleteExpiredProgramsAsync();
                _logger.LogInformation("Expired programs cleaned up successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning expired programs.");
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken); // run daily
        }
    }
}
