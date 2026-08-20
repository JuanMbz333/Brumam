using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvioController : ControllerBase
    {
        private readonly IEnvioRepository _EnvioRepository;

        public EnvioController(IEnvioRepository envioRepository)
        {
            _EnvioRepository = envioRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarEnvio()
        {
            var response = await _EnvioRepository.GetEnvio();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerEnvio(int id)
        {
            var responde = await _EnvioRepository.GetEnvioById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearEnvio([FromBody] Envio envio)
        {
            var response = await _EnvioRepository.PostEnvio(envio);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarEnvio([FromBody] Envio envio)
        {
            var response = await _EnvioRepository.PutEnvio(envio);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarEnvio(int id)
        {
            var response = await _EnvioRepository.DeleteEnvio(id);
            return Ok(response);
        }
    }
}
    
