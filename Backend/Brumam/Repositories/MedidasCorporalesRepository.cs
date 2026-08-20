using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class MedidasCorporalesRepository : IMedidasCorporalesRepository
    {
        private readonly DatabaseService _context;

        public MedidasCorporalesRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<MedidasCorporales>> GetMedidasCorporales()
        {
            return await _context.MedidasCorporales.ToListAsync();
        }

        // Llamar por Id
        public async Task<MedidasCorporales> GetMedidasCorporalesById(int id)
        {
            return await _context.MedidasCorporales.FirstOrDefaultAsync(m => m.IdMedidasCorporales == id);
        }

        // Crear
        public async Task<MedidasCorporales> PostMedidasCorporales(
            MedidasCorporales medidasCorporales)
        {
            _context.MedidasCorporales.Add(medidasCorporales);

            await _context.SaveChangesAsync();

            return medidasCorporales;
        }

        // Actualizar
        public async Task<MedidasCorporales> PutMedidasCorporales(
            MedidasCorporales medidasCorporales)
        {
            _context.MedidasCorporales.Update(medidasCorporales);

            await _context.SaveChangesAsync();

            return medidasCorporales;
        }

        // Eliminar
        public async Task<MedidasCorporales> DeleteMedidasCorporales(int id)
        {
            var medidasCorporales = await _context.MedidasCorporales
                .FirstOrDefaultAsync(m => m.IdMedidasCorporales == id);

            if (medidasCorporales == null)
            {
                return null;
            }

            _context.MedidasCorporales.Remove(medidasCorporales);

            await _context.SaveChangesAsync();

            return medidasCorporales;
        }
    }
}