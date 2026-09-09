using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagenProductoController : ControllerBase
    {
        private readonly IImagenProductoRepository _ImagenProductoRepository;

        public ImagenProductoController(
            IImagenProductoRepository ImagenProductoRepository)
        {
            _ImagenProductoRepository = ImagenProductoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarInventario()
        {
            try
            {
                var data = await _ImagenProductoRepository.GetImagenProducto();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerImagenProducto(int id)
        {
            try
            {
                var data = await _ImagenProductoRepository
                    .GetImagenProductoById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearImagenProducto(
     [FromBody] ImagenProducto imagenProducto)
        {
            try
            {
                var data = await _ImagenProductoRepository
                    .PostImagenProducto(imagenProducto);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> ActualizarImagenProducto(
            [FromBody] ImagenProducto imagenProducto)
        {
            try
            {
                var data = await _ImagenProductoRepository
                    .PutImagenProducto(imagenProducto);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarImagenProducto(int id)
        {
            try
            {
                var data = await _ImagenProductoRepository
                    .DeleteImagenProducto(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}