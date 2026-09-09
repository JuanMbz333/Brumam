using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionController : ControllerBase
    {
        private readonly INotificacionRepository _notificacionRepository;

        public NotificacionController(
            INotificacionRepository notificacionRepository)
        {
            _notificacionRepository = notificacionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarNotificacion()
        {
            try
            {
                var data = await _notificacionRepository.GetNotificacion();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.GetBaseException().Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerNotificacion(int id)
        {
            try
            {
                var data = await _notificacionRepository
                    .GetNotificacionById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearNotificacion(
            [FromBody] Notificacion notificacion)
        {
            try
            {
                var data = await _notificacionRepository
                    .PostNotificacion(notificacion);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarNotificacion(
            [FromBody] Notificacion notificacion)
        {
            try
            {
                var data = await _notificacionRepository
                    .PutNotificacion(notificacion);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarNotificacion(int id)
        {
            try
            {
                var data = await _notificacionRepository
                    .DeleteNotificacion(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}