using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using System.Security.Cryptography;
using System.Text;
using saglikliyasam.Models.Siniflar;
using saglikliyasam.Helpers;

namespace saglikliyasam.Controllers
{
    [AllowAnonymous]
    public class GirisController : Controller
    {
        private readonly Context _context = new Context();

        private readonly string _connStr = ConfigurationManager
                                            .ConnectionStrings["Context"]
                                            .ConnectionString;

        public ActionResult Index()
        {
            if (Session["Kullanici"] != null)
                return RedirectToAction("Index", "Anasayfa");
            return View();
        }

        [HttpPost]
        public ActionResult Index(string email, string sifre)
        {
            string hashedPassword = HashPassword(sifre);
            var kullanici = _context.kayits
                                .FirstOrDefault(k => k.Email == email && k.Sifre == hashedPassword);

            if (kullanici != null)
            {
                // 1) Oturumu aç
                Session["Kullanici"] = kullanici;
                Session["UserId"] = kullanici.Id;
                FormsAuthentication.SetAuthCookie(kullanici.Email, false);

                // 2) SessionToken
                string sessionToken = Session.SessionID;
                SessionManager.AddOrUpdate(kullanici.Id, sessionToken);
                Session["SessionToken"] = sessionToken;

                // 3) Log kaydı
                LogEvent(kullanici.Email, "Login");

                return RedirectToAction("Index", "Anasayfa");
            }

            ViewBag.Error = "E-posta adresi veya şifre hatalı! Lütfen bilgilerinizi kontrol ediniz.";
            return View();
        }

        public ActionResult Logout()
        {
            string email = User.Identity.Name;

            // Logout işlemi
            FormsAuthentication.SignOut();
            LogEvent(email, "Logout");
            Session.Clear();

            return RedirectToAction("Index", "Giris");
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        private void LogEvent(string userName, string eventType)
        {
            var ip = Request.UserHostAddress;
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = conn.CreateCommand())
            {
                // 1) Bağlantıyı açmayı unutma!
                conn.Open();

                cmd.CommandText = @"
                    INSERT INTO Logs (UserName, EventType, UserIP, EventTime)
                    VALUES (@u, @e, @ip, @t)";
                cmd.Parameters.AddWithValue("@u", userName);
                cmd.Parameters.AddWithValue("@e", eventType);
                cmd.Parameters.AddWithValue("@ip", ip ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@t", DateTime.Now);

                // 2) Komutu çalıştırmayı unutma!
                cmd.ExecuteNonQuery();
            }
        }
    }
}
