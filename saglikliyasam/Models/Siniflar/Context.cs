using System.Data.Entity;

namespace saglikliyasam.Models.Siniflar
{
    public class Context : DbContext
    {
        public DbSet<KayitModel> kayits { get; set; }
        public DbSet<ActiveSession> ActiveSessions { get; set; }
        public DbSet<Log> Logs { get; set; }
        public Context() : base("Context")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<Context>());
        }


    }
}
