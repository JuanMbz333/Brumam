using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    
        public interface IRolRepository
        {
            Task<List<Rol>> GetRol();
            Task<Rol> GetRolById(int id);
            Task<Rol> PostRol(Rol rol);
            Task<Rol> PutRol(Rol rol);
            Task<Rol> DeleteRol(int id);
        }
    }

