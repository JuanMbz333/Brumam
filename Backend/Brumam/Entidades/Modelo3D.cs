
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Modelo3D
    {
        [Key]
        public int IdModelo3D { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreModelo { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string RutaArchivo { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descripcion { get; set; }

        [StringLength(20)]
        public string? Version { get; set; }

        public int IdProducto { get; set; }

        
    }
}