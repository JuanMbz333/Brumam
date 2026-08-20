using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoColorController : ControllerBase
    {
        private readonly IProductoColorRepository _productocolorRepository;

        public ProductoColorController(IProductoColorRepository productocolorRepository)
        {
            _productocolorRepository = productocolorRepository;
        }
        [HttpGet]

        public async Task<IActionResult> ListarProductoColor()
        {
            var response = await _productocolorRepository.GetProductoColor();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerProductoColor(int id)
        {
            var response = await _productocolorRepository.GetProductoColorById(id);
            return Ok(response);
        }

        [HttpPost]

        public async Task<IActionResult> CrearProductoColor([FromBody] ProductoColor productocolor)
        {
            var response = await _productocolorRepository.PutProductoColor(productocolor);
            return Ok(response);
        }

        [HttpPut]

        public async Task<IActionResult> ActualizarProductoColor([FromBody] ProductoColor productocolor)
        {
            var response = await _productocolorRepository.PutProductoColor(productocolor);
            return Ok(response);
        }
        [HttpDelete]

        public async Task<IActionResult> EliminarProducto(int id)
        {
            var response = await _productocolorRepository.DeleteProductoColor(id);
            return Ok(response);
        }


    }

}

