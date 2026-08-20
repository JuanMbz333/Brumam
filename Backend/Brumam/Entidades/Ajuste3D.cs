using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Ajuste3D
    {
        [Key]
        public int IdAjuste3D { get; set; }

        [Required]
        public DateTime FechaAjuste { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100)]
        public decimal? PorcentajeAjuste { get; set; }

        [StringLength(30)]
        public string? TallaRecomendada { get; set; }

        [StringLength(300)]
        public string? Observaciones { get; set; }

        public int IdUsuario { get; set; }

        public int IdModelo3D { get; set; }

        public int IdTalla {  get; set; }



       
    }
}