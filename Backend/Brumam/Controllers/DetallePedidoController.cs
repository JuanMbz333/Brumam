using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetallePedidoController : ControllerBase
    {
        private readonly IDetallePedidoRepository _detallePedidoRepository;

        public DetallePedidoController(
            IDetallePedidoRepository detallePedidoRepository)
        {
            _detallePedidoRepository = detallePedidoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarDetallePedido()
        {
            try
            {
                var data = await _detallePedidoRepository.GetDetallePedido();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDetallePedido(int id)
        {
            try
            {
                var data = await _detallePedidoRepository
                    .GetDetallePedidoById(id);

                if (data == null)
                {
                    return StatusCode(
                        404,
                        "Detalle del pedido no encontrado"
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
        public async Task<IActionResult> CrearDetallePedido(
            [FromBody] DetallePedido detallePedido)
        {
            try
            {
                if (detallePedido == null)
                {
                    return StatusCode(
                        400,
                        "Los datos del detalle del pedido son obligatorios"
                    );
                }

                var data = await _detallePedidoRepository
                    .PostDetallePedido(detallePedido);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarDetallePedido(
            [FromBody] DetallePedido detallePedido)
        {
            try
            {
                var data = await _detallePedidoRepository
                    .PutDetallePedido(detallePedido);

                if (!data)
                {
                    return StatusCode(
                        404,
                        "Detalle del pedido no encontrado"
                    );
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarDetallePedido(int id)
        {
            try
            {
                var data = await _detallePedidoRepository
                    .DeleteDetallePedido(id);

                if (!data)
                {
                    return StatusCode(
                        404,
                        "Detalle del pedido no encontrado"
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