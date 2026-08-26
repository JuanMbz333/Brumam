
using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Color
    {
        [Key]
        public int IdColor { get; set; }

        [Required]
        [StringLength(30)]
        public string NombreColor { get; set; } = string.Empty;
    }
}