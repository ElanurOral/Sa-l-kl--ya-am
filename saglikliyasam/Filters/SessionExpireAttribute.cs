using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using saglikliyasam.Helpers;

namespace saglikliyasam.Filters
{
    [SessionExpire]
    public class SessionExpireAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            if (session != null && session["UserId"] != null)
            {
                int userId = (int)session["UserId"];
                string currentSessionId = session["SessionToken"] as string;

                if (SessionManager.GetToken(userId) != currentSessionId)
                {
                    session.Abandon();

                    filterContext.Result = new RedirectResult("~/Giris/Index");
                    return;
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
