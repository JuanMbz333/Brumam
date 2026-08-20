
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ReferenciaPago { get; set; }

        [Required]
        public DateTime FechaPago { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue)]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoPago { get; set; } = string.Empty;

        // Llave foránea hacia Pedido
        public int IdPedido { get; set; }

        
    }
}