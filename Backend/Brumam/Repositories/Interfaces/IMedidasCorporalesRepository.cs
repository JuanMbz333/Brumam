using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IMedidasCorporalesRepository
    {
        Task<List<MedidasCorporales>> GetMedidasCorporales();
        Task<MedidasCorporales> GetMedidasCorporalesById(int id);
        Task<MedidasCorporales> PostMedidasCorporales(MedidasCorporales medidasCorporales);
        Task<MedidasCorporales> PutMedidasCorporales(MedidasCorporales medidasCorporales);
        Task<MedidasCorporales> DeleteMedidasCorporales(int id);
    }
}