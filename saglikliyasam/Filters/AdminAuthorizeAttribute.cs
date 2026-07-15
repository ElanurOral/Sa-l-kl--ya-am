using saglikliyasam.Models.Siniflar;
using System.Web;
using System.Web.Mvc;

public class AdminAuthorizeAttribute : AuthorizeAttribute
{
    protected override bool AuthorizeCore(HttpContextBase httpContext)
    {
        var kullanici = (KayitModel)httpContext.Session["Kullanici"];
        return kullanici != null && kullanici.Rol == "Admin";
    }

    protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
    {
        filterContext.Result = new RedirectResult("/Hata/YetkiYok");
    }
}
