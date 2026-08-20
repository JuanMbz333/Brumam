using Bruman.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TallaController : ControllerBase
    {
        private readonly ITallaRepository _tallaRepository;

        public TallaController(ITallaRepository tallaRepository)
        {
            _tallaRepository = tallaRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarTalla()
        {
            var reponse = await _tallaRepository.GetTalla();
            return Ok(reponse);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerTalla(int id)
        {
            var reponse = await _tallaRepository.GetTallaById(id);
            return Ok(reponse);
        }

        [HttpPost]
        public async Task<IActionResult> CrearTalla([FromBody] Talla talla)
        {
            var reponse = await _tallaRepository.PostTalla(talla);
            return Ok(reponse);
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarTalla([FromBody] Talla talla)
        {
            var reponse = await _tallaRepository.PutTalla(talla);
            return Ok(reponse);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarTalla(int id)
        {
            var response = await _tallaRepository.DeleteTalla(id);
            return Ok(response);

        }
    }
}

