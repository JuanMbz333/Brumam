using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DireccionController : ControllerBase
    {
        private readonly IDireccionRepository _direccionRepository;

        public DireccionController(IDireccionRepository direccionRepository)
        {
            _direccionRepository = direccionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarDireccion()
        {
            try
            {
                var data = await _direccionRepository.GetDireccion();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDireccion(int id)
        {
            try
            {
                var data = await _direccionRepository.GetDireccionById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearDireccion(
            [FromBody] Direccion direccion)
        {
            try
            {
                var data = await _direccionRepository.PostDireccion(direccion);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarDireccion(
            [FromBody] Direccion direccion)
        {
            try
            {
                var data = await _direccionRepository.PutDireccion(direccion);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarDireccion(int id)
        {
            try
            {
                var data = await _direccionRepository.DeleteDireccion(id);

                if (data == false)
                {
                    return NotFound("Dirección no encontrada.");
                }

                return Ok("Dirección eliminada correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.GetBaseException().Message);
            }
        }
    }
}