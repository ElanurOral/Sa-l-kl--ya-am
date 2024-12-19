using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace saglikliyasam.Models.Siniflar
{
    public class Context : DbContext
    {
        public DbSet<Kayit> kayits { get; set; }

    }
}