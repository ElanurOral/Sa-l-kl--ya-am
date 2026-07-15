using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace saglikliyasam.Models.Siniflar
{
    [Serializable]
    [Table("kayitModels")]
    public class KayitModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "İsim gereklidir.")]
        [StringLength(50)]
        public string Isim { get; set; }

        [Required(ErrorMessage = "Soyisim gereklidir.")]
        [StringLength(50)]
        public string Soyisim { get; set; }

        [Required(ErrorMessage = "Telefon numarası gereklidir.")]
        [Phone]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "E-posta gereklidir.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
        [StringLength(30)]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Şifre gereklidir.")]
        [DataType(DataType.Password)]
        public string Sifre { get; set; } 

        [StringLength(20)]
        public string Rol { get; set; } = "User"; 

        public string ResetToken { get; set; }
        public DateTime? TokenExpireTime { get; set; }
    }
}
