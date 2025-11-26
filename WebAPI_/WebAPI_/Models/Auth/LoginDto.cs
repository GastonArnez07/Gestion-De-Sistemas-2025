using System.ComponentModel.DataAnnotations;

namespace WebAPI_.Models.Auth
{
    // Datos para login
    public class LoginDto
    {
        [Required(ErrorMessage = "UserName es obligatorio")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password es obligatorio")]
        public string Password { get; set; } = string.Empty;
    }
}
