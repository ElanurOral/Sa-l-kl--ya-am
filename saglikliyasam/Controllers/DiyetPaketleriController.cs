using saglikliyasam.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace saglikliyasam.Controllers
{
    [Authorize]
    [SessionExpire]
    public class DiyetPaketleriController : Controller
    {
        // GET: DiyetPaketleri
        public ActionResult Index()
        {
            // Oturum kontrolü
            if (Session["Kullanici"] == null)
            {
                return RedirectToAction("Index", "Giris"); // Giriş yapılmamışsa login sayfasına yönlendir
            }

            return View(); // Giriş yapılmışsa görünümü döndür
        }
    }
}
