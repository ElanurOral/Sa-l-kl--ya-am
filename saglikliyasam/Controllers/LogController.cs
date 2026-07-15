using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Web.Mvc;
using saglikliyasam.Models.Siniflar;
using Newtonsoft.Json;
using saglikliyasam.Helpers;
using StackExchange.Redis;
using System.Linq;

public class LogController : Controller
{
    private string _connStr = ConfigurationManager
                                .ConnectionStrings["Context"]
                                .ConnectionString;

    public ActionResult Index()
    {
        var logs = new List<Log>();
        using (var conn = new SqlConnection(_connStr))
        using (var cmd = conn.CreateCommand())
        {
            conn.Open();
            cmd.CommandText = @"
                SELECT LogId, UserName, EventType, EventTime, UserIP
                FROM Logs
                ORDER BY EventTime DESC";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    logs.Add(new Log
                    {
                        LogId = reader.GetInt32(0),
                        UserName = reader.GetString(1),
                        EventType = reader.GetString(2),
                        EventTime = reader.GetDateTime(3),
                        UserIP = reader.IsDBNull(4) ? "-" : reader.GetString(4)
                    });
                }
            }
        }
        return View(logs);
    }

    public ActionResult RedisLoglar()
    {
        var server = RedisHelper.Connection.GetServer("localhost", 6379);
        var keys = server.Keys(pattern: "log:*").ToList();

        var logs = new List<string>();
        foreach (var key in keys)
        {
            string value = RedisHelper.GetString(key);
            logs.Add(value);
        }

        return View(logs);
    }
}
