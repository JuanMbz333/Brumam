using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Notificacion
    {
        [Key]
        public int IdNotificacion { get; set; }

        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Mensaje { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string TipoNotificacion { get; set; } = string.Empty;

        [Required]
        public DateTime FechaNotificacion { get; set; } = DateTime.Now;

        public bool Leido { get; set; } = false;
    }
}