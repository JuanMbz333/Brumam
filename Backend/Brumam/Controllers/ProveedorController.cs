using Brumam.Entidades;
using Brumam.Repositories;
using Brumam.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Brumam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        private readonly IProveedorRepository _proveedorRepository;
        public ProveedorController(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }
        [HttpGet]
        public async Task<IActionResult> ListarProveedor()
        {
            var response = await _proveedorRepository.GetProveedor();
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerProveedor(int id)
        {
            var response = await _proveedorRepository.GetProveedorById(id);
            return Ok(response);

        }
        [HttpPost]
        public async Task<IActionResult> CrearProveedor([FromBody] Proveedor proveedor)
        {
            var response = await _proveedorRepository.PostProveedor(proveedor);
            return Ok(response);
        }
        [HttpPut]
        public async Task<IActionResult> ActualizarProveedor([FromBody] Proveedor proveedor)
        {
            var response = await _proveedorRepository.PutProveedor(proveedor);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarProveedor(int id)
        {
            var response = await _proveedorRepository.DeleteProveedor(id);
            return Ok(response);

        }
    }
}
