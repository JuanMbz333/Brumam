using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IEnvioRepository
    {
        Task<List<Envio>> GetEnvio();
        Task<Envio> GetEnvioById(int id);
        Task<Envio> PostEnvio(Envio envio);
        Task<Envio> PutEnvio(Envio envio);
        Task<Envio> DeleteEnvio(int id);
    }
}