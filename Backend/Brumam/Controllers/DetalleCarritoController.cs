using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleCarritoController : ControllerBase
    {
        private readonly IDetalleCarritoRepository _detalleCarritoRepository;

        public DetalleCarritoController(
            IDetalleCarritoRepository detalleCarritoRepository)
        {
            _detalleCarritoRepository = detalleCarritoRepository;
        }

        
        [HttpGet]
        public async Task<IActionResult> ListarDetalleCarrito()
        {
            try
            {
                var data = await _detalleCarritoRepository.GetDetalleCarrito();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDetalleCarrito(int id)
        {
            try
            {
                var data = await _detalleCarritoRepository
                    .GetDetalleCarritoById(id);

                if (data == null)
                {
                    return StatusCode(
                        404,
                        "Detalle del carrito no encontrado"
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
        public async Task<IActionResult> CrearDetalleCarrito(
            [FromBody] DetalleCarrito detalleCarrito)
        {
            try
            {
                if (detalleCarrito == null)
                {
                    return StatusCode(
                        400,
                        "Los datos del detalle del carrito son obligatorios"
                    );
                }

                var data = await _detalleCarritoRepository
                    .PostDetalleCarrito(detalleCarrito);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarDetalleCarrito(
            [FromBody] DetalleCarrito detalleCarrito)
        {
            try
            {
                var data = await _detalleCarritoRepository
                    .PutDetalleCarrito(detalleCarrito);

                if (!data)
                {
                    return StatusCode(
                        404,
                        "Detalle del carrito no encontrado"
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
        public async Task<IActionResult> EliminarDetalleCarrito(int id)
        {
            try
            {
                var data = await _detalleCarritoRepository
                    .DeleteDetalleCarrito(id);

                if (!data)
                {
                    return StatusCode(
                        404,
                        "Detalle del carrito no encontrado"
                    );
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}