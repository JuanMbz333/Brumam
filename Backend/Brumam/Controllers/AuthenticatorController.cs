using Brumam.Data;
using Brumam.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticatorController : ControllerBase
    {
        private readonly DatabaseService _context;
        private readonly IConfiguration _configuration;

        public AuthenticatorController(DatabaseService context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] Login login)
        {
            try
            {
                if (string.IsNullOrEmpty(login.Correo) || string.IsNullOrEmpty(login.Contraseña))
                {
                    return BadRequest("El correo o contraseña no pueden estar en blanco");
                }

                var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Correo == login.Correo && u.Contraseña == login.Contraseña && u.Estado == true);

                if (usuario == null)
                {
                    return Unauthorized("Correo o contraseña incorrectos.");
                }

                var rol = await _context.Rol
                    .FirstOrDefaultAsync(r => r.IdRol == usuario.IdRol);

                if (rol == null)
                {
                    return Unauthorized("El usuario no tiene un rol válido.");
                }

                var claims = new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        usuario.IdUsuario.ToString()
                    ),

                    new Claim(
                        ClaimTypes.Name,
                        usuario.Nombre
                    ),

                    new Claim(
                        ClaimTypes.Email,
                        usuario.Correo
                    ),

                    new Claim(
                        ClaimTypes.Role,
                        rol.NombreRol
                    )
                };

                var key = _configuration["Jwt:Key"];

                if (string.IsNullOrEmpty(key))
                {
                    return StatusCode(
                        500,
                        "La clave JWT no está configurada."
                    );
                }

                var secretKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(key)
                );

                var signingCredentials = new SigningCredentials(
                    secretKey,
                    SecurityAlgorithms.HmacSha256
                );

                var tokenOptions = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(2),
                    signingCredentials: signingCredentials
                );

                var token = new JwtSecurityTokenHandler()
                    .WriteToken(tokenOptions);

                return Ok(new
                {
                    Token = token,
                    Usuario = usuario.Correo,
                    Rol = rol.NombreRol
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}