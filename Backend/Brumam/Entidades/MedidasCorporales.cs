
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class MedidasCorporales
    {

        [Key]
        public int IdMedidasCorporales { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 250)]
        public decimal Estatura { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 250)]
        public decimal Cintura { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 250)]
        public decimal Cadera { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 250)]
        public decimal Tiro { get; set; }

        [Required]
        [StringLength(20)]
        public string Genero { get; set; } = string.Empty;

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public int IdUsuario { get; set; }
    }
}