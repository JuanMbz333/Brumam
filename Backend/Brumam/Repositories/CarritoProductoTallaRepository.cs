using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class CarritoProductoTallaRepository : ICarritoProductoTallaRepository
    {
        private readonly DatabaseService _context;

        public CarritoProductoTallaRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<CarritoProductoTalla>> GetCarritoProductoTalla()
        {
            return await _context.CarritoProductoTalla.ToListAsync();
        }

        // Llamar por Id
        public async Task<CarritoProductoTalla> GetCarritoProductoTallaById(int id)
        {
            return await _context.CarritoProductoTalla
                .FirstOrDefaultAsync(c => c.IdCarritoProductoTalla == id);
        }

        // Crear
        public async Task<CarritoProductoTalla> PostCarritoProductoTalla(
            CarritoProductoTalla carritoProductoTalla)
        {
            _context.CarritoProductoTalla.Add(carritoProductoTalla);

            await _context.SaveChangesAsync();

            return carritoProductoTalla;
        }

        // Actualizar
        public async Task<CarritoProductoTalla> PutCarritoProductoTalla(
            CarritoProductoTalla carritoProductoTalla)
        {
            _context.CarritoProductoTalla.Update(carritoProductoTalla);

            await _context.SaveChangesAsync();

            return carritoProductoTalla;
        }

        // Eliminar
        public async Task<CarritoProductoTalla> DeleteCarritoProductoTalla(int id)
        {
            var carritoProductoTalla = await _context.CarritoProductoTalla
                .FirstOrDefaultAsync(c => c.IdCarritoProductoTalla == id);

            if (carritoProductoTalla == null)
            {
                return null;
            }

            _context.CarritoProductoTalla.Remove(carritoProductoTalla);

            await _context.SaveChangesAsync();

            return carritoProductoTalla;
        }
    }
}