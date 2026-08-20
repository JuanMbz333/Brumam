using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedidasCorporalesController : ControllerBase
    {

            private readonly IMedidasCorporalesRepository _medidasCorporalesRepository;

            public MedidasCorporalesController(IMedidasCorporalesRepository medidasCorporalesRepository)
            {
                _medidasCorporalesRepository = medidasCorporalesRepository;
            }

            [HttpGet]

            public async Task<IActionResult> ListarMedidasCorporales()
            {
                var response = await _medidasCorporalesRepository.GetMedidasCorporales();
                return Ok(response);
            }

            [HttpGet("{id}")]

            public async Task<IActionResult> ObtenerMedidasCorporales(int id)
            {
                var responde = await _medidasCorporalesRepository.GetMedidasCorporalesById(id);
                return Ok(responde);
            }

            [HttpPost]

            public async Task<IActionResult> CrearMedidasCorporales([FromBody] MedidasCorporales medidasCorporales)
            {
                var response = await _medidasCorporalesRepository.PostMedidasCorporales(medidasCorporales);
                return Ok(response);


            }

            [HttpPut]
            public async Task<IActionResult> ActualizarMedidasCorporales([FromBody] MedidasCorporales medidasCorporales)
            {
                var response = await _medidasCorporalesRepository.PutMedidasCorporales(medidasCorporales);
                return Ok(response);
            }
            [HttpDelete]
            public async Task<IActionResult> EliminarMedidasCorporales(int id)
            {
                var response = await _medidasCorporalesRepository.DeleteMedidasCorporales(id);
                return Ok(response);
            }
        }
    }


