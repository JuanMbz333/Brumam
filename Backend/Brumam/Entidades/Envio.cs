
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Envio
    {
        [Key]
        public int IdEnvio { get; set; }

        [Required]
        public int IdPedido { get; set; }

        [Key]
        public int IdDireccion { get; set; }

        [Required]
        [StringLength(60)]
        public string EmpresaTransportadora { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NumeroGuia { get; set; } = string.Empty;

        public DateTime? FechaEnvio { get; set; }

        public DateTime? FechaEstimadaEntrega { get; set; }

        public DateTime? FechaEntrega { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoEnvio { get; set; } = string.Empty;
    }
}