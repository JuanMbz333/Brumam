using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface ICarritoProductoTallaRepository
    {
        Task<List<CarritoProductoTalla>> GetCarritoProductoTalla();
        Task<CarritoProductoTalla> GetCarritoProductoTallaById(int id);
        Task<CarritoProductoTalla> PostCarritoProductoTalla(CarritoProductoTalla carritoProductoTalla);
        Task<CarritoProductoTalla> PutCarritoProductoTalla(CarritoProductoTalla carritoProductoTalla);
        Task<CarritoProductoTalla> DeleteCarritoProductoTalla(int id);
    }
}