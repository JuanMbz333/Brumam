using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaDeseosProductoController : ControllerBase
    {
        private readonly IListaDeseosProductoRepository _listaDeseosProductoRepository;

        public ListaDeseosProductoController(
            IListaDeseosProductoRepository listaDeseosProductoRepository)
        {
            _listaDeseosProductoRepository = listaDeseosProductoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarListaDeseosProducto()
        {
            try
            {
                var data = await _listaDeseosProductoRepository
                    .GetListaDeseosProducto();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerListaDeseosProducto(int id)
        {
            try
            {
                var data = await _listaDeseosProductoRepository
                    .GetListaDeseosProductoById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearListaDeseosProducto(int id)
        {
            try
            {
                var data = await _listaDeseosProductoRepository
                    .GetListaDeseosProductoById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarListaDeseosProducto(int id)
        {
            try
            {
                var data = await _listaDeseosProductoRepository
                    .GetListaDeseosProductoById(id);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(409, ex.Message);
            }
        }
    }
}
