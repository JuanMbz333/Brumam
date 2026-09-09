using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleProductoController : ControllerBase
    {
        private readonly IDetalleProductoRepository _detalleProductoRepository;

        public DetalleProductoController(
            IDetalleProductoRepository detalleProductoRepository)
        {
            _detalleProductoRepository = detalleProductoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarDetalleProducto()
        {
            try
            {
                var data = await _detalleProductoRepository.GetDetalleProducto();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDetalleProducto(int id)
        {
            try
            {
                var data = await _detalleProductoRepository
                    .GetDetalleProductoById(id);

                if (data == null)
                {
                    return StatusCode(
                        404,
                        "Detalle del producto no encontrado"
                    );
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearDetalleProducto(
            [FromBody] DetalleProducto detalleProducto)
        {
            try
            {
                if (detalleProducto == null)
                {
                    return StatusCode(
                        400,
                        "Los datos del detalle del producto son obligatorios"
                    );
                }

                var data = await _detalleProductoRepository
                    .PostDetalleProducto(detalleProducto);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarDetalleProducto(
            [FromBody] DetalleProducto detalleProducto)
        {
            try
            {
                var data = await _detalleProductoRepository
                    .PutDetalleProducto(detalleProducto);

                if (!data)
                {
                    return StatusCode(
                        404,
                        "Detalle del producto no encontrado"
                    );
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.GetBaseException().Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarDetalleProducto(int id)
        {
            try
            {
                var data = await _detalleProductoRepository
                    .DeleteDetalleProducto(id);

                if (!data)
                {
                    return StatusCode(
                        404,
                        "Detalle del producto no encontrado"
                    );
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.GetBaseException().Message);
            }
        }
    }
}