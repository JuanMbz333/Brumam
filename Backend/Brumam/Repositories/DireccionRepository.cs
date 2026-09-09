using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class DireccionRepository : IDireccionRepository
    {
        private readonly DatabaseService _context;

        public DireccionRepository(DatabaseService context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Direccion>> GetDireccion()
        {
            return await _context.Direccion.ToListAsync();
        }

        public async Task<Direccion?> GetDireccionById(int id)
        {
            return await _context.Direccion.FindAsync(id);
        }

        public async Task<bool> PostDireccion(Direccion direccion)
        {
            await _context.Direccion.AddAsync(direccion);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PutDireccion(Direccion direccion)
        {
            var data = await _context.Direccion
                .FindAsync(direccion.IdDireccion);

            if (data == null)
            {
                return false;
            }

            _context.Entry(data).CurrentValues.SetValues(direccion);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteDireccion(int id)
        {
            var data = await _context.Direccion.FindAsync(id);

            if (data == null)
            {
                return false;
            }

            _context.Direccion.Remove(data);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
