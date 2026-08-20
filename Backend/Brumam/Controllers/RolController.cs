using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly IRolRepository _rolRepository;

        public RolController(IRolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarRol()
        {
            var response = await _rolRepository.GetRol();
            return Ok(response);

        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerRol(int id)
        {
            var response = await _rolRepository.GetRolById(id);
            return Ok(response);
        }

        [HttpPost]

        public async Task<IActionResult> CrearRol([FromBody] Rol rol)
        {
            var response = await _rolRepository.PostRol(rol);
            return Ok(response);
        }
        [HttpPut]

        public async Task<IActionResult> ActualizarRol([FromBody] Rol rol)
        {
            var response = await _rolRepository.PutRol(rol);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarRol(int id)
        {
            var response = await _rolRepository.DeleteRol(id);
            return Ok(response);
        }
    }
}


