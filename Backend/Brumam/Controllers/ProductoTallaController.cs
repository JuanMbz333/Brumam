using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoTallaController : ControllerBase
    {
        private readonly IProductoTallaRepository _productoTallaRepository;
        public ProductoTallaController(IProductoTallaRepository ProductoTallaRepository)
        {
            _productoTallaRepository = ProductoTallaRepository;
        }
        [HttpGet]
        public async Task<IActionResult> ListarProductoTalla()
        {
            var response = await _productoTallaRepository.GetProductoTalla();
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerProveedor(int id)
        {
            var response = await _productoTallaRepository.GetProductoTallaById(id);
            return Ok(response);

        }
        [HttpPost]
        public async Task<IActionResult> CrearProductoTalla([FromBody] ProductoTalla productoTalla)
        {
            var response = await _productoTallaRepository.PostProductoTalla(productoTalla);
            return Ok(response);
        }
        [HttpPut]
        public async Task<IActionResult> ActualizarProductoTalla([FromBody] ProductoTalla productoTalla)
        {
            var response = await _productoTallaRepository.PutProductoTalla(productoTalla);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarProductoTalla(int id)
        {
            var response = await _productoTallaRepository.DeleteProductoTalla(id);
            return Ok(response);
        }
    }
}

        
    

