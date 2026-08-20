using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IProductoRepository
    {
        Task<List<Producto>> GetProducto();
        Task<Producto> GetProductoById(int id);
        Task<Producto> PostProducto(Producto producto);
        Task<Producto> PutProducto(Producto producto);
        Task<Producto> DeleteProducto(int id);
    }
}