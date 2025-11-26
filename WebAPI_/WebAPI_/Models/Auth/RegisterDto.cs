using System.ComponentModel.DataAnnotations;

namespace WebAPI_.Models.Auth
{
    // Datos para registrar un usuario en el sistema
    public class RegisterDto
    {
        [Required(ErrorMessage = "UserName es obligatorio")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password es obligatorio")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener mínimo 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        // Rol asignado al usuario ("Admin", "SalesExecutive" o "Client")
        public string? Role { get; set; }
    }
}
