using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class DetalleProducto
    {
        [Key]
        public int IdDetalleProducto { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        public int IdTalla { get; set; }

        [Required]
        public int IdColor { get; set; }
    }
}