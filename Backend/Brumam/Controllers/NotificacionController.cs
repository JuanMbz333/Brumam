using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionController : ControllerBase
    {
        private readonly INotificacionRepository _notificacionRepository;

        public NotificacionController(INotificacionRepository notificacionRepository)
        {
            _notificacionRepository = notificacionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarNotificacion()
        {
            var response = await _notificacionRepository.GetNotificacion();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerNotificacion(int id)
        {
            var response = await _notificacionRepository.GetNotificacionById(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CrearNotificacion([FromBody] Notificacion notificacion)
        {
            var response = await _notificacionRepository.PostNotificacion(notificacion);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarNotificacion([FromBody] Notificacion notificacion)
        {
            var response = await _notificacionRepository.PutNotificacion(notificacion);
            return Ok(response);
        }
        [HttpDelete]

        public async Task<IActionResult> EliminarNotificacion(int id)
        {
            var response = await _notificacionRepository.DeleteNotificacion(id);
            return Ok(response);

        }






    }
}
