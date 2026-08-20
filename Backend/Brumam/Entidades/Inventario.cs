
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Inventario
    {
        [Key]
        public int IdInventario { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockActual { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockMinimo { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockMaximo { get; set; }

        [Required]
        public DateTime FechaActualizacion { get; set; }

        public int IdProductoTalla { get; set; }

       
    }
}