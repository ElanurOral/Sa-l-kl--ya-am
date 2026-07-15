using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace saglikliyasam
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
            HttpCookie authCookie = Context.Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                if (authTicket != null)
                {
                    // authTicket.Name, login işlemi sırasında gönderdiğin Email (kullanıcı adı)
                    var identity = new FormsIdentity(authTicket);
                    // Eğer rol bilgilerini de saklıyorsan, burada onları da çekebilirsin.
                    // Şimdilik boş bir roller dizisi kullanıyoruz.
                    var principal = new System.Security.Principal.GenericPrincipal(identity, new string[] { });
                    Context.User = principal;
                }
            }
        }


    }
}
