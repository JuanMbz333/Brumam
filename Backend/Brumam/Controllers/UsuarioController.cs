using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarUsuario()
        {
            try
            {
                var data = await _usuarioRepository.GetUsuario();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerUsuario(int id)
        {
            try
            {
                var data = await _usuarioRepository.GetUsuarioById(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario(
            [FromBody] Usuario usuario)
        {
            try
            {
                var data = await _usuarioRepository.PostUsuario(usuario);
                return Ok(data);
            }
            catch (Exception ex)
            {      
              return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
        

        [HttpPut]
        public async Task<IActionResult> ActualizarUsuario(
            [FromBody] Usuario usuario)
        {
            try
            {
                var data = await _usuarioRepository.PutUsuario(usuario);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            try
            {
                var data = await _usuarioRepository.DeleteUsuario(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}



