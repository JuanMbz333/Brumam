
using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Color
    {
        [Key]
        public int IdColor { get; set; }

        [Required]
        [StringLength(30)]
        public string NombreColor { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public virtual ICollection<ProductoColor> ProductoColores { get; set; }
            = new List<ProductoColor>();
    }
}