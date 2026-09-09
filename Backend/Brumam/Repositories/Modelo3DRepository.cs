using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class Modelo3DRepository : IModelo3DRepository
    {
        private readonly DatabaseService _context;

        public Modelo3DRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Modelo3D>> GetModelo3D()
        {
            return await _context.Modelo3D.ToListAsync();
        }

        // Llamar por Id
        public async Task<Modelo3D> GetModelo3DById(int id)
        {
            return await _context.Modelo3D
                .FirstOrDefaultAsync(m => m.IdModelo3D == id);
        }

        // Crear
        public async Task<Modelo3D> PostModelo3D(Modelo3D modelo3D)
        {
            _context.Modelo3D.Add(modelo3D);

            await _context.SaveChangesAsync();

            return modelo3D;
        }

        // Actualizar
        public async Task<Modelo3D> PutModelo3D(Modelo3D modelo3D)
        {
            _context.Modelo3D.Update(modelo3D);

            await _context.SaveChangesAsync();

            return modelo3D;
        }

        // Eliminar
        public async Task<Modelo3D> DeleteModelo3D(int id)
        {
            var modelo3D = await _context.Modelo3D
                .FirstOrDefaultAsync(m => m.IdModelo3D == id);

            if (modelo3D == null)
            {
                return null;
            }

            _context.Modelo3D.Remove(modelo3D);

            await _context.SaveChangesAsync();

            return modelo3D;
        }
    }
}