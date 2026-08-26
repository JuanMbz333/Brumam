using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IDetallePedidoRepository
    {
        Task<IEnumerable<DetallePedido>> GetDetallePedido();

        Task<DetallePedido?> GetDetallePedidoById(int id);

        Task<bool> PostDetallePedido(DetallePedido detallePedido);

        Task<bool> PutDetallePedido(DetallePedido detallePedido);

        Task<bool> DeleteDetallePedido(int id);
    }
}