using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface ILoginRepository
    {
        Task<IEnumerable<Login>> GetLogin();

        Task<Login?> GetLoginById(int id);

        Task<bool> PostLogin(Login login);

        Task<bool> PutLogin(Login login);

        Task<bool> DeleteLogin(int id);
    }
}
