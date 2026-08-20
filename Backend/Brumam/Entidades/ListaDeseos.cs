
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class ListaDeseos
    {
        [Key]
        public int IdListaDeseos { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; }

        public int IdUsuario { get; set; }

     


    }
}
