using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoRepository _carritoRepository;

        public CarritoController(ICarritoRepository carritoRepository)
        {
            _carritoRepository = carritoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarCarrito()
        {
            try
            {
                var data = await _carritoRepository.GetCarrito();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCarrito(int id)
        {
            try
            {
                var data = await _carritoRepository.GetCarritoById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearCarrito([FromBody] Carrito carrito)
        {
            try
            {
                var data = await _carritoRepository.PostCarrito(carrito);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCarrito([FromBody] Carrito carrito)
        {
            try
            {
                var data = await _carritoRepository.PutCarrito(carrito);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCarrito(int id)
        {
            try
            {
                var data = await _carritoRepository.DeleteCarrito(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.GetBaseException().Message);
            }
        }
    }
}