using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
namespace FintechEducation2.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config) => _config = config;

        public async Task SendOtpAsync(string to, string code)
        {
            var user = _config["Smtp:User"];
            var pass = _config["Smtp:Password"];

            // Email set nahi hai: development mein code terminal mein dikha dete hain
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                Console.WriteLine($"[OTP] {to} -> {code}");
                return;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("FinTech Education", user));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = "FinTech Education - Verification Code";
            message.Body = new TextPart("plain")
            {
                Text = $"Aapka verification code hai: {code}\n\nYe code 5 minute tak valid hai. Kisi ko na batayein."
            };

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(
                    _config["Smtp:Host"] ?? "smtp.gmail.com",
                    int.Parse(_config["Smtp:Port"] ?? "587"),
                    SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(user, pass.Replace(" ", ""));
               await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[EMAIL ERROR] " + ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("[EMAIL ERROR INNER] " + ex.InnerException.Message);
                throw;
            }
        }
    }
}