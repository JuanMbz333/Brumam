using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IListaDeseosRepository
    {
        Task<List<ListaDeseos>> GetListaDeseos();
        Task<ListaDeseos> GetListaDeseosById(int id);
        Task<ListaDeseos> PostListaDeseos(ListaDeseos listaDeseos);
        Task<ListaDeseos> PutListaDeseos(ListaDeseos listaDeseos);
        Task<ListaDeseos> DeleteListaDeseos(int id);
    }
}