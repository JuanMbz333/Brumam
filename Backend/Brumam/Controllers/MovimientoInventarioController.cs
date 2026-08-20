using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientoInventarioController : ControllerBase
    {
        private readonly IMovimientoInventarioRepository _movimientoinventarioRepository;

        public MovimientoInventarioController (IMovimientoInventarioRepository movimientoInventarioRepository)
        {
            _movimientoinventarioRepository = movimientoInventarioRepository;

        }

        [HttpGet]

        public async Task<IActionResult> ListarMovimientoInventario()
        {
            var response = await _movimientoinventarioRepository.GetMovimientoInventario();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerMovimientoInventario (int id)
        {
            var response = await _movimientoinventarioRepository.GetMovimientoInventarioById(id);
            return Ok(response);

        }

        [HttpPost]

        public async Task<IActionResult> CrearMovimientoInventario([FromBody] MovimientoInventario movimientoInventario)
        {
            var response = await _movimientoinventarioRepository.PostMovimientoInventario(movimientoInventario);
            return Ok(response);
        }


    }  
     
}
