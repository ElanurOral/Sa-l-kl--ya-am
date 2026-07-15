using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Configuration;
using System.Web.Mvc;
using saglikliyasam.Models.Siniflar;

namespace saglikliyasam.Controllers
{
    [AllowAnonymous]
    public class SifremiUnuttumController : Controller
    {
        private readonly Context _context = new Context();

        [HttpGet]
        public ActionResult Index()
        {
            if (TempData["Success"] != null)
            {
                ViewBag.Success = TempData["Success"];
            }
            if (TempData["Error"] != null)
            {
                ViewBag.Error = TempData["Error"];
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string email)
        {
            var kullanici = _context.kayits.FirstOrDefault(k => k.Email == email);
            if (kullanici != null)
            {
                kullanici.ResetToken = Guid.NewGuid().ToString();
                kullanici.TokenExpireTime = DateTime.Now.AddHours(1);
                _context.SaveChanges();

                string scheme = Request?.Url?.Scheme ?? "https";
                string resetLink = Url.Action("ResetPassword", "SifremiUnuttum", new { token = kullanici.ResetToken }, scheme);

                string subject = "Şifre Sıfırlama Talebi";
                string body =
                    $"Merhaba,<br/><br/>" +
                    $"Şifrenizi sıfırlamak için <a href='{resetLink}'>buraya tıklayın</a>.<br/><br/>" +
                    $"Bu bağlantı 1 saat geçerlidir.<br/><br/>" +
                    $"İyi günler dileriz.";

                bool mailSuccess = SendEmail(kullanici.Email, subject, body);
                if (mailSuccess)
                {
                    TempData["Success"] = "Şifre sıfırlama bağlantısı e-posta adresinize gönderildi.";
                }
                else
                {
                    TempData["Error"] = "E-posta gönderilirken bir hata oluştu. Lütfen tekrar deneyin.";
                }
            }
            else
            {
                TempData["Error"] = "Bu e-posta adresine kayıtlı bir kullanıcı bulunamadı.";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return HttpNotFound("Token geçersiz.");
            }
            var user = _context.kayits.FirstOrDefault(u => u.ResetToken == token && u.TokenExpireTime > DateTime.Now);
            if (user == null)
            {
                return HttpNotFound("Geçersiz veya süresi dolmuş token.");
            }
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(string token, string newPassword)
        {
            var user = _context.kayits.FirstOrDefault(u => u.ResetToken == token && u.TokenExpireTime > DateTime.Now);
            if (user == null)
            {
                return HttpNotFound("Geçersiz veya süresi dolmuş token.");
            }
            user.Sifre = HashPassword(newPassword);
            user.ResetToken = null;
            user.TokenExpireTime = null;
            _context.SaveChanges();

            TempData["Success"] = "Şifreniz başarıyla sıfırlandı. Artık giriş yapabilirsiniz.";
            return RedirectToAction("Index", "Giris");
        }

        private bool SendEmail(string to, string subject, string body)
        {
            try
            {
                var emailUser = WebConfigurationManager.AppSettings["EmailUser"];
                var emailPassword = WebConfigurationManager.AppSettings["EmailPassword"];

                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(emailUser, emailPassword);
                    smtp.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(emailUser),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };
                    mail.To.Add(to);
                    smtp.Send(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Mail gönderilemedi: " + ex.Message);
                return false;
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return string.Concat(hashBytes.Select(b => b.ToString("x2")));
            }
        }
    }
}
