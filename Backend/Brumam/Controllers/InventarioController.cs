using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioController : ControllerBase
    {
        private readonly IInventarioRepository _InventarioRepository;

        public InventarioController(IInventarioRepository InventarioRepository)
        {
            _InventarioRepository = InventarioRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarInventario()
        {
            var response = await _InventarioRepository.GetInventario();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerInventario(int id)
        {
            var responde = await _InventarioRepository.GetInventarioById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearInventario([FromBody] Inventario inventario)
        {
            var response = await _InventarioRepository.PostInventario(inventario);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarInventario([FromBody] Inventario inventario)
        {
            var response = await _InventarioRepository.PutInventario(inventario);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarInventario(int id)
        {
            var response = await _InventarioRepository.DeleteInventario(id);
            return Ok(response);
        }
    }
}