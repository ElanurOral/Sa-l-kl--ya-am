using saglikliyasam.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace saglikliyasam.Controllers
{
    public class KayitController : Controller
    {
        // GET: kayit
        Context c = new Context();
        public ActionResult Index()
        {
            var deger = c.kayits.ToList();
            return View(deger);
        }

        // GET: YeniKayit
        [HttpGet]
        public ActionResult YeniKayit()
        {
            return View(); // Boş bir form göster
        }

        // POST: YeniKayit
        [HttpPost]
        public ActionResult YeniKayit(Kayit k)
        {
            if (ModelState.IsValid) // Model doğrulama kontrolü
            {
                c.kayits.Add(k); // Yeni kayıt ekle
                c.SaveChanges(); // Veritabanına değişiklikleri kaydet
                return RedirectToAction("Index"); // Başarılı olursa listeye dön
            }
            return View(k); // Hatalıysa aynı formu göster
        }
    }
}