
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class MovimientoInventario
    {
        [Key]
        public int IdMovimientoInventario { get; set; }

        [Required]
        [StringLength(20)]
        public string TipoMovimiento { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        [Required]
        public DateTime FechaMovimiento { get; set; }

        [StringLength(200)]
        public string? Observacion { get; set; }

        public int IdInventario { get; set; }

       
    }
}