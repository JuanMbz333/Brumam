using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
       
            private readonly IPagoRepository _pagoRepository;

            public PagoController(IPagoRepository pagoRepository)
            {
                _pagoRepository = pagoRepository;
            }

            [HttpGet]
            public async Task<IActionResult> ListarPago()
            {
                var response = await _pagoRepository.GetPago();
                return Ok(response);
            }

            [HttpGet("{id}")]

            public async Task<IActionResult> ObtenerPago(int id)
            {
                var response = await _pagoRepository.GetPagoById(id);
                return Ok(response);
            }
            [HttpPost]
            public async Task<IActionResult> CrearPago([FromBody] Pago pago)
            {
                var response = await _pagoRepository.PostPago(pago);
                return Ok(response);
            }

           
            
        }
    }
