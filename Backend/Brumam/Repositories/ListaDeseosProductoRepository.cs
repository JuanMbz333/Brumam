using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ListaDeseosProductoRepository : IListaDeseosProductoRepository
    {
        private readonly DatabaseService _context;

        public ListaDeseosProductoRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<ListaDeseosProducto>> GetListaDeseosProducto()
        {
            return await _context.ListaDeseosProducto.ToListAsync();
        }

        // Llamar por Id
        public async Task<ListaDeseosProducto> GetListaDeseosProductoById(int id)
        {
            return await _context.ListaDeseosProducto
                .FirstOrDefaultAsync(l => l.IdListaDeseosProducto == id);
        }

        // Crear
        public async Task<ListaDeseosProducto> PostListaDeseosProducto(
            ListaDeseosProducto listaDeseosProducto)
        {
            _context.ListaDeseosProducto.Add(listaDeseosProducto);

            await _context.SaveChangesAsync();

            return listaDeseosProducto;
        }

        // Actualizar
        public async Task<ListaDeseosProducto> PutListaDeseosProducto(
            ListaDeseosProducto listaDeseosProducto)
        {
            _context.ListaDeseosProducto.Update(listaDeseosProducto);

            await _context.SaveChangesAsync();

            return listaDeseosProducto;
        }

        // Eliminar
        public async Task<ListaDeseosProducto> DeleteListaDeseosProducto(int id)
        {
            var listaDeseosProducto = await _context.ListaDeseosProducto
                .FirstOrDefaultAsync(l => l.IdListaDeseosProducto == id);

            if (listaDeseosProducto == null)
            {
                return null;
            }

            _context.ListaDeseosProducto.Remove(listaDeseosProducto);

            await _context.SaveChangesAsync();

            return listaDeseosProducto;
        }
    }
}
