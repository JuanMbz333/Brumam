using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColorController : ControllerBase
    {
        private readonly IColorRepository _ColorRepository;

        public ColorController(IColorRepository colorRepository)
        {
            _ColorRepository = colorRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarColor()
        {
            try
            {
                var data = await _ColorRepository.GetColor();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerColor(int id)
        {
            try
            {
                var data = await _ColorRepository.GetColorById(id);

                if (data == null)
                {
                    return StatusCode(404, "Color no encontrado");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

      
        [HttpPost]
        public async Task<IActionResult> CrearColor([FromBody] Color color)
        {
            try
            {
                if (color == null)
                {
                    return StatusCode(
                        400,
                        "Los datos del color son obligatorios"
                    );
                }

                var data = await _ColorRepository.PostColor(color);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

    
        [HttpPut]
        public async Task<IActionResult> ActualizarColor(
            [FromBody] Color color)
        {
            try
            {
                var data = await _ColorRepository.PutColor(color);

                if (data == null)
                {
                    return StatusCode(404, "Color no encontrado");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarColor(int id)
        {
            try
            {
                var data = await _ColorRepository.DeleteColor(id);

                if (data == null)
                {
                    return StatusCode(404, "Color no encontrado");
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