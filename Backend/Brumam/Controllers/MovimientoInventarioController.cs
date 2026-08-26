using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientoInventarioController : ControllerBase
    {
        private readonly IMovimientoInventarioRepository _movimientoinventarioRepository;

        public MovimientoInventarioController(
            IMovimientoInventarioRepository movimientoInventarioRepository)
        {
            _movimientoinventarioRepository = movimientoInventarioRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarMovimientoInventario()
        {
            try
            {
                var data = await _movimientoinventarioRepository
                    .GetMovimientoInventario();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerMovimientoInventario(int id)
        {
            try
            {
                var data = await _movimientoinventarioRepository
                    .GetMovimientoInventarioById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearMovimientoInventario(
            [FromBody] MovimientoInventario movimientoInventario)
        {
            try
            {
                var data = await _movimientoinventarioRepository
                    .PostMovimientoInventario(movimientoInventario);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
    }
}