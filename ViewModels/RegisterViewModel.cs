using System.ComponentModel.DataAnnotations;

namespace FoundIT_Core.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Имейлът е задължителен.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Паролата е задължителна.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Паролата трябва да е поне 6 символа.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Потвърдете паролата.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Паролите не съвпадат.")]
        public string ConfirmPassword { get; set; } = "";

        public string Role { get; set; } = "Student";

        [StringLength(50)]
        public string? Department { get; set; }
    }
}
