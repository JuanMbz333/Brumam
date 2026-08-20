using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IInventarioRepository
    {
        Task<List<Inventario>> GetInventario();
        Task<Inventario> GetInventarioById(int id);
        Task<Inventario> PostInventario(Inventario inventario);
        Task<Inventario> PutInventario(Inventario inventario);
        Task<Inventario> DeleteInventario(int id);
    }
}