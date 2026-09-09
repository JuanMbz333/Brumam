using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IPedidoRepository
    {
        Task<List<Pedido>> GetPedido();
        Task<Pedido> GetPedidoById(int id);
        Task<Pedido> PostPedido(Pedido pedido);
        Task<Pedido> PutPedido(Pedido pedido);
        Task<Pedido?> DeletePedido(int id);


    }
}
