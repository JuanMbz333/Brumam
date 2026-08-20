using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface ICarritoRepository
    {
        Task<List<Carrito>> GetCarrito();
        Task<Carrito> GetCarritoById(int id);
        Task<Carrito> PostCarrito(Carrito carrito);
        Task<Carrito> PutCarrito(Carrito carrito);
        Task<Carrito> DeleteCarrito(int id);
    }
}