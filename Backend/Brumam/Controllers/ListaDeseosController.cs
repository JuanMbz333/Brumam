using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaDeseosController : ControllerBase
    {
        private readonly IListaDeseosRepository _ListaDeseosRepository;

        public ListaDeseosController(
            IListaDeseosRepository ListaDeseosRepository)
        {
            _ListaDeseosRepository = ListaDeseosRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarListaDeseos()
        {
            try
            {
                var data = await _ListaDeseosRepository.GetListaDeseos();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerListaDeseos(int id)
        {
            try
            {
                var data = await _ListaDeseosRepository
                    .GetListaDeseosById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearListaDeseos(
            [FromBody] ListaDeseos listaDeseos)
        {
            try
            {
                var data = await _ListaDeseosRepository
                    .PostListaDeseos(listaDeseos);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.GetBaseException().Message);
            }
        }

            [HttpPut]
            public async Task<IActionResult> ActualizarListaDeseos(
            [FromBody] ListaDeseos listaDeseos)
        {
            try
            {
                var data = await _ListaDeseosRepository
                    .PutListaDeseos(listaDeseos);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarListaDeseos(int id)
        {
            try
            {
                var data = await _ListaDeseosRepository
                    .DeleteListaDeseos(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}