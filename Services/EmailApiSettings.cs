namespace UserHub.Web.Services;

public sealed class EmailApiSettings
{
    public string Provider { get; set; } = "Smtp"; // "Resend" or "Smtp"
    public string ApiKey { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string Endpoint { get; set; } = "https://api.resend.com/emails";
}