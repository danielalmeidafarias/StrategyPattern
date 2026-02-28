using Microsoft.Extensions.Hosting;
using StrategyPattern.features.send_notification;

public class NotificationWorker : BackgroundService
{
    private readonly SendNotificationUseCase _useCase;

    public NotificationWorker(SendNotificationUseCase useCase)
    {
        _useCase = useCase;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await _useCase.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}