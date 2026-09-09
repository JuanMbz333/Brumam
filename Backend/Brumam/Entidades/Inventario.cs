using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    [Table("Inventario")]
    public class Inventario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdInventario")]
        public int IdInventario { get; set; }

        [Required]
        [Column("IdDetalleProducto")]
        public int IdDetalleProducto { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "El StockActual no puede ser negativo.")]
        [Column("StockActual")]
        public int StockActual { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "El StockMinimo no puede ser negativo.")]
        [Column("StockMinimo")]
        public int StockMinimo { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "El StockMaximo no puede ser negativo.")]
        [Column("StockMaximo")]
        public int StockMaximo { get; set; }

        [Required]
        [Column("FechaActualizacion")]
        public DateTime FechaActualizacion { get; set; }
    }
}