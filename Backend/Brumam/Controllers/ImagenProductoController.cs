using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagenProductoController : ControllerBase
    {
        private readonly IImagenProductoRepository _ImagenProductoRepository;

        public ImagenProductoController(IImagenProductoRepository ImagenProductoRepository)
        {
            _ImagenProductoRepository = ImagenProductoRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarInventario()
        {
            var response = await _ImagenProductoRepository.GetImagenProducto();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerImagenProducto(int id)
        {
            var responde = await _ImagenProductoRepository.GetImagenProductoById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearImagenProducto([FromBody] ImagenProducto imagenProducto)
        {
            var response = await _ImagenProductoRepository.PostImagenProducto(imagenProducto);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarImagenProducto([FromBody] ImagenProducto imagenProducto)
        {
            var response = await _ImagenProductoRepository.PutImagenProducto(imagenProducto);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarImagenProducto(int id)
        {
            var response = await _ImagenProductoRepository.DeleteImagenProducto(id);
            return Ok(response);
        }
    }
}