using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Auth
{
    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "A jelenlegi jelszó megadása kötelező.")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Az új jelszó megadása kötelező.")]
        [MinLength(5, ErrorMessage = "Az új jelszónak legalább 5 karakter hosszúnak kell lennie.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}