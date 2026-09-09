using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly DatabaseService _context;

        public PagoRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Pago>> GetPago()
        {
            return await _context.Pago.ToListAsync();
        }

        // Llamar por Id
        public async Task<Pago> GetPagoById(int id)
        {
            return await _context.Pago .
                FirstOrDefaultAsync(p => p.IdPago == id);
        }

        // Crear
        public async Task<Pago> PostPago(Pago pago)
        {
            _context.Pago.Add(pago);

            await _context.SaveChangesAsync();

            return pago;
        }

    }
}