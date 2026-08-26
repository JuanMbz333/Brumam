
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class DetalleCarrito
    {
        [Key]
        public int IdDetalleCarrito { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 99999999.99)]
        public decimal PrecioUnitario { get; set; }
    }
}
