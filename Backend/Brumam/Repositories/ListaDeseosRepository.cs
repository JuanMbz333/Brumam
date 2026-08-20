using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ListaDeseosRepository : IListaDeseosRepository
    {
        private readonly DatabaseService _context;

        public ListaDeseosRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<ListaDeseos>> GetListaDeseos()
        {
            return await _context.ListaDeseos.ToListAsync();
        }

        // Llamar por Id
        public async Task<ListaDeseos> GetListaDeseosById(int id)
        {
            return await _context.ListaDeseos
                .FirstOrDefaultAsync(l => l.IdListaDeseos == id);
        }

        // Crear
        public async Task<ListaDeseos> PostListaDeseos(ListaDeseos listaDeseos)
        {
            _context.ListaDeseos.Add(listaDeseos);

            await _context.SaveChangesAsync();

            return listaDeseos;
        }

        // Actualizar
        public async Task<ListaDeseos> PutListaDeseos(ListaDeseos listaDeseos)
        {
            _context.ListaDeseos.Update(listaDeseos);

            await _context.SaveChangesAsync();

            return listaDeseos;
        }

        // Eliminar
        public async Task<ListaDeseos> DeleteListaDeseos(int id)
        {
            var listaDeseos = await _context.ListaDeseos
                .FirstOrDefaultAsync(l => l.IdListaDeseos == id);

            if (listaDeseos == null)
            {
                return null;
            }

            _context.ListaDeseos.Remove(listaDeseos);

            await _context.SaveChangesAsync();

            return listaDeseos;
        }
    }
}