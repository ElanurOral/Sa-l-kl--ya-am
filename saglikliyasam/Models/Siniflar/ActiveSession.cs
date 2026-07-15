using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace saglikliyasam.Models.Siniflar
{
    public class ActiveSession
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("KayitModel")]
        public int UserId { get; set; }

        [Required]
        public string SessionId { get; set; } 

        public DateTime LastActive { get; set; } = DateTime.Now;

        public bool NewLoginAttempt { get; set; } = false;

        public virtual KayitModel KayitModel { get; set; }
    }
}
