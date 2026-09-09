using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;


namespace Brumam.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly DatabaseService _context;

        public PedidoRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Pedido>> GetPedido()
        {
            return await _context.Pedido.ToListAsync();
        }

        // Llamar por Id
        public async Task<Pedido> GetPedidoById(int id)
        {
            return await _context.Pedido
                .FirstOrDefaultAsync(p => p.IdPedido == id);
        }

        // Crear
        public async Task<Pedido> PostPedido(Pedido pedido)
        {
            _context.Pedido.Add(pedido);

            await _context.SaveChangesAsync();

            return pedido;
        }

        // Actualizar
        public async Task<Pedido> PutPedido(Pedido pedido)
        {
            _context.Pedido.Update(pedido);

            await _context.SaveChangesAsync();

            return pedido;
        }

        //Eliminar
        public async Task<Pedido?> DeletePedido(int id)
        {
            var pedido = await _context.Pedido
                .FirstOrDefaultAsync(x => x.IdPedido == id);

            if (pedido == null)
            {
                return null;
            }

            _context.Pedido.Remove(pedido);

            await _context.SaveChangesAsync();

            return pedido;
        }
    }
}