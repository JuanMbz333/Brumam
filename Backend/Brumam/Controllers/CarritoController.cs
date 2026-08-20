using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoRepository _CarritoRepository;

        public CarritoController(ICarritoRepository carritoRepository)
        {
            _CarritoRepository = carritoRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarCarrito()
        {
            var response = await _CarritoRepository.GetCarrito();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerCarrito(int id)
        {
            var responde = await _CarritoRepository.GetCarritoById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearCarrito([FromBody] Carrito carrito)
        {
            var response = await _CarritoRepository.PostCarrito(carrito);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCarrito([FromBody] Carrito carrito)
        {
            var response = await _CarritoRepository.PutCarrito(carrito);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarCarritoProductoTalla(int id)
        {
            var response = await _CarritoRepository.DeleteCarrito(id);
            return Ok(response);
        }
    }
}
