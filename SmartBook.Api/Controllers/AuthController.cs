using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SmartBook.Application.Services;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unit;
        private readonly JwtService _jwtService;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public AuthController(IUnitOfWork unit, JwtService jwtService)
        {
            _unit = unit;
            _jwtService = jwtService;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = (await _unit.Usuarios.FindAsync(u =>
                u.CorreoInstitucional == request.Email))
                .FirstOrDefault();

            if (usuario == null)
                return Unauthorized(new { message = "Credenciales inválidas" });

            var result = _passwordHasher.VerifyHashedPassword(usuario, usuario.Contrasena, request.Password);
            if (result != PasswordVerificationResult.Success)
                return Unauthorized(new { message = "Credenciales inválidas" });

            if (!usuario.CuentaConfirmada)
                return Unauthorized(new { message = "Cuenta no confirmada" });

            var token = _jwtService.GenerateToken(usuario.Id, usuario.CorreoInstitucional, usuario.Rol);

            return Ok(new
            {
                token,
                usuario = new
                {
                    usuario.Id,
                    usuario.Nombres,
                    usuario.CorreoInstitucional,
                    usuario.Rol
                }
            });
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
