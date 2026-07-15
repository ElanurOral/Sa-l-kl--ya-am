using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.PeerToPeer;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Web.UI;
using saglikliyasam.Models.Siniflar;
using saglikliyasam.Helpers;

namespace saglikliyasam.Filters
{
    public class LogActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            // Kullanıcı oturumu yoksa loglama yapma
            var user = HttpContext.Current.Session["Kullanici"] as KayitModel;
            if (user == null)
                return;

            try
            {
                string userName = user.Email;
                string ip = HttpContext.Current.Request.UserHostAddress ?? "Bilinmiyor";
                string action = filterContext.ActionDescriptor.ActionName;
                string controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
                string page = $"{controller}/{action}";
                DateTime eventTime = DateTime.Now;
                string connStr = ConfigurationManager.ConnectionStrings["Context"].ConnectionString;

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // SQL'e logla
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO Logs (UserName, EventType, UserIP, EventTime)
                            VALUES (@userName, @event, @ip, @time)";

                        cmd.Parameters.AddWithValue("@userName", userName);
                        cmd.Parameters.AddWithValue("@event", $"Sayfa Geçişi: {page}");
                        cmd.Parameters.AddWithValue("@ip", ip);
                        cmd.Parameters.AddWithValue("@time", eventTime);

                        cmd.ExecuteNonQuery();
                    }
                }

                var log = new
                {
                    UserName = userName,
                    EventType = $"Sayfa Geçişi: {page}",
                    UserIP = ip,
                    EventTime = eventTime.ToString("yyyy-MM-dd HH:mm:ss")
                };

                // JSON'a çevir ve Redis'e kaydet
                string key = $"log:{userName}:{Guid.NewGuid()}";
                string value = JsonConvert.SerializeObject(log);

                // 5 dakika sonra silinmek üzere Redis'e yaz
                RedisHelper.SetString(key, value, TimeSpan.FromMinutes(5));

            }

            catch (Exception)
            {
                // Eğer log kaydında hata olursa, uygulamayı bozmasın diye try-catch içinde tutuyoruz
            }

            base.OnActionExecuted(filterContext);
        }
    }
}
