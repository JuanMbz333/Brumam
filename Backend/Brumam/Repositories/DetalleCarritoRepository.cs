using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class DetalleCarritoRepository : IDetalleCarritoRepository
    {
        private readonly DatabaseService _context;

        public DetalleCarritoRepository(DatabaseService context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetalleCarrito>> GetDetalleCarrito()
        {
            return await _context.DetalleCarrito.ToListAsync();
        }

        public async Task<DetalleCarrito?> GetDetalleCarritoById(int id)
        {
            return await _context.DetalleCarrito.FindAsync(id);
        }

        public async Task<bool> PostDetalleCarrito(DetalleCarrito detalleCarrito)
        {
            await _context.DetalleCarrito.AddAsync(detalleCarrito);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PutDetalleCarrito(DetalleCarrito detalleCarrito)
        {
            var data = await _context.DetalleCarrito
                .FindAsync(detalleCarrito.IdDetalleCarrito);

            if (data == null)
            {
                return false;
            }

            _context.Entry(data).CurrentValues.SetValues(detalleCarrito);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteDetalleCarrito(int id)
        {
            var data = await _context.DetalleCarrito.FindAsync(id);

            if (data == null)
            {
                return false;
            }

            _context.DetalleCarrito.Remove(data);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}