using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace saglikliyasam.Controllers
{
    public class HataController : Controller
    {
        // GET: YetkiYok
        public ActionResult YetkiYok()
        {
            // Kullanıcı oturumu kontrol ediliyor
            if (Session["Kullanici"] == null)
            {
                // Giriş yapılmamışsa giriş sayfasına yönlendirme
                return RedirectToAction("Index", "Giris");
            }
            else
            {
                
                return RedirectToAction("Index", "Anasayfa"); 
            }
        }
    }
}
