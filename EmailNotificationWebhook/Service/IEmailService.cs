using Shared.DTOs;

namespace EmailNotificationWebhook.Service
{
    public interface IEmailService
    {
        string sendEmail(EmailDTO email);
    }
}
