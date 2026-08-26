using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IDetalleCarritoRepository
    {
        Task<IEnumerable<DetalleCarrito>> GetDetalleCarrito();

        Task<DetalleCarrito?> GetDetalleCarritoById(int id);

        Task<bool> PostDetalleCarrito(DetalleCarrito detalleCarrito);

        Task<bool> PutDetalleCarrito(DetalleCarrito detalleCarrito);

        Task<bool> DeleteDetalleCarrito(int id);
    }
}