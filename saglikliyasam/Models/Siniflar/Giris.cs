using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace saglikliyasam.Models.Siniflar
{
    public class Giris
    {
        [Key]
        public int id { get; set; }
        public string email { get; set; }
        public string password { get; set; }
    }
}