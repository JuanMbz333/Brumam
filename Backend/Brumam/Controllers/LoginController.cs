using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginRepository _loginRepository;

        public LoginController(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarLogin()
        {
            try
            {
                var data = await _loginRepository.GetLogin();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerLogin(int id)
        {
            try
            {
                var data = await _loginRepository.GetLoginById(id);

                if (data == null)
                {
                    return NotFound("Login no encontrado.");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearLogin([FromBody] Login login)
        {
            try
            {
                var data = await _loginRepository.PostLogin(login);

                if (data == true)
                {
                    return Ok("Login creado correctamente.");
                }

                return BadRequest("No se pudo crear el login.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarLogin([FromBody] Login login)
        {
            try
            {
                var data = await _loginRepository.PutLogin(login);

                if (data == false)
                {
                    return NotFound("Login no encontrado.");
                }

                return Ok("Login actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarLogin(int id)
        {
            try
            {
                var data = await _loginRepository.DeleteLogin(id);

                if (data == false)
                {
                    return NotFound("Login no encontrado.");
                }

                return Ok("Login eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}