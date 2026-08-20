using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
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
            var response = await _pedidoRepository.GetPedido();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerPedido(int id)
        {
            var response = await _pedidoRepository.GetPedidoById(id);
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> CrearPedido([FromBody] Pedido pedido)
        {
            var response = await _pedidoRepository.PostPedido(pedido);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarPedido([FromBody] Pedido pedido)
        {
            var response = await _pedidoRepository.PutPedido(pedido);
            return Ok(response);
        }
        [HttpDelete]

        public async Task<IActionResult> EliminarPedido(int id)
        {
            var response = await _pedidoRepository.DeletePedido(id);
            return Ok(response);

        }
    }
}
