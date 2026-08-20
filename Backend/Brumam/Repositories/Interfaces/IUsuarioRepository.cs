using Brumam.Entidades;

namespace Bruman.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<List<Usuario>> GetUsuario();
        Task<Usuario> GetUsuarioById(int id);
        Task<Usuario> PostUsuario(Usuario usuario);
        Task<Usuario> PutUsuario(Usuario usuario);
        Task<Usuario> DeleteUsuario(int id);
    }
}