using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Task5UserManagement.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendConfirmationEmailAsync(
            string recipientEmail,
            string confirmationLink)
        {
            var email = _configuration["EmailSettings:Email"];
            var appPassword = _configuration["EmailSettings:AppPassword"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                throw new InvalidOperationException(
                    "Email settings are missing.");
            }

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                "Task5 User Management",
                email));

            message.To.Add(MailboxAddress.Parse(recipientEmail));

            message.Subject = "Confirm Your Email Address";

            message.Body = new TextPart("html")
            {
                Text = $@"
                    <h2>Welcome!</h2>
                    <p>Thank you for registering.</p>
                    <p>Please click the link below to confirm your email:</p>
                    <p>
                        <a href=""{System.Net.WebUtility.HtmlEncode(confirmationLink)}"">
                            Confirm Email
                        </a>
                    </p>
                    <p>If you did not create this account, ignore this email.</p>
                "
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(email, appPassword);

            await smtp.SendAsync(new SendRequest(message));

            await smtp.DisconnectAsync(true);
        }
    }
}
