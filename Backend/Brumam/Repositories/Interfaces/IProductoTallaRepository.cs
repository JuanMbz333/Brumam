using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IProductoTallaRepository
    {
        Task<List<ProductoTalla>> GetProductoTalla();
        Task<ProductoTalla> GetProductoTallaById(int id);
        Task<ProductoTalla> PostProductoTalla(ProductoTalla productoTalla);
        Task<ProductoTalla> PutProductoTalla(ProductoTalla productoTalla);
        Task<ProductoTalla> DeleteProductoTalla(int id);
    }
}