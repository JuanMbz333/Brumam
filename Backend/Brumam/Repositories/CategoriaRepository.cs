using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly DatabaseService _context;

        public CategoriaRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Categoria>> GetCategoria()
        {
            return await _context.Categoria.ToListAsync();
        }

        // Llamar por Id
        public async Task<Categoria> GetCategoriaById(int id)
        {
            return await _context.Categoria.FirstOrDefaultAsync(c => c.IdCategoria == id);
        }

        // Crear
        public async Task<Categoria> PostCategoria(Categoria categoria)
        {
            _context.Categoria.Add(categoria);

            await _context.SaveChangesAsync();

            return categoria;
        }

        // Actualizar
        public async Task<Categoria> PutCategoria(Categoria categoria)
        {
            _context.Categoria.Update(categoria);

            await _context.SaveChangesAsync();

            return categoria;
        }

        // Eliminar
        public async Task<Categoria> DeleteCategoria(int id)
        {
            var categoria = await _context.Categoria
                .FirstOrDefaultAsync(c => c.IdCategoria == id);

            if (categoria == null)
            {
                return null;
            }

            _context.Categoria.Remove(categoria);

            await _context.SaveChangesAsync();

            return categoria;
        }
    }
}