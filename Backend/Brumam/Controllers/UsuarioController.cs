using Bruman.Repositories;
using Bruman.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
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
            var response = await _usuarioRepository.GetUsuario();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerUsuario(int id)
        {
            var responde = await _usuarioRepository.GetUsuarioById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearUsuario([FromBody] Usuario usuario)
        {
            var response = await _usuarioRepository.PostUsuario(usuario);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarUsuario([FromBody] Usuario usuario)
        {
            var response = await _usuarioRepository.PutUsuario(usuario);
            return Ok(response);
        }
            [HttpDelete]
                public async Task<IActionResult> EliminarUsuario(int id)
            {
                var response = await _usuarioRepository.DeleteUsuario(id);
                return Ok(response); }
        }
    }

    
    
