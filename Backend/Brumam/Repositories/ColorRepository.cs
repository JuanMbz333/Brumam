using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ColorRepository : IColorRepository
    {
        private readonly DatabaseService _context;

        public ColorRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Color>> GetColor()
        {
            return await _context.Color.ToListAsync();
        }

        // Llamar por Id
        public async Task<Color> GetColorById(int id)
        {
            return await _context.Color
                .FirstOrDefaultAsync(c => c.IdColor == id);
        }

        // Crear
        public async Task<Color> PostColor(Color color)
        {
            _context.Color.Add(color);

            await _context.SaveChangesAsync();

            return color;
        }

        // Actualizar
        public async Task<Color> PutColor(Color color)
        {
            _context.Color.Update(color);

            await _context.SaveChangesAsync();

            return color;
        }

        // Eliminar
        public async Task<Color> DeleteColor(int id)
        {
            var color = await _context.Color
                .FirstOrDefaultAsync(c => c.IdColor == id);

            if (color == null)
            {
                return null;
            }

            _context.Color.Remove(color);

            await _context.SaveChangesAsync();

            return color;
        }
    }
}