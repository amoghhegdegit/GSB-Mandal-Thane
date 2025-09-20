using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;

namespace TempleBooking.API.Services
{
    public interface IEmailService
    {
        Task SendBookingConfirmationEmailAsync(string toEmail, string userName, BookingEmailData bookingData);
        Task SendBookingReminderEmailAsync(string toEmail, string userName, BookingEmailData bookingData);
        Task SendBookingCancellationEmailAsync(string toEmail, string userName, BookingEmailData bookingData);
        Task SendWelcomeEmailAsync(string toEmail, string userName);
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken);
        Task SendContactFormEmailAsync(ContactFormData contactData);
        Task SendSystemNotificationEmailAsync(string toEmail, string subject, string message);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendBookingConfirmationEmailAsync(string toEmail, string userName, BookingEmailData bookingData)
        {
            var subject = "Booking Confirmation - Temple Booking System";
            var body = GenerateBookingConfirmationTemplate(userName, bookingData);
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendBookingReminderEmailAsync(string toEmail, string userName, BookingEmailData bookingData)
        {
            var subject = "Booking Reminder - Temple Booking System";
            var body = GenerateBookingReminderTemplate(userName, bookingData);
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendBookingCancellationEmailAsync(string toEmail, string userName, BookingEmailData bookingData)
        {
            var subject = "Booking Cancellation - Temple Booking System";
            var body = GenerateBookingCancellationTemplate(userName, bookingData);
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "Welcome to Temple Booking System";
            var body = GenerateWelcomeTemplate(userName);
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken)
        {
            var subject = "Password Reset - Temple Booking System";
            var body = GeneratePasswordResetTemplate(userName, resetToken);
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendContactFormEmailAsync(ContactFormData contactData)
        {
            var subject = $"New Contact Form Submission from {contactData.Name}";
            var body = GenerateContactFormTemplate(contactData);
            await SendEmailAsync(_emailSettings.SupportEmail, subject, body);
        }

        public async Task SendSystemNotificationEmailAsync(string toEmail, string subject, string message)
        {
            var body = GenerateSystemNotificationTemplate(message);
            await SendEmailAsync(toEmail, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort);
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation($"Email sent successfully to {toEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {toEmail}");
                throw;
            }
        }

        private string GenerateBookingConfirmationTemplate(string userName, BookingEmailData bookingData)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .booking-details {{ background: white; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #667eea; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; }}
        .btn {{ display: inline-block; padding: 12px 24px; background: #667eea; color: white; text-decoration: none; border-radius: 5px; margin: 10px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🏛️ Booking Confirmed!</h1>
            <p>Your temple service booking has been successfully confirmed</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            <p>Thank you for booking with Temple Booking System. Your booking has been confirmed with the following details:</p>
            
            <div class='booking-details'>
                <h3>📋 Booking Details</h3>
                <p><strong>Service:</strong> {bookingData.ServiceName}</p>
                <p><strong>Date:</strong> {bookingData.BookingDate:dddd, MMMM dd, yyyy}</p>
                <p><strong>Time:</strong> {bookingData.BookingTime}</p>
                <p><strong>Duration:</strong> {bookingData.Duration} minutes</p>
                <p><strong>Price:</strong> ₹{bookingData.Price:N2}</p>
                <p><strong>Booking ID:</strong> {bookingData.BookingId}</p>
            </div>
            
            <h3>📝 Important Information</h3>
            <ul>
                <li>Please arrive 15 minutes before your scheduled time</li>
                <li>Bring a valid ID for verification</li>
                <li>Follow the temple dress code and guidelines</li>
                <li>You will receive a reminder 24 hours before your booking</li>
            </ul>
            
            <p>If you need to make any changes or have questions, please contact us at support@templebooking.com</p>
            
            <div class='footer'>
                <p>🙏 Thank you for choosing Temple Booking System</p>
                <p>May your prayers be answered and your visit be blessed</p>
            </div>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateBookingReminderTemplate(string userName, BookingEmailData bookingData)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .reminder-box {{ background: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .booking-details {{ background: white; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #f5576c; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>⏰ Booking Reminder</h1>
            <p>Your temple service booking is tomorrow!</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            
            <div class='reminder-box'>
                <h3>🔔 Friendly Reminder</h3>
                <p>This is a reminder that you have a temple service booking scheduled for tomorrow. Please make sure to arrive on time.</p>
            </div>
            
            <div class='booking-details'>
                <h3>📋 Your Booking Details</h3>
                <p><strong>Service:</strong> {bookingData.ServiceName}</p>
                <p><strong>Date:</strong> {bookingData.BookingDate:dddd, MMMM dd, yyyy}</p>
                <p><strong>Time:</strong> {bookingData.BookingTime}</p>
                <p><strong>Duration:</strong> {bookingData.Duration} minutes</p>
                <p><strong>Booking ID:</strong> {bookingData.BookingId}</p>
            </div>
            
            <h3>📝 Preparation Checklist</h3>
            <ul>
                <li>✅ Arrive 15 minutes early</li>
                <li>✅ Bring valid identification</li>
                <li>✅ Follow temple dress code</li>
                <li>✅ Turn off mobile phones during the service</li>
            </ul>
            
            <p>We look forward to serving you tomorrow. If you need to cancel or reschedule, please contact us immediately.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateBookingCancellationTemplate(string userName, BookingEmailData bookingData)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #ff9a9e 0%, #fecfef 100%); color: #333; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .cancellation-box {{ background: #f8d7da; border: 1px solid #f5c6cb; padding: 20px; border-radius: 8px; margin: 20px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>❌ Booking Cancelled</h1>
            <p>Your booking has been successfully cancelled</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            
            <div class='cancellation-box'>
                <h3>📋 Cancelled Booking Details</h3>
                <p><strong>Service:</strong> {bookingData.ServiceName}</p>
                <p><strong>Date:</strong> {bookingData.BookingDate:dddd, MMMM dd, yyyy}</p>
                <p><strong>Time:</strong> {bookingData.BookingTime}</p>
                <p><strong>Booking ID:</strong> {bookingData.BookingId}</p>
            </div>
            
            <p>Your booking has been cancelled as requested. If this was a paid service, the refund will be processed according to our refund policy.</p>
            
            <p>We hope to serve you again in the future. Feel free to book another service anytime.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateWelcomeTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .features {{ background: white; padding: 20px; border-radius: 8px; margin: 20px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🏛️ Welcome to Temple Booking System!</h1>
            <p>Your spiritual journey begins here</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            <p>Welcome to Temple Booking System! We're delighted to have you join our community.</p>
            
            <div class='features'>
                <h3>🌟 What you can do:</h3>
                <ul>
                    <li>📅 Book temple services and ceremonies</li>
                    <li>📖 Read spiritual articles and temple news</li>
                    <li>👤 Manage your profile and preferences</li>
                    <li>📱 Receive booking reminders and updates</li>
                    <li>💬 Contact temple administration</li>
                </ul>
            </div>
            
            <p>Start exploring our services and book your first temple visit today!</p>
            
            <p>If you have any questions, feel free to contact our support team at support@templebooking.com</p>
            
            <p>🙏 May your spiritual journey be blessed and fulfilling.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GeneratePasswordResetTemplate(string userName, string resetToken)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #ffecd2 0%, #fcb69f 100%); color: #333; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .reset-box {{ background: #d1ecf1; border: 1px solid #bee5eb; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .btn {{ display: inline-block; padding: 12px 24px; background: #007bff; color: white; text-decoration: none; border-radius: 5px; margin: 10px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔐 Password Reset Request</h1>
            <p>Reset your Temple Booking System password</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            <p>We received a request to reset your password for your Temple Booking System account.</p>
            
            <div class='reset-box'>
                <h3>🔑 Reset Your Password</h3>
                <p>Click the button below to reset your password. This link will expire in 24 hours.</p>
                <a href='#' class='btn'>Reset Password</a>
                <p><small>Reset Token: {resetToken}</small></p>
            </div>
            
            <p><strong>Important:</strong> If you didn't request this password reset, please ignore this email. Your password will remain unchanged.</p>
            
            <p>For security reasons, this link will expire in 24 hours. If you need assistance, contact our support team.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateContactFormTemplate(ContactFormData contactData)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #28a745; color: white; padding: 20px; text-align: center; }}
        .content {{ background: #f9f9f9; padding: 20px; }}
        .contact-details {{ background: white; padding: 20px; border-radius: 8px; margin: 20px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📧 New Contact Form Submission</h1>
        </div>
        <div class='content'>
            <div class='contact-details'>
                <h3>Contact Information</h3>
                <p><strong>Name:</strong> {contactData.Name}</p>
                <p><strong>Email:</strong> {contactData.Email}</p>
                <p><strong>Phone:</strong> {contactData.Phone}</p>
                <p><strong>Subject:</strong> {contactData.Subject}</p>
                
                <h3>Message</h3>
                <p>{contactData.Message}</p>
                
                <p><strong>Submitted:</strong> {DateTime.Now:dddd, MMMM dd, yyyy 'at' HH:mm}</p>
            </div>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateSystemNotificationTemplate(string message)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #17a2b8; color: white; padding: 20px; text-align: center; }}
        .content {{ background: #f9f9f9; padding: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔔 System Notification</h1>
        </div>
        <div class='content'>
            <p>{message}</p>
            <p><small>Sent from Temple Booking System</small></p>
        </div>
    </div>
</body>
</html>";
        }
    }

    public class EmailSettings
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string SupportEmail { get; set; } = string.Empty;
    }

    public class BookingEmailData
    {
        public string BookingId { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public string BookingTime { get; set; } = string.Empty;
        public int Duration { get; set; }
        public decimal Price { get; set; }
    }

    public class ContactFormData
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}