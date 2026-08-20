using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IPagoRepository
    {
        Task<List<Pago>> GetPago();
        Task<Pago> GetPagoById(int id);
        Task<Pago> PostPago(Pago pago);
        
    }
}