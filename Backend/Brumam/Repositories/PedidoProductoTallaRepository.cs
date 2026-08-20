using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class PedidoProductoTallaRepository : IPedidoProductoTallaRepository
    {
        private readonly DatabaseService _context;

        public PedidoProductoTallaRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<PedidoProductoTalla>> GetPedidoProductoTalla()
        {
            return await _context.PedidoProductoTalla.ToListAsync();
        }

        // Llamar por Id
        public async Task<PedidoProductoTalla> GetPedidoProductoTallaById(int id)
        {
            return await _context.PedidoProductoTalla
                .FirstOrDefaultAsync(p => p.IdPedidoProductoTalla == id);
        }

        // Crear
        public async Task<PedidoProductoTalla> PostPedidoProductoTalla(
            PedidoProductoTalla pedidoProductoTalla)
        {
            _context.PedidoProductoTalla.Add(pedidoProductoTalla);

            await _context.SaveChangesAsync();

            return pedidoProductoTalla;
        }

        // Actualizar
        public async Task<PedidoProductoTalla> PutPedidoProductoTalla(
            PedidoProductoTalla pedidoProductoTalla)
        {
            _context.PedidoProductoTalla.Update(pedidoProductoTalla);

            await _context.SaveChangesAsync();

            return pedidoProductoTalla;
        }

        // Eliminar
        public async Task<PedidoProductoTalla> DeletePedidoProductoTalla(int id)
        {
            var pedidoProductoTalla = await _context.PedidoProductoTalla
                .FirstOrDefaultAsync(p => p.IdPedidoProductoTalla == id);

            if (pedidoProductoTalla == null)
            {
                return null;
            }

            _context.PedidoProductoTalla.Remove(pedidoProductoTalla);

            await _context.SaveChangesAsync();

            return pedidoProductoTalla;
        }
    }
}