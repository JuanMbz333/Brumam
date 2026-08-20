using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class DevolucionRepository : IDevolucionRepository
    {
        private readonly DatabaseService _context;

        public DevolucionRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Devolucion>> GetDevolucion()
        {
            return await _context.Devolucion.ToListAsync();
        }

        // Llamar por Id
        public async Task<Devolucion> GetDevolucionById(int id)
        {
            return await _context.Devolucion
                .FirstOrDefaultAsync(d => d.IdDevolucion == id);
        }

        // Crear
        public async Task<Devolucion> PostDevolucion(Devolucion devolucion)
        {
            _context.Devolucion.Add(devolucion);

            await _context.SaveChangesAsync();

            return devolucion;
        }

        // Actualizar
        public async Task<Devolucion> PutDevolucion(Devolucion devolucion)
        {
            _context.Devolucion.Update(devolucion);

            await _context.SaveChangesAsync();

            return devolucion;
        }

        // Eliminar
        public async Task<Devolucion> DeleteDevolucion(int id)
        {
            var devolucion = await _context.Devolucion
                .FirstOrDefaultAsync(d => d.IdDevolucion == id);

            if (devolucion == null)
            {
                return null;
            }

            _context.Devolucion.Remove(devolucion);

            await _context.SaveChangesAsync();

            return devolucion;
        }
    }
}