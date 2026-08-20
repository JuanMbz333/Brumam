using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IDevolucionRepository
    {
        Task<List<Devolucion>> GetDevolucion();
        Task<Devolucion> GetDevolucionById(int id);
        Task<Devolucion> PostDevolucion(Devolucion devolucion);
        Task<Devolucion> PutDevolucion(Devolucion devolucion);
        Task<Devolucion> DeleteDevolucion(int id);
    }
}