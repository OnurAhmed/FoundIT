using System.ComponentModel.DataAnnotations;

namespace FoundIT_Core.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Имейлът е задължителен.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Паролата е задължителна.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
    }
}
