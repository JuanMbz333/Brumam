using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        [StringLength(30)]
        public string MetodoPago { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ReferenciaPago { get; set; }

        [Required]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 99999999.99)]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoPago { get; set; } = string.Empty;
    }
}

        
    
