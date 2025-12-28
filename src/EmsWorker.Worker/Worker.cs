using EmsWorker.Application.Handlers;

namespace EmsWorker.Worker;

public class Worker : BackgroundService
{
    private readonly ProcessOutboxMessageHandler _handler;
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;

    public Worker(
        ProcessOutboxMessageHandler handler,
        ILogger<Worker> logger,
        IConfiguration configuration)
    {
        _handler = handler;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var pollingInterval = _configuration.GetValue<int>("Worker:PollingIntervalSeconds", 5);
        var interval = TimeSpan.FromSeconds(pollingInterval);

        _logger.LogInformation("Outbox message processor worker started. Polling interval: {Interval} seconds", pollingInterval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _handler.ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing outbox messages");
            }

            await Task.Delay(interval, stoppingToken);
        }

        _logger.LogInformation("Outbox message processor worker stopped");
    }
}
