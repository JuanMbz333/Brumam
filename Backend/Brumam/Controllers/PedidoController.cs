using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoController(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarPedido()
        {
            try
            {
                var data = await _pedidoRepository.GetPedido();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPedido(int id)
        {
            try
            {
                var data = await _pedidoRepository.GetPedidoById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearPedido([FromBody] Pedido pedido)
        {
            try
            {
                var data = await _pedidoRepository.PostPedido(pedido);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);

            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarPedido(
        [FromBody] Pedido pedido)
        {
            try
            {
                var data = await _pedidoRepository.PutPedido(pedido);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarPedido(int id)
        {
            try
            {
                var data = await _pedidoRepository.DeletePedido(id);

                if (data == null)
                {
                    return NotFound("Pedido no encontrado.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
        
    
 
