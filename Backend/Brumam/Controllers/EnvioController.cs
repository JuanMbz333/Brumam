using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvioController : ControllerBase
    {
        private readonly IEnvioRepository _EnvioRepository;

        public EnvioController(IEnvioRepository envioRepository)
        {
            _EnvioRepository = envioRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarEnvio()
        {
            try
            {
                var data = await _EnvioRepository.GetEnvio();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerEnvio(int id)
        {
            try
            {
                var data = await _EnvioRepository.GetEnvioById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearEnvio([FromBody] Envio envio)
        {
            try
            {
                var data = await _EnvioRepository.PostEnvio(envio);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarEnvio(
            [FromBody] Envio envio)
        {
            try
            {
                var data = await _EnvioRepository.PutEnvio(envio);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarEnvio(int id)
        {
            try
            {
                var data = await _EnvioRepository.DeleteEnvio(id);

                if (data == null)
                {
                    return NotFound("Envío no encontrado.");
                }

                return Ok("Envío eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.GetBaseException().Message);
            }
        }
    }
}