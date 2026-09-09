using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedidasCorporalesController : ControllerBase
    {
        private readonly IMedidasCorporalesRepository _medidasCorporalesRepository;

        public MedidasCorporalesController(
            IMedidasCorporalesRepository medidasCorporalesRepository)
        {
            _medidasCorporalesRepository = medidasCorporalesRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarMedidasCorporales()
        {
            try
            {
                var data = await _medidasCorporalesRepository
                    .GetMedidasCorporales();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerMedidasCorporales(int id)
        {
            try
            {
                var data = await _medidasCorporalesRepository
                    .GetMedidasCorporalesById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CrearMedidasCorporales(
            [FromBody] MedidasCorporales medidasCorporales)
        {
            try
            {
                var data = await _medidasCorporalesRepository
                    .PostMedidasCorporales(medidasCorporales);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarMedidasCorporales(
            [FromBody] MedidasCorporales medidasCorporales)
        {
            try
            {
                var data = await _medidasCorporalesRepository
                    .PutMedidasCorporales(medidasCorporales);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarMedidasCorporales(int id)
        {
            try
            {
                var data = await _medidasCorporalesRepository
                    .DeleteMedidasCorporales(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}