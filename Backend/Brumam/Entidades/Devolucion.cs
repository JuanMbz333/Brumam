
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Devolucion
    {
        [Key]
        public int IdDevolucion { get; set; }

        [Required]
        [StringLength(250)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaSolicitud { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoDevolucion { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Observaciones { get; set; }

        public int IdPedido { get; set; }

    }
}
