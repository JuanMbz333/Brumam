using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly DatabaseService _context;

        public InventarioRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Inventario>> GetInventario()
        {
            return await _context.Inventario.ToListAsync();
        }

        // Llamar por Id
        public async Task<Inventario> GetInventarioById(int id)
        {
            return await _context.Inventario
                .FirstOrDefaultAsync(i => i.IdInventario == id);
        }

        // Crear
        public async Task<Inventario> PostInventario(Inventario inventario)
        {
            _context.Inventario.Add(inventario);

            await _context.SaveChangesAsync();

            return inventario;
        }

        // Actualizar
        public async Task<Inventario> PutInventario(Inventario inventario)
        {
            _context.Inventario.Update(inventario);

            await _context.SaveChangesAsync();

            return inventario;
        }

        // Eliminar
        public async Task<Inventario> DeleteInventario(int id)
        {
            var inventario = await _context.Inventario
                .FirstOrDefaultAsync(i => i.IdInventario == id);

            if (inventario == null)
            {
                return null;
            }

            _context.Inventario.Remove(inventario);

            await _context.SaveChangesAsync();

            return inventario;
        }
    }
}