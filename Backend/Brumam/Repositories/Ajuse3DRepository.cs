using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class Ajuste3DRepository : IAjuste3DRepository
    {
        private readonly DatabaseService _context;

        public Ajuste3DRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Ajuste3D>> GetAjuste3D()
        {
            return await _context.Ajuste3D.ToListAsync();
        }

        // Llamar por Id
        public async Task<Ajuste3D> GetAjuste3DById(int id)
        {
            return await _context.Ajuste3D
                .FirstOrDefaultAsync(a => a.IdAjuste3D == id);
        }

        // Crear
        public async Task<Ajuste3D> PostAjuste3D(Ajuste3D ajuste3D)
        {
            _context.Ajuste3D.Add(ajuste3D);

            await _context.SaveChangesAsync();

            return ajuste3D;
        }

        // Actualizar
        public async Task<Ajuste3D> PutAjuste3D(Ajuste3D ajuste3D)
        {
            _context.Ajuste3D.Update(ajuste3D);

            await _context.SaveChangesAsync();

            return ajuste3D;
        }

        // Eliminar
        public async Task<Ajuste3D> DeleteAjuste3D(int id)
        {
            var ajuste3D = await _context.Ajuste3D
                .FirstOrDefaultAsync(a => a.IdAjuste3D == id);

            if (ajuste3D == null)
            {
                return null;
            }

            _context.Ajuste3D.Remove(ajuste3D);

            await _context.SaveChangesAsync();

            return ajuste3D;
        }
    }
}