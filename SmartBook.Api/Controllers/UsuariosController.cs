using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Application.Interfaces.Services;

namespace SmartBook.Api.Controllers
{
    [Route("api/usuarios")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());


        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpGet("verify-email")]
        public async Task<IActionResult> Confirm([FromQuery] string email, [FromQuery] string token)
        {
            var result = await _service.VerificarCuentaAsync(token, email);
            if (!result)
                return BadRequest(new { message = "Token inválido o expirado" });

            return Ok(new { message = "Correo confirmado" });
        }

        [HttpPost]
        public async Task<IActionResult> Create(UsuarioCreateDTO dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
