
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class ImagenProducto
    {
        [Key]
        public int IdImagenProducto { get; set; }

        [Required]
        [StringLength(300)]
        public string UrlImagen { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public bool EsPrincipal { get; set; }

        public int IdProducto { get; set; }

      
    }
}