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
            try
            {
                var data = await _CategoriaRepository.GetCategoria();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCategoria(int id)
        {
            try
            {
                var data = await _CategoriaRepository.GetCategoriaById(id);

                if (data == null)
                {
                    return StatusCode(404, "Categoria no encontrada");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

      
        [HttpPost]
        public async Task<IActionResult> CrearCategoria(
            [FromBody] Categoria categoria)
        {
            try
            {
                if (categoria == null)
                {
                    return StatusCode(400, "Los datos de la categoria son obligatorios");
                }

                var data = await _CategoriaRepository.PostCategoria(categoria);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

       
        [HttpPut]
        public async Task<IActionResult> ActualizarCategoria(
            [FromBody] Categoria categoria)
        {
            try
            {
                var data = await _CategoriaRepository.PutCategoria(categoria);

                if (data == null)
                {
                    return StatusCode(404, "Categoria no encontrada");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            try
            {
                var data = await _CategoriaRepository.DeleteCategoria(id);

                if (data == null)
                {
                    return StatusCode(404, "Categoria no encontrada");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.GetBaseException().Message);
            }
        }
        
    }
}
