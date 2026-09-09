using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IMovimientoInventarioRepository
    {
        Task<List<MovimientoInventario>> GetMovimientoInventario();
        Task<MovimientoInventario> GetMovimientoInventarioById(int id);
        Task<MovimientoInventario> PostMovimientoInventario(MovimientoInventario movimientoInventario);
        Task<bool> PutMovimientoInventario(MovimientoInventario movimientoInventario);
    }
}