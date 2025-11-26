using Microsoft.AspNetCore.Identity;

namespace WebAPI_.Models.Identity
{
    // Rol de la aplicación (Admin, Consultor, EjecutivoVentas, Cliente, etc.)
    public class ApplicationRole : IdentityRole
    {
        // Descripción opcional del rol (para mostrar en la UI)
        public string? Description { get; set; }
    }
}
