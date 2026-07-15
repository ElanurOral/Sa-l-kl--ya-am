using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace saglikliyasam.Models.Siniflar
{
    public class Log
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string EventType { get; set; }

        public DateTime EventTime { get; set; } = DateTime.Now;

        public string UserIP { get; set; }
    }
}