using StackExchange.Redis;
using System;

namespace saglikliyasam.Helpers
{
    public static class RedisHelper
    {
        private static readonly Lazy<ConnectionMultiplexer> lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
        {
            return ConnectionMultiplexer.Connect("localhost:6379"); // Gerekirse IP:port yaz
        });

        public static ConnectionMultiplexer Connection => lazyConnection.Value;

        public static IDatabase GetDatabase() => Connection.GetDatabase();

        public static void SetString(string key, string value, TimeSpan? expiry = null)
        {
            var db = GetDatabase();
            db.StringSet(key, value, expiry);
        }

        public static string GetString(string key)
        {
            var db = GetDatabase();
            return db.StringGet(key);
        }

        public static void DeleteKey(string key)
        {
            var db = GetDatabase();
            db.KeyDelete(key);
        }
    }
}
