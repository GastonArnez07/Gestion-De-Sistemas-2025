using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPI_.Models.Identity;
using WebAPI_.Models.Auth;
using WebAPI_.Security;

namespace WebAPI_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _config;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration config)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
        }

        // ===========================
        //  REGISTRO CON ASIGNACIÓN DE ROL
        // ===========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Rol por defecto: Client
            var roleName = string.IsNullOrWhiteSpace(dto.Role)
                ? AppRoles.Client
                : dto.Role;

            // Validar rol
            if (!AppRoles.All.Contains(roleName))
                return BadRequest($"Rol inválido: {roleName}");

            // Crear usuario
            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Asignar rol
            await _userManager.AddToRoleAsync(user, roleName);

            return Ok(new
            {
                message = "Usuario registrado correctamente",
                user = user.UserName,
                role = roleName
            });
        }

        // ===========================
        //  LOGIN: RETORNA TOKEN JWT
        // ===========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user == null)
                return Unauthorized("Usuario inválido");

            // Verificar password
            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded)
                return Unauthorized("Credenciales incorrectas");

            // Obtener roles del usuario
            var roles = await _userManager.GetRolesAsync(user);

            // Crear token
            var token = GenerateJwt(user, roles);

            return Ok(new
            {
                message = "Login correcto",
                token
            });
        }

        // ===========================
        //  GENERADOR DE TOKEN JWT
        // ===========================
        private string GenerateJwt(ApplicationUser user, IList<string> roles)
        {
            var jwtConfig = _config.GetSection("Jwt");

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("userId", user.Id)  // Claim personalizadoZ
            };

            // Agregar roles al token
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtConfig["Issuer"],
                audience: jwtConfig["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
