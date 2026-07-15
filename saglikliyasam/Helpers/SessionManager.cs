using System.Linq;
using System.Web;
using saglikliyasam.Models.Siniflar;

namespace saglikliyasam.Helpers
{
    public static class SessionManager
    {
        public static void AddOrUpdate(int userId, string newSessionId)
        {
            using (var _context = new Context())
            {
                var existingSession = _context.ActiveSessions.FirstOrDefault(s => s.UserId == userId);

                if (existingSession != null)
                {
                    _context.ActiveSessions.Remove(existingSession);
                    _context.SaveChanges();
                }

                _context.ActiveSessions.Add(new ActiveSession
                {
                    UserId = userId,
                    SessionId = newSessionId,
                    LastActive = System.DateTime.Now
                });

                _context.SaveChanges();
            }
        }

        public static string GetToken(int userId)
        {
            using (var _context = new Context())
            {
                var session = _context.ActiveSessions.FirstOrDefault(s => s.UserId == userId);
                return session?.SessionId;
            }
        }

        public static void Remove(int userId)
        {
            using (var _context = new Context())
            {
                var session = _context.ActiveSessions.FirstOrDefault(s => s.UserId == userId);
                if (session != null)
                {
                    _context.ActiveSessions.Remove(session);
                    _context.SaveChanges();
                }
            }
        }
    }
}
