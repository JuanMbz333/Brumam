using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ProductoColorRepository : IProductoColorRepository
    {
        private readonly DatabaseService _context;

        public ProductoColorRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<ProductoColor>> GetProductoColor()
        {
            return await _context.ProductoColor.ToListAsync();
        }

        // Llamar por Id
        public async Task<ProductoColor> GetProductoColorById(int id)
        {
            return await _context.ProductoColor
                .FirstOrDefaultAsync(p => p.IdProductoColor == id);
        }

        // Crear
        public async Task<ProductoColor> PostProductoColor(ProductoColor productoColor)
        {
            _context.ProductoColor.Add(productoColor);

            await _context.SaveChangesAsync();

            return productoColor;
        }

        // Actualizar
        public async Task<ProductoColor> PutProductoColor(ProductoColor productoColor)
        {
            _context.ProductoColor.Update(productoColor);

            await _context.SaveChangesAsync();

            return productoColor;
        }

        // Eliminar
        public async Task<ProductoColor> DeleteProductoColor(int id)
        {
            var productoColor = await _context.ProductoColor
                .FirstOrDefaultAsync(p => p.IdProductoColor == id);

            if (productoColor == null)
            {
                return null;
            }

            _context.ProductoColor.Remove(productoColor);

            await _context.SaveChangesAsync();

            return productoColor;
        }
    }
}