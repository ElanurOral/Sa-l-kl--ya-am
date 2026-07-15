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
    public class AnasayfaController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}