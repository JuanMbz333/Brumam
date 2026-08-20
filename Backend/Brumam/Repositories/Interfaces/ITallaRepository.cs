using Brumam.Entidades;
using Bruman.Data;
using Bruman.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bruman.Repositories.Interfaces
{
    public interface ITallaRepository
    {
        Task<List<Talla>> GetTalla();
        Task<Talla> GetTallaById(int id);
        Task<Talla> PostTalla(Talla talla);
        Task<Talla> PutTalla(Talla talla);
        Task<Talla> DeleteTalla(int id);
    }
}
