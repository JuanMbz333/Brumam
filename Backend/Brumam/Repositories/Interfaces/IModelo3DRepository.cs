using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IModelo3DRepository
    {
        Task<List<Modelo3D>> GetModelo3D();
        Task<Modelo3D> GetModelo3DById(int id);
        Task<Modelo3D> PostModelo3D(Modelo3D modelo3D);
        Task<Modelo3D> PutModelo3D(Modelo3D modelo3D);
        Task<Modelo3D> DeleteModelo3D(int id);
    }
}