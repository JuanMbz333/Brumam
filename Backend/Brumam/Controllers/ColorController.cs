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
            var response = await _ColorRepository.GetColor();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerColor(int id)
        {
            var responde = await _ColorRepository.GetColorById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearColor([FromBody] Color color)
        {
            var response = await _ColorRepository.PostColor(color);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarColor([FromBody] Color color)
        {
            var response = await _ColorRepository.PutColor(color);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarColor(int id)
        {
            var response = await _ColorRepository.DeleteColor(id);
            return Ok(response);
        }
    }
}

    