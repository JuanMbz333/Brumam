using System.ComponentModel.DataAnnotations;


namespace Brumam.Entidades
{
    public class Login
    {
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Contraseña { get; set; } = string.Empty;
    }
}
   