using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class MovimientoInventarioRepository : IMovimientoInventarioRepository
    {
        private readonly DatabaseService _context;

        public MovimientoInventarioRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<MovimientoInventario>> GetMovimientoInventario()
        {
            return await _context.MovimientoInventario.ToListAsync();
        }

        // Llamar por Id
        public async Task<MovimientoInventario> GetMovimientoInventarioById(int id)
        {
            return await _context.MovimientoInventario.FirstOrDefaultAsync(m => m.IdMovimientoInventario == id);
        }

        // Crear
        public async Task<MovimientoInventario> PostMovimientoInventario(
            MovimientoInventario movimientoInventario)
        {
            _context.MovimientoInventario.Add(movimientoInventario);

            await _context.SaveChangesAsync();

            return movimientoInventario;
        }

        public async Task<bool> PutMovimientoInventario(
    MovimientoInventario movimientoInventario)
        {
            var data = await _context.MovimientoInventario
                .FindAsync(movimientoInventario.IdMovimientoInventario);

            if (data == null)
            {
                return false;
            }

            _context.Entry(data).CurrentValues.SetValues(movimientoInventario);

            await _context.SaveChangesAsync();

            return true;
        }




    }
}