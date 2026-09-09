using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly DatabaseService _context;

        public ProveedorRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Proveedor>> GetProveedor()
        {
            return await _context.Proveedor.ToListAsync();
        }

        // Llamar por Id
        public async Task<Proveedor> GetProveedorById(int id)
        {
            return await _context.Proveedor
                .FirstOrDefaultAsync(p => p.IdProveedor == id);
        }

        // Crear proveedor
        public async Task<Proveedor> PostProveedor(Proveedor proveedor)
        {
            _context.Proveedor.Add(proveedor);

            await _context.SaveChangesAsync();

            return proveedor;
        }

        // Actualizar proveedor
        public async Task<Proveedor> PutProveedor(Proveedor proveedor)
        {
            _context.Proveedor.Update(proveedor);

            await _context.SaveChangesAsync();

            return proveedor;
        }

        // Eliminar proveedor
        public async Task<Proveedor> DeleteProveedor(int id)
        {
            var proveedor = await _context.Proveedor
                .FirstOrDefaultAsync(p => p.IdProveedor == id);

            if (proveedor == null)
            {
                return null;
            }

            _context.Proveedor.Remove(proveedor);

            await _context.SaveChangesAsync();

            return proveedor;
        }
    }
}