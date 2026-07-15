using System.Net;
using System.Net.Mail;

namespace saglikliyasam.Helpers
{
    public class EmailHelper
    {
        public static void SendEmail(string to, string subject, string body)
        {
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential("e.lanur7b@gmail.com", "yqmo xzoy joxk rovb");
                smtp.EnableSsl = true;

                var mail = new MailMessage
                {
                    From = new MailAddress("e.lanur7b@gmail.com"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mail.To.Add(to);
                smtp.Send(mail);
            }
        }
    }
}
