
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Devolucion
    {
        [Key]
        public int IdDevolucion { get; set; }

        [Key]
        public int IdDetallePedido { get; set; }

        [Required]
        [StringLength(250)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaSolicitud { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string EstadoDevolucion { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Comentarios { get; set; }
    }
}
