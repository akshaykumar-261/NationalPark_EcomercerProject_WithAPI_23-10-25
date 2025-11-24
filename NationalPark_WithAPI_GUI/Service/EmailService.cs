using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace NationalPark_WithAPI_GUI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public void SendBookingConfirmation(string toEmail, string name, string parkName, DateTime visitDate)
        {
            var emailSettings = _config.GetSection("EmailSettings");
            string from = emailSettings["From"];
            string password = emailSettings["Password"];
            string host = emailSettings["Host"];
            int port = int.Parse(emailSettings["Port"]);

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(from, "National Park Booking");
                mail.To.Add(toEmail);
                mail.Subject = "Your National Park Booking is Confirmed!";
                mail.Body = $@"
Hello {name},

Your booking for {parkName} on {visitDate:dd MMM yyyy} has been confirmed.

We look forward to your visit!

Best Regards,  
National Park Team
";
                mail.IsBodyHtml = false;

                using (SmtpClient smtp = new SmtpClient(host, port))
                {
                    smtp.Credentials = new NetworkCredential(from, password);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }
    }
}
