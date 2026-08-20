using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class CarritoRepository : ICarritoRepository
    {
        private readonly DatabaseService _context;

        public CarritoRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Carrito>> GetCarrito()
        {
            return await _context.Carrito.ToListAsync();
        }

        // Llamar por Id
        public async Task<Carrito> GetCarritoById(int id)
        {
            return await _context.Carrito
                .FirstOrDefaultAsync(c => c.IdCarrito == id);
        }

        // Crear
        public async Task<Carrito> PostCarrito(Carrito carrito)
        {
            _context.Carrito.Add(carrito);

            await _context.SaveChangesAsync();

            return carrito;
        }

        // Actualizar
        public async Task<Carrito> PutCarrito(Carrito carrito)
        {
            _context.Carrito.Update(carrito);

            await _context.SaveChangesAsync();

            return carrito;
        }

        // Eliminar
        public async Task<Carrito> DeleteCarrito(int id)
        {
            var carrito = await _context.Carrito
                .FirstOrDefaultAsync(c => c.IdCarrito == id);

            if (carrito == null)
            {
                return null;
            }

            _context.Carrito.Remove(carrito);

            await _context.SaveChangesAsync();

            return carrito;
        }
    }
}


