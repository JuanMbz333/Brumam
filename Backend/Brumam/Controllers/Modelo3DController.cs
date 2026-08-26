using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Modelo3DController : ControllerBase
    {
        private readonly IModelo3DRepository _modelo3DRepository;

        public Modelo3DController(IModelo3DRepository modelo3DRepository)
        {
            _modelo3DRepository = modelo3DRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarModelo3D()
        {
            try
            {
                var data = await _modelo3DRepository.GetModelo3D();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerModelo3D(int id)
        {
            try
            {
                var data = await _modelo3DRepository.GetModelo3DById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearModelo3D(
            [FromBody] Modelo3D modelo3D)
        {
            try
            {
                var data = await _modelo3DRepository.PostModelo3D(modelo3D);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarModelo3D(
            [FromBody] Modelo3D modelo3D)
        {
            try
            {
                var data = await _modelo3DRepository.PutModelo3D(modelo3D);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarModelo3D(int id)
        {
            try
            {
                var data = await _modelo3DRepository.DeleteModelo3D(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}