using Kalender2025.Hubs;
using Kalender2025.Services;
using Microsoft.AspNetCore.SignalR;
using Moq;
using Xunit;

namespace Kalender2025.TEST
{
    public class NotificationServiceTests
    {
        private readonly Mock<IHubContext<NotificationHub>> _hubContextMock;
        private readonly NotificationService _notificationService;

        public NotificationServiceTests()
        {
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(x => x["NotificationSettings:FromEmail"]).Returns("kalender@dindomene.no");
            configMock.Setup(x => x["NotificationSettings:FromName"]).Returns("Kalender2025");
            configMock.Setup(x => x["NotificationSettings:SmtpServer"]).Returns("smtp.test.com");
            configMock.Setup(x => x["NotificationSettings:SmtpPort"]).Returns("587");
            configMock.Setup(x => x["NotificationSettings:SmtpUser"]).Returns("smtpuser");
            configMock.Setup(x => x["NotificationSettings:SmtpPass"]).Returns("smtppass");

            // Mock SignalR Hub
            _hubContextMock = new Mock<IHubContext<NotificationHub>>();
            var clientsMock = new Mock<IHubClients>();
            var clientProxyMock = new Mock<IClientProxy>();

            clientProxyMock.Setup(x => x.SendCoreAsync(
                It.IsAny<string>(),
                It.IsAny<object[]>(),
                It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            clientsMock.Setup(clients => clients.User(It.IsAny<string>()))
                       .Returns(clientProxyMock.Object);

            _hubContextMock.Setup(hub => hub.Clients)
                           .Returns(clientsMock.Object);

            _notificationService = new NotificationService(configMock.Object, _hubContextMock.Object);
        }

        [Fact]
        public async Task SendEmailNotificationAsync_Success()
        {
            // Arrange
            string recipient = "testuser@gmail.com";
            string subject = "Test E-post";
            string message = "Dette er en test";

            // Act & Assert (Bare sjekk at metoden kjører uten unntak)
            await _notificationService.SendEmailNotificationAsync(recipient, subject, message);
        }

        [Fact]
        public async Task SendRealtimeNotificationAsync_Success()
        {
            // Arrange
            string userId = "user123";
            string message = "Du har en ny melding!";

            // Act
            await _notificationService.SendRealtimeNotificationAsync(userId, message);

            // Assert
            _hubContextMock.Verify(hub => hub.Clients.User(userId).SendCoreAsync(
                "ReceiveNotification",
                It.Is<object[]>(o => o != null && (string)o[0] == message),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}