using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Shared.DTOs;
namespace EmailNotificationWebhook.Service
{
    public class EmailService : IEmailService
    {
        public string sendEmail(EmailDTO email)
        {
            try
            {
                var _email = new MimeMessage();
                _email.From.Add(MailboxAddress.Parse("warren.schmidt64@ethereal.email"));
                _email.To.Add(MailboxAddress.Parse("warren.schmidt64@ethereal.email"));
                _email.Subject = email.Title;
                _email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = email.Content
                };

                using var smtp = new SmtpClient();
                smtp.Connect("smtp.ethereal.email", 587, SecureSocketOptions.StartTls);
                smtp.Authenticate("warren.schmidt64@ethereal.email", "ZUrpPf6eE7vPy2hMce", CancellationToken.None);
                smtp.Send(_email);
                smtp.Disconnect(true);

                return "Email sent";
            }
            catch (Exception ex)
            {
                return $"Failed to send email: {ex.Message}";
            }
        }
    }
}
