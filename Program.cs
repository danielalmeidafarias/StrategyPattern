using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StrategyPattern.features.send_notification;
using StrategyPattern.features.send_notification.concrete_strategies;
using StrategyPattern.features.send_notification.strategy;

SQLitePCL.Batteries.Init();

await Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddSingleton<EmailNotificationStrategy>();
        services.AddSingleton<SMSNotificationStrategy>();
        services.AddSingleton<WhatsAppSendNotificationStrategy>();

        services.AddSingleton<INotificationRepository, NotificationRepositorySQLite>();

        services.AddSingleton<INotificationStrategyFactory>(provider =>
        {
            var strategies = new Dictionary<string, INotificationStrategy>
            {
                { "email", provider.GetRequiredService<EmailNotificationStrategy>() },
                { "sms", provider.GetRequiredService<SMSNotificationStrategy>() },
                { "whatsapp", provider.GetRequiredService<WhatsAppSendNotificationStrategy>() }
            };

            return new NotificationStrategyFactory(strategies);
        });

        services.AddSingleton<SendNotificationUseCase>();
        services.AddHostedService<NotificationWorker>();
    })
    .RunConsoleAsync();