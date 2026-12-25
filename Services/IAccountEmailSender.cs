namespace UserHub.Web.Services;

public interface IAccountEmailSender
{
    Task SendConfirmationEmailAsync(string toEmail, string confirmationLink);
}