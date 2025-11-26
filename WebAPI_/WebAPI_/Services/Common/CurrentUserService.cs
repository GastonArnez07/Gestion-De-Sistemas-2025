using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace WebAPI_.Services.Common
{
    // Implementación que lee los claims del HttpContext
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

        public string? UserId =>
            Principal?.FindFirst("userId")?.Value
            ?? Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public string? UserName =>
            Principal?.Identity?.Name
            ?? Principal?.FindFirst(ClaimTypes.Name)?.Value;
    }
}
