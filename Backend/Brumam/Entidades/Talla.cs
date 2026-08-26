using Microsoft.AspNetCore.Components.Web;
using System.ComponentModel.DataAnnotations;

namespace Brumam.Entidades
{
    public class Talla
    {
        [Key]
        public int IdTalla { get; set; }

        [Required]
        [StringLength(10)]
        public string NombreTalla { get; set; } = string.Empty;

        [Required]
        public bool Estado { get; set; } = true;

    }
}