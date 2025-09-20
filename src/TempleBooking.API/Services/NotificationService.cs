using Microsoft.AspNetCore.SignalR;
using TempleBooking.API.Hubs;

namespace TempleBooking.API.Services
{
    public interface INotificationService
    {
        Task SendBookingConfirmationAsync(string userId, string userEmail, string userName, BookingEmailData bookingData);
        Task SendBookingReminderAsync(string userId, string userEmail, string userName, BookingEmailData bookingData);
        Task SendBookingCancellationAsync(string userId, string userEmail, string userName, BookingEmailData bookingData);
        Task SendSystemNotificationAsync(string message);
        Task SendUserNotificationAsync(string userId, string title, string message, string type = "info");
        Task SendWelcomeNotificationAsync(string userId, string userEmail, string userName);
    }

    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IEmailService _emailService;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IHubContext<NotificationHub> hubContext, 
            IEmailService emailService,
            ILogger<NotificationService> logger)
        {
            _hubContext = hubContext;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task SendBookingConfirmationAsync(string userId, string userEmail, string userName, BookingEmailData bookingData)
        {
            try
            {
                // Send real-time notification via SignalR
                var notification = new
                {
                    Title = "Booking Confirmed",
                    Message = $"Your booking for {bookingData.ServiceName} on {bookingData.BookingDate:MMM dd, yyyy} has been confirmed!",
                    Type = "success",
                    Timestamp = DateTime.UtcNow
                };

                await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notification);

                // Send email notification
                await _emailService.SendBookingConfirmationEmailAsync(userEmail, userName, bookingData);

                _logger.LogInformation($"Booking confirmation sent to user {userId} via SignalR and email");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send booking confirmation to user {userId}");
                throw;
            }
        }

        public async Task SendBookingReminderAsync(string userId, string userEmail, string userName, BookingEmailData bookingData)
        {
            try
            {
                // Send real-time notification via SignalR
                var notification = new
                {
                    Title = "Booking Reminder",
                    Message = $"Reminder: You have a booking for {bookingData.ServiceName} tomorrow at {bookingData.BookingTime}",
                    Type = "warning",
                    Timestamp = DateTime.UtcNow
                };

                await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notification);

                // Send email reminder
                await _emailService.SendBookingReminderEmailAsync(userEmail, userName, bookingData);

                _logger.LogInformation($"Booking reminder sent to user {userId} via SignalR and email");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send booking reminder to user {userId}");
                throw;
            }
        }

        public async Task SendBookingCancellationAsync(string userId, string userEmail, string userName, BookingEmailData bookingData)
        {
            try
            {
                // Send real-time notification via SignalR
                var notification = new
                {
                    Title = "Booking Cancelled",
                    Message = $"Your booking for {bookingData.ServiceName} on {bookingData.BookingDate:MMM dd, yyyy} has been cancelled",
                    Type = "info",
                    Timestamp = DateTime.UtcNow
                };

                await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notification);

                // Send email notification
                await _emailService.SendBookingCancellationEmailAsync(userEmail, userName, bookingData);

                _logger.LogInformation($"Booking cancellation sent to user {userId} via SignalR and email");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send booking cancellation to user {userId}");
                throw;
            }
        }

        public async Task SendWelcomeNotificationAsync(string userId, string userEmail, string userName)
        {
            try
            {
                // Send real-time notification via SignalR
                var notification = new
                {
                    Title = "Welcome to Temple Booking System!",
                    Message = "Thank you for joining us. Start exploring our services and book your first temple visit.",
                    Type = "success",
                    Timestamp = DateTime.UtcNow
                };

                await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notification);

                // Send welcome email
                await _emailService.SendWelcomeEmailAsync(userEmail, userName);

                _logger.LogInformation($"Welcome notification sent to user {userId} via SignalR and email");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send welcome notification to user {userId}");
                throw;
            }
        }

        public async Task SendSystemNotificationAsync(string message)
        {
            var notification = new
            {
                Title = "System Notification",
                Message = message,
                Type = "info",
                Timestamp = DateTime.UtcNow
            };

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
            _logger.LogInformation("System notification sent to all users");
        }

        public async Task SendUserNotificationAsync(string userId, string title, string message, string type = "info")
        {
            var notification = new
            {
                Title = title,
                Message = message,
                Type = type,
                Timestamp = DateTime.UtcNow
            };

            await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notification);
            _logger.LogInformation($"Notification sent to user {userId}: {title}");
        }
    }
}