using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IProductoColorRepository
    {
        Task<List<ProductoColor>> GetProductoColor();
        Task<ProductoColor> GetProductoColorById(int id);
        Task<ProductoColor> PostProductoColor(ProductoColor productoColor);
        Task<ProductoColor> PutProductoColor(ProductoColor productoColor);
        Task<ProductoColor> DeleteProductoColor(int id);
    }
}