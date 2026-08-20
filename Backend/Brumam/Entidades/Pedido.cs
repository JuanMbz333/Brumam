
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Pedido
    {
        [Key]
        public int IdPedido { get; set; }

        [Required]
        [StringLength(20)]
        public string NumeroPedido { get; set; } = string.Empty;

        [Required]
        public DateTime FechaPedido { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoPedido { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue)]
        public decimal TotalPedido { get; set; }

        [StringLength(300)]
        public string? Observaciones { get; set; }

        // Llave foránea hacia Usuario
        public int IdUsuario { get; set; }

       
    }
}