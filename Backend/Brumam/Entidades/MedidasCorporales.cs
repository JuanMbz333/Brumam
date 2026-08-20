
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
        [Range(1, 300)]
        public decimal Altura { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 300)]
        public decimal? Peso { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 300)]
        public decimal Cintura { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 300)]
        public decimal Cadera { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(1, 300)]
        public decimal Tiro { get; set; }

        [Required]
        [StringLength(20)]
        public string Genero { get; set; } = string.Empty;

        [Required]
        public DateTime FechaRegistro { get; set; }

        public int IdUsuario { get; set; }

       
    }
}