using System.Threading.Channels;

namespace Task5UserManagement.Services
{
    public class BackgroundEmailService : BackgroundService
    {
        private readonly Channel<EmailQueueItem> _queue =
            Channel.CreateUnbounded<EmailQueueItem>();

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BackgroundEmailService> _logger;

        public BackgroundEmailService(
            IServiceScopeFactory scopeFactory,
            ILogger<BackgroundEmailService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task QueueEmailAsync(
            string recipientEmail,
            string confirmationLink)
        {
            await _queue.Writer.WriteAsync(
                new EmailQueueItem(recipientEmail, confirmationLink));
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await foreach (var item in
                _queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var emailService = scope.ServiceProvider
                        .GetRequiredService<EmailService>();

                    await emailService.SendConfirmationEmailAsync(
                        item.RecipientEmail,
                        item.ConfirmationLink);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to send confirmation email to {Email}",
                        item.RecipientEmail);
                }
            }
        }

        private record EmailQueueItem(
            string RecipientEmail,
            string ConfirmationLink);
    }
}
