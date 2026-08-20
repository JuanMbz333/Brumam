using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevolucionController : ControllerBase
    {
        private readonly IDevolucionRepository _DevolucionRepository;

        public DevolucionController(IDevolucionRepository devolucionRepository)
        {
            _DevolucionRepository = devolucionRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarDevolucion()
        {
            var response = await _DevolucionRepository.GetDevolucion();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerDevolucion(int id)
        {
            var responde = await _DevolucionRepository.GetDevolucionById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearDevolcuion([FromBody] Devolucion devolucion)
        {
            var response = await _DevolucionRepository.PostDevolucion(devolucion);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarDevolucion([FromBody] Devolucion devolucion)
        {
            var response = await _DevolucionRepository.PutDevolucion(devolucion);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarDevolcuion(int id)
        {
            var response = await _DevolucionRepository.DeleteDevolucion(id);
            return Ok(response);
        }
    }
}
    
