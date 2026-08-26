using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades


{
    public class Rol
    {
        // Llave primaria
        [Key]
        public int IdRol { get; set; }

        // Campo obligatorio
        [Required]
        [StringLength(30)]
        public string NombreRol { get; set; } = string.Empty;

        // Campo opcional
        [StringLength(150)]
        public string? DescripcionRol { get; set; }

        [Required]
        public bool Estado { get; set; } = true;

    }
}