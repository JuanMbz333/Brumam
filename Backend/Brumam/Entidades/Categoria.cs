
using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Categoria
    {
        [Key]
        public int IdCategoria { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreCategoria { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Descripcion { get; set; }

    }
}