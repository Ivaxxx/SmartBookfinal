using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Application.Interfaces.Services;

namespace SmartBook.Api.Controllers
{
    [Route("api/clientes")]
    [ApiController]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClientesController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{identificacion}")]
        public async Task<IActionResult> GetByIdentificacion(string identificacion)
        {
            try
            {
                return Ok(await _service.GetByIdentificacionAsync(identificacion));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Cliente no encontrado" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClienteCreateDTO dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByIdentificacion), new { id = result.Id }, result);
        }

        [HttpPut("{identificacion}")]
        public async Task<IActionResult> Update(string identificacion, ClienteUpdateDTO dto)
        {
            var result = await _service.UpdateAsync(identificacion, dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
