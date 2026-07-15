using saglikliyasam.Filters;
using System.Web;
using System.Web.Mvc;

namespace saglikliyasam
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new AuthorizeAttribute()); // Tüm sayfalarda yetkilendirme zorunlu!
            filters.Add(new HandleErrorAttribute());

            // Sayfa geçişlerini loglamak için
            filters.Add(new LogActionFilter());
        }
    }
}
