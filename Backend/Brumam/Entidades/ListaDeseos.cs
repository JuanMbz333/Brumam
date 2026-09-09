
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class ListaDeseos
    {

        [Key]
        public int IdListaDeseos { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public int IdUsuario { get; set; }

    }
}