using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Ajuste3DController : ControllerBase
    {
        private readonly IAjuste3DRepository _Ajuste3DRepository;

        public Ajuste3DController(IAjuste3DRepository Ajuste3DRepository)
        {
            _Ajuste3DRepository = Ajuste3DRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarAjuste3D()
        {
            var response = await _Ajuste3DRepository.GetAjuste3D();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerAjuste3D(int id)
        {
            var responde = await _Ajuste3DRepository.GetAjuste3DById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearAjuste3D([FromBody] Ajuste3D ajuste3D)
        {
            var response = await _Ajuste3DRepository.PostAjuste3D(ajuste3D);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarAjuste3D([FromBody] Ajuste3D ajuste3D)
        {
            var response = await _Ajuste3DRepository.PutAjuste3D(ajuste3D);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarAjuste3D(int id)
        {
            var response = await _Ajuste3DRepository.DeleteAjuste3D(id);
            return Ok(response);
        }
    }
}


    

