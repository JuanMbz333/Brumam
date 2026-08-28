using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<List<Usuario>> GetUsuario();

        Task<Usuario?> GetUsuarioById(int id);

        Task<bool> PostUsuario(Usuario usuario);

        Task<Usuario> PutUsuario(Usuario usuario);

        Task<Usuario> DeleteUsuario(int id);
    }
}