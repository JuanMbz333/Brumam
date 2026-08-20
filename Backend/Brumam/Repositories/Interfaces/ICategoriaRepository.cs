using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> GetCategoria();
        Task<Categoria> GetCategoriaById(int id);
        Task<Categoria> PostCategoria(Categoria categoria);
        Task<Categoria> PutCategoria(Categoria categoria);
        Task<Categoria> DeleteCategoria(int id);
    }
}