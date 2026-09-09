using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevolucionController : ControllerBase
    {
        private readonly IDevolucionRepository _DevolucionRepository;

        public DevolucionController(IDevolucionRepository devolucionRepository)
        {
            _DevolucionRepository = devolucionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarDevolucion()
        {
            try
            {
                var data = await _DevolucionRepository.GetDevolucion();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDevolucion(int id)
        {
            try
            {
                var data = await _DevolucionRepository.GetDevolucionById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearDevolcuion(
            [FromBody] Devolucion devolucion)
        {
            try
            {
                var data = await _DevolucionRepository.PostDevolucion(devolucion);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarDevolucion(
            [FromBody] Devolucion devolucion)
        {
            try
            {
                var data = await _DevolucionRepository.PutDevolucion(devolucion);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarDevolcuion(int id)
        {
            try
            {
                var data = await _DevolucionRepository.DeleteDevolucion(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}