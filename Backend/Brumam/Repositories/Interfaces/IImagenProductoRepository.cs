using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IImagenProductoRepository
    {
        Task<List<ImagenProducto>> GetImagenProducto();
        Task<ImagenProducto> GetImagenProductoById(int id);
        Task<ImagenProducto> PostImagenProducto(ImagenProducto imagenProducto);
        Task<ImagenProducto> PutImagenProducto(ImagenProducto imagenProducto);
        Task<ImagenProducto> DeleteImagenProducto(int id);
    }
}