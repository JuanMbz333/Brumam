using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioController : ControllerBase
    {
        private readonly IInventarioRepository _InventarioRepository;

        public InventarioController(IInventarioRepository InventarioRepository)
        {
            _InventarioRepository = InventarioRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarInventario()
        {
            try
            {
                var data = await _InventarioRepository.GetInventario();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerInventario(int id)
        {
            try
            {
                var data = await _InventarioRepository.GetInventarioById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearInventario(
            [FromBody] Inventario inventario)
        {
            try
            {
                var data = await _InventarioRepository
                    .PostInventario(inventario);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarInventario(
            [FromBody] Inventario inventario)
        {
            try
            {
                var data = await _InventarioRepository
                    .PutInventario(inventario);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarInventario(int id)
        {
            try
            {
                var data = await _InventarioRepository
                    .DeleteInventario(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}