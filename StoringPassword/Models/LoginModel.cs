using System.ComponentModel.DataAnnotations;

namespace StoringPassword.Models
{
    // клас моделі-подання (view-model)
    public class LoginModel
    {
        [Required]
        [Display(Name = "Логін")]
        public string? Login { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string? Password { get; set; }
    }
}