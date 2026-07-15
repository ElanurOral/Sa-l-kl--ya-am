using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using saglikliyasam.Models.Siniflar;

namespace saglikliyasam.Controllers
{
    [AllowAnonymous]
    public class KayitController : Controller
    {
        private readonly Context _context = new Context();

        public ActionResult Index()
        {
            var kayitlar = _context.kayits.ToList();
            return View(kayitlar); 
        }

        [HttpPost]
        public JsonResult Ekle(KayitModel model, string adminSifre)
        {
            try
            {
                if (ModelState.ContainsKey("Rol"))
                {
                    ModelState["Rol"].Errors.Clear();
                }

                // Model doğrulama kontrolü
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Json(new { success = false, message = "Doğrulama hatası: " + string.Join(", ", errors) });
                }

                // Admin şifresine göre rol atama
                if (!string.IsNullOrEmpty(adminSifre) && adminSifre == "admin123")
                {
                    model.Rol = "Admin"; // Admin şifresi doğruysa "Admin" rolü atanır
                }
                else
                {
                    model.Rol = "User"; // Aksi halde "User" rolü atanır
                }

                // Şifreyi hash'le
                model.Sifre = HashPassword(model.Sifre);

                _context.kayits.Add(model);
                _context.SaveChanges(); // Veriyi kaydet

                return Json(new { success = true, message = "Bilgileriniz başarıyla kayıt olmuştur." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

    }
}
