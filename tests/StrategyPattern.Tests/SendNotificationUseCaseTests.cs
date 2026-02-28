using Moq;
using StrategyPattern.features.send_notification;
using StrategyPattern.features.send_notification.strategy;
using Xunit;

namespace StrategyPattern.Tests
{
    public class SendNotificationUseCaseTests
    {
        [Fact]
        public async Task Execute_ShouldCallStrategyForEveryNotification()
        {
            // Arrange
            var mockRepo = new Mock<INotificationRepository>();
            var mockFactory = new Mock<INotificationStrategyFactory>();
            var mockStrategyEmail = new Mock<INotificationStrategy>();
            var mockStrategySMS = new Mock<INotificationStrategy>();

            var notifications = new List<Notification>
            {
                new Notification("Msg 1", "email", 1),
                new Notification("Msg 2", "sms", 2),
                new Notification("Msg 3", "email", 3)
            };

            mockRepo.Setup(r => r.GetNotifications()).Returns(notifications);
            
            mockFactory.Setup(f => f.GetNotificationStrategy("email")).Returns(mockStrategyEmail.Object);
            mockFactory.Setup(f => f.GetNotificationStrategy("sms")).Returns(mockStrategySMS.Object);

            var useCase = new SendNotificationUseCase(mockRepo.Object, mockFactory.Object);

            // Act
            await useCase.Execute();

            // Assert
            mockRepo.Verify(r => r.GetNotifications(), Times.Once);
            mockFactory.Verify(f => f.GetNotificationStrategy("email"), Times.Exactly(2));
            mockFactory.Verify(f => f.GetNotificationStrategy("sms"), Times.Once);
            
            mockStrategyEmail.Verify(s => s.SendNotificationAsync("Msg 1"), Times.Once);
            mockStrategyEmail.Verify(s => s.SendNotificationAsync("Msg 3"), Times.Once);
            mockStrategySMS.Verify(s => s.SendNotificationAsync("Msg 2"), Times.Once);
        }
    }
}
