
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brumam.Entidades
{
    public class Modelo3D
    {
        public int IdModelo3D { get; set; }

        public string NombreModelo { get; set; } = string.Empty;

        public string RutaArchivo { get; set; } = string.Empty;

        public string Version { get; set; } = string.Empty;

    }
}