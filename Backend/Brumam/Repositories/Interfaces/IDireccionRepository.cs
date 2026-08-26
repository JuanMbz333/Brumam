using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IDireccionRepository
    {
        Task<IEnumerable<Direccion>> GetDireccion();

        Task<Direccion?> GetDireccionById(int id);

        Task<bool> PostDireccion(Direccion direccion);

        Task<bool> PutDireccion(Direccion direccion);

        Task<bool> DeleteDireccion(int id);
    }
}