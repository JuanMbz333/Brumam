using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IPedidoProductoTallaRepository
    {
        Task<List<PedidoProductoTalla>> GetPedidoProductoTalla();
        Task<PedidoProductoTalla> GetPedidoProductoTallaById(int id);
        Task<PedidoProductoTalla> PostPedidoProductoTalla(PedidoProductoTalla pedidoProductoTalla);
        Task<PedidoProductoTalla> PutPedidoProductoTalla(PedidoProductoTalla pedidoProductoTalla);
        Task<PedidoProductoTalla> DeletePedidoProductoTalla(int id);
    }
}