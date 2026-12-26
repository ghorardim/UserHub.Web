using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace UserHub.Web.Services;

public sealed class ResendAccountEmailSender : IAccountEmailSender
{
    private readonly HttpClient _httpClient;
    private readonly EmailApiSettings _settings;
    private readonly ILogger<ResendAccountEmailSender> _logger;

    public ResendAccountEmailSender(
        HttpClient httpClient,
        IOptions<EmailApiSettings> settings,
        ILogger<ResendAccountEmailSender> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendConfirmationEmailAsync(string toEmail, string confirmationLink)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey) || string.IsNullOrWhiteSpace(_settings.FromEmail))
        {
            _logger.LogInformation("Confirmation link for {Email}: {Link}", toEmail, confirmationLink);
            return;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, _settings.Endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

        var payload = new
        {
            from = _settings.FromEmail,
            to = new[] { toEmail },
            subject = "Confirm your email - UserHub",
            text = $"Please confirm your account by clicking this link:\n{confirmationLink}"
        };

        request.Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Email API failed with {(int)response.StatusCode} ({response.ReasonPhrase}): {body}");
        }
    }
}