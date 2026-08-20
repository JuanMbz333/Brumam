
using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Proveedor
    {
        [Key]
        public int IdProveedor { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreProveedor { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Empresa { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [StringLength(15)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        public string? Direccion { get; set; }

        public virtual ICollection<Producto> Productos { get; set; }
            = new List<Producto>();
    }
}