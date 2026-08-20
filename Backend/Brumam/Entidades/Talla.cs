
using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Talla
    {
        [Key]
        public int IdTalla { get; set; }

        [Required]
        [StringLength(10)]
        public string NombreTalla { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public virtual ICollection<ProductoTalla> ProductoTallas { get; set; } = new List<ProductoTalla>();
    }
}