using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Direccion
    {
        [Key]
        public int IdDireccion { get; set; }

        [Key]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(50)]
        public string Departamento { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Ciudad { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Barrio { get; set; }

        [Required]
        [StringLength(150)]
        public string DireccionCompleta { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Complemento { get; set; }

        [StringLength(20)]
        public string? CodigoPostal { get; set; }

        [StringLength(30)]
        public string? TipoDireccion { get; set; }
    }
}