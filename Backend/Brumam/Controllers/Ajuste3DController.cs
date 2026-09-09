using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class Ajuste3DController : ControllerBase
    {
        private readonly IAjuste3DRepository _Ajuste3DRepository;

        public Ajuste3DController(IAjuste3DRepository Ajuste3DRepository)
        {
            _Ajuste3DRepository = Ajuste3DRepository;
        }

        [HttpGet("ListarAjuste3D")]

        public async Task<IActionResult> ListarAjuste3D()
        {
            try
            {
                var data = await _Ajuste3DRepository.GetAjuste3D();
                return Ok(data);
            }

            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet("ObtenerAjuste3D/{id}")]

        public async Task<IActionResult> ObtenerAjuste3D(int id)
        {
            try
            {

                var data = await _Ajuste3DRepository.GetAjuste3DById(id);
                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }


        [HttpPost("CrearAjuste3D")]

        public async Task<IActionResult> CrearAjuste3D([FromBody] Ajuste3D ajuste3D)
        {
            try
            {

                var data = await _Ajuste3DRepository.PostAjuste3D(ajuste3D);
                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

        

        [HttpPut]
        public async Task<IActionResult> ActualizarAjuste3D([FromBody] Ajuste3D ajuste3D)
        {
            try
            {
                var response = await _Ajuste3DRepository.PutAjuste3D(ajuste3D);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarAjuste3D(int id)

        {
            try
            {
                var response = await _Ajuste3DRepository.DeleteAjuste3D(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}




