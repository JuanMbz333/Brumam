using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    [Table("Ajuste3D")]
    public class Ajuste3D
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdAjuste3D { get; set; }

        [Required]
        public DateTime FechaAjuste { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        [Range(typeof(decimal), "0", "100")]
        public decimal PorcentajeAjuste { get; set; }

        [StringLength(300)]
        public string? Observaciones { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public int IdMedidasCorporales { get; set; }

        [Required]
        public int IdModelo3D { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        public int IdTalla { get; set; }

        [NotMapped]
        public string? TallaRecomendada { get; set; }
    }
}