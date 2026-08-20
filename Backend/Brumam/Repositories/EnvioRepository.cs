using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class EnvioRepository : IEnvioRepository
    {
        private readonly DatabaseService _context;

        public EnvioRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Envio>> GetEnvio()
        {
            return await _context.Envio.ToListAsync();
        }

        // Llamar por Id
        public async Task<Envio> GetEnvioById(int id)
        {
            return await _context.Envio
                .FirstOrDefaultAsync(e => e.IdEnvio == id);
        }

        // Crear
        public async Task<Envio> PostEnvio(Envio envio)
        {
            _context.Envio.Add(envio);

            await _context.SaveChangesAsync();

            return envio;
        }

        // Actualizar
        public async Task<Envio> PutEnvio(Envio envio)
        {
            _context.Envio.Update(envio);

            await _context.SaveChangesAsync();

            return envio;
        }

        // Eliminar
        public async Task<Envio> DeleteEnvio(int id)
        {
            var envio = await _context.Envio
                .FirstOrDefaultAsync(e => e.IdEnvio == id);

            if (envio == null)
            {
                return null;
            }

            _context.Envio.Remove(envio);

            await _context.SaveChangesAsync();

            return envio;
        }
    }
}