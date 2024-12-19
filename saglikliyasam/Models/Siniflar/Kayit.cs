using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace saglikliyasam.Models.Siniflar
{
    public class Kayit
    {
        [Key]
        public int id { get; set; }
        public string isim { get; set; }
        public string soyisim { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string date { get; set; }
        public string gender { get; set; }
        public string size { get; set; }
        public string kilo { get; set; }
        public string uname { get; set; }
        public string password { get; set; }
    }
}