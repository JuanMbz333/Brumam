using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaDeseosController : ControllerBase
    {
        private readonly IListaDeseosRepository _ListaDeseosRepository;

        public ListaDeseosController(IListaDeseosRepository ListaDeseosRepository)
        {
            _ListaDeseosRepository = ListaDeseosRepository;
        }

        [HttpGet]

        public async Task<IActionResult> ListarListaDeseos()
        {
            var response = await _ListaDeseosRepository.GetListaDeseos();
            return Ok(response);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> ObtenerListaDeseos(int id)
        {
            var responde = await _ListaDeseosRepository.GetListaDeseosById(id);
            return Ok(responde);
        }

        [HttpPost]

        public async Task<IActionResult> CrearListaDeseos([FromBody] ListaDeseos listaDeseos)
        {
            var response = await _ListaDeseosRepository.PostListaDeseos(listaDeseos);
            return Ok(response);


        }

        [HttpPut]
        public async Task<IActionResult> ActualizarListaDeseos([FromBody] ListaDeseos listaDeseos)
        {
            var response = await _ListaDeseosRepository.PutListaDeseos(listaDeseos);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarListaDeseos(int id)
        {
            var response = await _ListaDeseosRepository.DeleteListaDeseos(id);
            return Ok(response);
        }
    }
}
