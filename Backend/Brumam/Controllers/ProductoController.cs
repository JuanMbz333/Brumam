using Brumam.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;
using Brumam.Repositories.Interfaces;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }


        [HttpGet]

        public async Task<IActionResult> ListarProducto()
        {
            var response = await _productoRepository.GetProducto();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerProducto(int id)
        {
            var response = await _productoRepository.GetProductoById(id);
            return Ok(response);
        }

        [HttpPost]

        public async Task<IActionResult> CrearProducto([FromBody] Producto producto)
        {
            var response = await _productoRepository.PostProducto(producto);
            return Ok(response);
        }

        [HttpPut]

        public async Task<IActionResult> ActualizarProducto([FromBody] Producto producto)
        {
            var response = await _productoRepository.PostProducto(producto);
            return Ok(response);
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var response = await _productoRepository.DeleteProducto(id);
            return Ok(response);
            
        }
    }
}