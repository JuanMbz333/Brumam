using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly DatabaseService _context;

        public ProductoRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Producto>> GetProducto()
        {
            return await _context.Producto.ToListAsync();
        }

        // Llamar por Id
        public async Task<Producto> GetProductoById(int id)
        {
            return await _context.Producto
                .FirstOrDefaultAsync(p => p.IdProducto == id);
        }

        // Crear
        public async Task<Producto> PostProducto(Producto producto)
        {
            _context.Producto.Add(producto);

            await _context.SaveChangesAsync();

            return producto;
        }

        // Actualizar
        public async Task<Producto> PutProducto(Producto producto)
        {
            _context.Producto.Update(producto);

            await _context.SaveChangesAsync();

            return producto;
        }

        // Eliminar
        public async Task<Producto> DeleteProducto(int id)
        {
            var producto = await _context.Producto
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return null;
            }

            _context.Producto.Remove(producto);

            await _context.SaveChangesAsync();

            return producto;
        }
    }
}
