using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoProductoTallaController : ControllerBase
    {
        private readonly ICarritoProductoTallaRepository _CarritoProductoTallaRepository;

        public CarritoProductoTallaController(ICarritoProductoTallaRepository carritoProductoTallaRepository)
        {
            _CarritoProductoTallaRepository = carritoProductoTallaRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarCarritoProductoTalla()
        {
            var response = await _CarritoProductoTallaRepository.GetCarritoProductoTalla();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerCarritoProductoTalla(int id)
        {
            var responde = await _CarritoProductoTallaRepository.GetCarritoProductoTallaById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearCarritoProductoTalla([FromBody] CarritoProductoTalla carritoProductoTalla)
        {
            var response = await _CarritoProductoTallaRepository.PostCarritoProductoTalla(carritoProductoTalla);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCarritoProductoTalla([FromBody] CarritoProductoTalla carritoProductoTalla)
        {
            var response = await _CarritoProductoTallaRepository.PutCarritoProductoTalla(carritoProductoTalla);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarCarritoProductoTalla(int id)
        {
            var response = await _CarritoProductoTallaRepository.DeleteCarritoProductoTalla(id);
            return Ok(response);
        }
    }
}
