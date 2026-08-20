using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IAjuste3DRepository
    {
        Task<List<Ajuste3D>> GetAjuste3D();
        Task<Ajuste3D> GetAjuste3DById(int id);
        Task<Ajuste3D> PostAjuste3D(Ajuste3D ajuste3D);
        Task<Ajuste3D> PutAjuste3D(Ajuste3D ajuste3D);
        Task<Ajuste3D> DeleteAjuste3D(int id);
    }
}