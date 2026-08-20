using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Brumam.Entidades;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaDeseosProductoController : ControllerBase
    {
        private readonly IListaDeseosProductoRepository _listaDeseosProductoRepository;

        public ListaDeseosProductoController(IListaDeseosProductoRepository listaDeseosProductoRepository)
        {
            _listaDeseosProductoRepository = listaDeseosProductoRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarListaDeseosProducto()
        {
            var response = await _listaDeseosProductoRepository.GetListaDeseosProducto();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerListaDeseosProducto(int id)
        {
            var response = await _listaDeseosProductoRepository.GetListaDeseosProductoById(id);
            return Ok(response);

        }

        [HttpPost]

        public async Task<IActionResult> CrearListaDeseosProducto(int id) 
        {
            var response = await _listaDeseosProductoRepository.GetListaDeseosProductoById(id);
            return Ok(response);

        }

        [HttpDelete]

        public async Task <IActionResult> EliminarListaDeseosProducto (int id)
        {
            var response = await _listaDeseosProductoRepository.GetListaDeseosProductoById(id);
            return Ok(response);

        }
    }
}
