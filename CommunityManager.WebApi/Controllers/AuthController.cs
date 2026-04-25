using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CommunityManager.Domain.Entities;
using Scalar.AspNetCore;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("seed")]
        public async Task<IActionResult> SeedMasterData([FromServices] CommunityManager.Infrastructure.Persistence.ApplicationDbContext context)
        {
            if (!await _roleManager.RoleExistsAsync("Directiva"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Directiva"));
            }

            var user = await _userManager.FindByEmailAsync("admin@community.com");
            if (user == null)
            {
                user = new IdentityUser { UserName = "admin@community.com", Email = "admin@community.com", EmailConfirmed = true };
                await _userManager.CreateAsync(user, "Root@12345");
            }
            if (!await _userManager.IsInRoleAsync(user, "Directiva"))
            {
                await _userManager.AddToRoleAsync(user, "Directiva");
            }

            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Name = "Presidente" },
                    new Role { Name = "Secretario" },
                    new Role { Name = "Tesorero" },
                    new Role { Name = "Vocal" },
                    new Role { Name = "Vecino" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Members.Any())
            {
                var roleVecino = context.Roles.FirstOrDefault(r => r.Name == "Vecino");
                var rolePres = context.Roles.FirstOrDefault(r => r.Name == "Presidente");
                
                if (roleVecino != null && rolePres != null)
                {
                    context.Members.AddRange(
                        new Member { Name = "Juan", LastName = "Pérez", NationalId = "001-0000000-1", Email = "juan.perez@email.com", Address = "Manzana A, Casa 5", RoleId = rolePres.RoleId },
                        new Member { Name = "María", LastName = "García", NationalId = "001-0000000-2", Email = "m.garcia@email.com", Address = "Calle Principal 10", RoleId = roleVecino.RoleId },
                        new Member { Name = "Carlos", LastName = "Rodríguez", NationalId = "001-0000000-3", Email = "c.rodriguez@email.com", Address = "Bloque B, Apto 2", RoleId = roleVecino.RoleId }
                    );
                }
            }

            if (!context.Statuses.Any())
            {
                context.Statuses.AddRange(
                    new Status { Name = "Pendiente" },
                    new Status { Name = "En Progreso" },
                    new Status { Name = "Completado" },
                    new Status { Name = "Cancelado" }
                );
            }

            if (!context.ActivityTypes.Any())
            {
                context.ActivityTypes.AddRange(
                    new ActivityType { Name = "Asamblea Ordinaria", Description = "Reunión mensual de vecinos" },
                    new ActivityType { Name = "Reunión de Emergencia", Description = "Casos críticos de la comunidad" },
                    new ActivityType { Name = "Actividad Social", Description = "Eventos comunes y festivos" }
                );
            }

            await context.SaveChangesAsync();

            return Ok(new { message = "Datos maestros, Vecinos y Estados inicializados con éxito." });
        }

        public class LoginDto
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        public class RegisterDto
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Role { get; set; } = "Vecino"; // Default
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                return BadRequest(new { message = "Ese correo electrónico ya se encuentra registrado." });
            }

            var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(new { message = "Error al crear cuenta: " + errors });
            }

            if (!string.IsNullOrEmpty(model.Role))
            {
                if (!await _roleManager.RoleExistsAsync(model.Role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));
                }
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            return Ok(new { message = "Usuario registrado exitosamente con rol: " + model.Role });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return Unauthorized(new { message = "Credenciales incorrectas" });
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? ""));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo,
                roles = userRoles
            });
        }
    }
}
