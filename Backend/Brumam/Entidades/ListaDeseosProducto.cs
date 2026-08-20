
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class ListaDeseosProducto
    {
        [Key]
        public int IdListaDeseosProducto { get; set; }

        [Required]
        public DateTime FechaAgregado { get; set; }

        public int IdListaDeseos { get; set; }

        public int IdProducto { get; set; }


    }
}