using Bruman.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TallaController : ControllerBase
    {
        private readonly ITallaRepository _tallaRepository;

        public TallaController(ITallaRepository tallaRepository)
        {
            _tallaRepository = tallaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTalla()
        {
            try
            {
                var data = await _tallaRepository.GetTalla();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerTalla(int id)
        {
            try
            {
                var data = await _tallaRepository.GetTallaById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearTalla([FromBody] Talla talla)
        {
            try
            {
                var data = await _tallaRepository.PostTalla(talla);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarTalla([FromBody] Talla talla)
        {
            try
            {
                var data = await _tallaRepository.PutTalla(talla);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarTalla(int id)
        {
            try
            {
                var data = await _tallaRepository.DeleteTalla(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}