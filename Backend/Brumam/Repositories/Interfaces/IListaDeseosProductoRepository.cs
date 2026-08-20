using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IListaDeseosProductoRepository
    {
        Task<List<ListaDeseosProducto>> GetListaDeseosProducto();
        Task<ListaDeseosProducto> GetListaDeseosProductoById(int id);
        Task<ListaDeseosProducto> PostListaDeseosProducto(ListaDeseosProducto listaDeseosProducto);
        Task<ListaDeseosProducto> PutListaDeseosProducto(ListaDeseosProducto listaDeseosProducto);
        Task<ListaDeseosProducto> DeleteListaDeseosProducto(int id);
    }
}