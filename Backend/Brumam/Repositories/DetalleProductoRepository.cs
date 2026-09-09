using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class DetalleProductoRepository : IDetalleProductoRepository
    {
        private readonly DatabaseService _context;

        public DetalleProductoRepository(DatabaseService context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetalleProducto>> GetDetalleProducto()
        {
            return await _context.DetalleProducto.ToListAsync();
        }

        public async Task<DetalleProducto?> GetDetalleProductoById(int id)
        {
            return await _context.DetalleProducto.FindAsync(id);
        }

        public async Task<bool> PostDetalleProducto(DetalleProducto detalleProducto)
        {
            await _context.DetalleProducto.AddAsync(detalleProducto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PutDetalleProducto(DetalleProducto detalleProducto)
        {
            var data = await _context.DetalleProducto
                .FindAsync(detalleProducto.IdDetalleProducto);

            if (data == null)
            {
                return false;
            }

            _context.Entry(data).CurrentValues.SetValues(detalleProducto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteDetalleProducto(int id)
        {
            var data = await _context.DetalleProducto.FindAsync(id);

            if (data == null)
            {
                return false;
            }

            _context.DetalleProducto.Remove(data);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}