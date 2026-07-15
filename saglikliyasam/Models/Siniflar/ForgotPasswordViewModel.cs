using System.ComponentModel.DataAnnotations;

namespace saglikliyasam.Models.Siniflar
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
