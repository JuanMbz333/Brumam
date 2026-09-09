using Brumam.Entidades;
using Brumam.Data;
using Brumam.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories.Interfaces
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
