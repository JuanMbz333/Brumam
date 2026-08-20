using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaRepository _CategoriaRepository;

        public CategoriaController(ICategoriaRepository categoriaRepository)
        {
            _CategoriaRepository = categoriaRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarCategoria()
        {
            var response = await _CategoriaRepository.GetCategoria();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerCategoria(int id)
        {
            var responde = await _CategoriaRepository.GetCategoriaById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearCategoria([FromBody] Categoria categoria)
        {
            var response = await _CategoriaRepository.PostCategoria(categoria);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCategoria([FromBody] Categoria categoria)
        {
            var response = await _CategoriaRepository.PutCategoria(categoria);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            var response = await _CategoriaRepository.DeleteCategoria(id);
            return Ok(response);
        }
    }
}
