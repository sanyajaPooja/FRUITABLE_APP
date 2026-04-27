using MailKit.Net.Smtp;
using MimeKit;

namespace fruitable_app.Services
{
    public class EmailService
    {
        public void SendOtp(string toEmail, string otp)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Fruit App", "bmoliya973@rku.ac.in"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Password Reset OTP";

            message.Body = new TextPart("plain")
            {
                Text = $"Your OTP is: {otp}"
            };

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, false);
                client.Authenticate("bmoliya973@rku.ac.in", "uhz vppg lsdt oecp");
                client.Send(message);
                client.Disconnect(true);
            }
        }
    }
}