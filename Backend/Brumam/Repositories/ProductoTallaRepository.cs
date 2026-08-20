using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ProductoTallaRepository : IProductoTallaRepository
    {
        private readonly DatabaseService _context;

        public ProductoTallaRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<ProductoTalla>> GetProductoTalla()
        {
            return await _context.ProductoTalla.ToListAsync();
        }

        // Llamar por Id
        public async Task<ProductoTalla> GetProductoTallaById(int id)
        {
            return await _context.ProductoTalla
                .FirstOrDefaultAsync(p => p.IdProductoTalla == id);
        }

        // Crear
        public async Task<ProductoTalla> PostProductoTalla(ProductoTalla productoTalla)
        {
            _context.ProductoTalla.Add(productoTalla);

            await _context.SaveChangesAsync();

            return productoTalla;
        }

        // Actualizar
        public async Task<ProductoTalla> PutProductoTalla(ProductoTalla productoTalla)
        {
            _context.ProductoTalla.Update(productoTalla);

            await _context.SaveChangesAsync();

            return productoTalla;
        }

        // Eliminar
        public async Task<ProductoTalla> DeleteProductoTalla(int id)
        {
            var productoTalla = await _context.ProductoTalla
                .FirstOrDefaultAsync(p => p.IdProductoTalla == id);

            if (productoTalla == null)
            {
                return null;
            }

            _context.ProductoTalla.Remove(productoTalla);

            await _context.SaveChangesAsync();

            return productoTalla;
        }
    }
}