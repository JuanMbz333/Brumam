using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class DetallePedidoRepository : IDetallePedidoRepository
    {
        private readonly DatabaseService _context;

        public DetallePedidoRepository(DatabaseService context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetallePedido>> GetDetallePedido()
        {
            return await _context.DetallePedido.ToListAsync();
        }

        public async Task<DetallePedido?> GetDetallePedidoById(int id)
        {
            return await _context.DetallePedido.FindAsync(id);
        }

        public async Task<bool> PostDetallePedido(DetallePedido detallePedido)
        {
            await _context.DetallePedido.AddAsync(detallePedido);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PutDetallePedido(DetallePedido detallePedido)
        {
            var data = await _context.DetallePedido
                .FindAsync(detallePedido.IdDetallePedido);

            if (data == null)
            {
                return false;
            }

            _context.Entry(data).CurrentValues.SetValues(detallePedido);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteDetallePedido(int id)
        {
            var data = await _context.DetallePedido.FindAsync(id);

            if (data == null)
            {
                return false;
            }

            _context.DetallePedido.Remove(data);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}