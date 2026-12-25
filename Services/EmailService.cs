using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Task5UserManagement.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public EmailService(
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public async Task SendConfirmationEmailAsync(
            string recipientEmail,
            string confirmationLink)
        {
            var apiKey = _configuration["Resend:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Resend API Key is missing.");
            }

            var client = _httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            var emailData = new
            {
                from = "Task5 User Management <onboarding@resend.dev>",
                to = new[] { recipientEmail },
                subject = "Confirm Your Email Address",
                html = $@"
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

            var response = await client.PostAsJsonAsync(
                "https://api.resend.com/emails",
                emailData);

            response.EnsureSuccessStatusCode();
        }
    }
}