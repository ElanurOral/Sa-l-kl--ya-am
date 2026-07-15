using saglikliyasam.Models.Siniflar;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

[AllowAnonymous] // Giriş ve çıkış işlemlerine herkes erişebilir
public class AccountController : Controller
{
    private Context _context = new Context();
    private static readonly int SessionTimeoutMinutes = 20;

    public ActionResult Login()
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Anasayfa");
        }
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public ActionResult Login(string Email, string Sifre)
    {
        var user = _context.kayits.FirstOrDefault(u => u.Email == Email && u.Sifre == Sifre);
        if (user != null)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // Aynı kullanıcının eski oturumlarını bul
                    var existingSession = _context.ActiveSessions.FirstOrDefault(s => s.UserId == user.Id);

                    // Eski oturumu sil
                    if (existingSession != null)
                    {
                        _context.ActiveSessions.Remove(existingSession);
                        _context.SaveChanges();
                        System.Diagnostics.Debug.WriteLine($"Eski oturum silindi: UserId={user.Id}, SessionId={existingSession.SessionId}");
                    }

                    // Yeni bir SessionId oluştur
                    string sessionId = Guid.NewGuid().ToString();

                    // Yeni oturum oluştur
                    var newSession = new ActiveSession
                    {
                        UserId = user.Id,
                        SessionId = sessionId,
                        LastActive = DateTime.Now,
                        NewLoginAttempt = false
                    };

                    _context.ActiveSessions.Add(newSession);
                    _context.SaveChanges();

                    // Transaction'ı commit et
                    transaction.Commit();

                    System.Diagnostics.Debug.WriteLine($"Yeni oturum oluşturuldu: UserId={user.Id}, SessionId={sessionId}");

                    // Session bilgilerini kaydet
                    Session["UserId"] = user.Id;
                    Session["SessionId"] = sessionId;
                    Session.Timeout = SessionTimeoutMinutes;

                    // Kullanıcıyı FormsAuthentication sistemine dahil et
                    var authTicket = new FormsAuthenticationTicket(1, Email, DateTime.Now, DateTime.Now.AddMinutes(SessionTimeoutMinutes), false, user.Id.ToString());
                    string encryptedTicket = FormsAuthentication.Encrypt(authTicket);
                    var authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                    Response.Cookies.Add(authCookie);

                    return RedirectToAction("Index", "Anasayfa");
                }
                catch (Exception ex)
                {
                    // Hata durumunda transaction'ı geri al
                    transaction.Rollback();
                    System.Diagnostics.Debug.WriteLine($"Login hatası: {ex.Message}");
                    TempData["Error"] = "Giriş sırasında bir hata oluştu.";
                    return RedirectToAction("Login");
                }
            }
        }

        TempData["Error"] = "Kullanıcı adı veya şifre hatalı!";
        return RedirectToAction("Login");
    }
    public ActionResult Logout()
    {
        if (Session["UserId"] != null && Session["SessionId"] != null)
        {
            int userId = (int)Session["UserId"];
            string sessionId = Session["SessionId"].ToString();
            var session = _context.ActiveSessions.FirstOrDefault(s => s.UserId == userId && s.SessionId == sessionId);
            if (session != null)
            {
                _context.ActiveSessions.Remove(session); // 🔥 Eski oturumu kaldır
                _context.SaveChanges();
            }
        }

        FormsAuthentication.SignOut();
        Session.Clear();
        Session.Abandon();

        if (Request.Cookies[FormsAuthentication.FormsCookieName] != null)
        {
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName)
            {
                Expires = DateTime.Now.AddDays(-1)
            };
            Response.Cookies.Add(cookie);
        }
        return RedirectToAction("Login");
    }
    public JsonResult CheckSession()
    {
        try
        {
            // Kullanıcı ID ve Session ID alınamıyorsa, oturum sona ermiştir
            if (Session["UserId"] == null || Session["SessionId"] == null)
            {
                return Json(new { active = false, message = "Oturumunuz sona erdi." }, JsonRequestBehavior.AllowGet);
            }

            int userId = (int)Session["UserId"];
            string sessionId = Session["SessionId"].ToString();

            // Kullanıcının aktif oturumunu bul
            var activeSession = _context.ActiveSessions.FirstOrDefault(s => s.UserId == userId);

            // Oturum bulunamadıysa veya session ID'ler eşleşmiyorsa
            if (activeSession == null || activeSession.SessionId != sessionId)
            {
                System.Diagnostics.Debug.WriteLine($"Oturum geçersiz: UserId={userId}, SessionId={sessionId}, DB SessionId={activeSession?.SessionId ?? "NULL"}");
                return Json(new { active = false, message = "Başka bir cihazdan giriş yapıldı. Oturumunuz kapatıldı." }, JsonRequestBehavior.AllowGet);
            }

            // Oturum geçerli, son aktif zamanı güncelle
            activeSession.LastActive = DateTime.Now;
            _context.SaveChanges();

            return Json(new { active = true }, JsonRequestBehavior.AllowGet);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CheckSession hatası: {ex.Message}");
            return Json(new { active = false, message = "Oturum kontrolü sırasında bir hata oluştu." }, JsonRequestBehavior.AllowGet);
        }
    }
}
