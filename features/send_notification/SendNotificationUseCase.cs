using StrategyPattern.features.send_notification.strategy;
using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPattern.features.send_notification
{
    public class SendNotificationUseCase(INotificationRepository notificationRepository, INotificationStrategyFactory notificationStrategyFactory)
    {
        private readonly INotificationRepository notificationRepository = notificationRepository;
        private readonly INotificationStrategyFactory _notificationStrategyFactory = notificationStrategyFactory;

        public async Task Execute() {

            List<Notification> notifications = notificationRepository.GetNotifications();

            await Parallel.ForEachAsync(notifications, async (notification, cancellationToken) =>
            {
                INotificationStrategy notificationStrategy = _notificationStrategyFactory.GetNotificationStrategy(notification.Channel);
                await notificationStrategy.SendNotificationAsync(notification.Message);
            });
        }   
    }
}
