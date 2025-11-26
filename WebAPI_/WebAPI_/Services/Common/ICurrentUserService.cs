using System.Security.Claims;

namespace WebAPI_.Services.Common
{
    // Servicio para obtener datos del usuario logueado
    public interface ICurrentUserService
    {
        string? UserId { get; }          // Id de Identity (ApplicationUser.Id)
        string? UserName { get; }        // Nombre de usuario
        bool IsAuthenticated { get; }    // Indica si hay usuario autenticado
        ClaimsPrincipal? Principal { get; }
    }
}
