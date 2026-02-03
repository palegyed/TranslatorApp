using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Auth
{
    public class AuthRequest
    {
        [Required(ErrorMessage = "Az email megadása kötelező.")]
        [EmailAddress(ErrorMessage = "Nem érvényes email formátum.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A jelszó megadása kötelező.")]
        [MinLength(5, ErrorMessage = "A jelszónak legalább 5 karakter hosszúnak kell lennie.")]
        public string Password { get; set; } = string.Empty;
    }
}