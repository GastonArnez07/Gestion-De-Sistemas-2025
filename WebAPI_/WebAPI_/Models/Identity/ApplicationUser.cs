using Microsoft.AspNetCore.Identity;
using WebAPI_.Models.Domain;

namespace WebAPI_.Models.Identity
{
    // Usuario que se autentica en el sistema
    public class ApplicationUser : IdentityUser
    {
        // FK opcional al empleado (si es empleado del sistema)
        public int? EmployeeId { get; set; }

        // FK opcional al cliente (si es cliente del sistema)
        public int? ClientId { get; set; }

        // Navegación
        public Employee? Employee { get; set; }
        public Client? Client { get; set; }

        // Indica si el usuario puede ingresar al sistema
        public bool IsActive { get; set; } = true;

        // Indica si debe cambiar la contraseña en el próximo login
        public bool MustChangePassword { get; set; } = false;
    }
}
