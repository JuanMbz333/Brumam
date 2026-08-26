using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IDetalleProductoRepository
    {
        Task<IEnumerable<DetalleProducto>> GetDetalleProducto();

        Task<DetalleProducto?> GetDetalleProductoById(int id);

        Task<bool> PostDetalleProducto(DetalleProducto detalleProducto);

        Task<bool> PutDetalleProducto(DetalleProducto detalleProducto);

        Task<bool> DeleteDetalleProducto(int id);
    }
}