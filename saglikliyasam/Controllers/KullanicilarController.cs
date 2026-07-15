using System.Linq;
using System.Web.Mvc;
using saglikliyasam.Filters;
using saglikliyasam.Models.Siniflar;

[Authorize]
[AdminAuthorize]
[SessionExpire]
public class KullaniciController : Controller
{
    private readonly Context _context = new Context();


    public ActionResult Index()
    {
        return View();
    }

    public ActionResult Kullanicilar()
    {
        var kullanicilar = _context.kayits.ToList(); 
        return View(kullanicilar);
    }


}