using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface ICarritoProductoTallaRepository
    {
        Task<List<DetalleCarrito>> GetCarritoProductoTalla();
        Task<DetalleCarrito> GetCarritoProductoTallaById(int id);
        Task<DetalleCarrito> PostCarritoProductoTalla(DetalleCarrito carritoProductoTalla);
        Task<DetalleCarrito> PutCarritoProductoTalla(DetalleCarrito carritoProductoTalla);
        Task<DetalleCarrito> DeleteCarritoProductoTalla(int id);
    }
}