namespace BankFlow.Api.BackgroundJobs;

public sealed class ScheduledTransferSweepService : BackgroundService
{
    private readonly ILogger<ScheduledTransferSweepService> _logger;

    public ScheduledTransferSweepService(ILogger<ScheduledTransferSweepService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Scheduled transfer sweep service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Scheduled transfer sweep heartbeat at {UtcNow}.", DateTime.UtcNow);
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}