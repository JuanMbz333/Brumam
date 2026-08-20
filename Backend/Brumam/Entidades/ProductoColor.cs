
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class ProductoColor
    {
        [Key]
        public int IdProductoColor { get; set; }

        public int IdProducto { get; set; }

        public int IdColor { get; set; }

      
    }
}