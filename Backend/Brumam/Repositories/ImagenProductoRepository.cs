using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class ImagenProductoRepository : IImagenProductoRepository
    {
        private readonly DatabaseService _context;

        public ImagenProductoRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<ImagenProducto>> GetImagenProducto()
        {
            return await _context.ImagenProducto.ToListAsync();
        }

        // Llamar por Id
        public async Task<ImagenProducto> GetImagenProductoById(int id)
        {
            return await _context.ImagenProducto
                .FirstOrDefaultAsync(i => i.IdImagenProducto == id);
        }

        // Crear
        public async Task<ImagenProducto> PostImagenProducto(
            ImagenProducto imagenProducto)
        {
            _context.ImagenProducto.Add(imagenProducto);

            await _context.SaveChangesAsync();

            return imagenProducto;
        }

        // Actualizar
        public async Task<ImagenProducto> PutImagenProducto(
            ImagenProducto imagenProducto)
        {
            _context.ImagenProducto.Update(imagenProducto);

            await _context.SaveChangesAsync();

            return imagenProducto;
        }

        // Eliminar
        public async Task<ImagenProducto> DeleteImagenProducto(int id)
        {
            var imagenProducto = await _context.ImagenProducto
                .FirstOrDefaultAsync(i => i.IdImagenProducto == id);

            if (imagenProducto == null)
            {
                return null;
            }

            _context.ImagenProducto.Remove(imagenProducto);

            await _context.SaveChangesAsync();

            return imagenProducto;
        }
    }
}