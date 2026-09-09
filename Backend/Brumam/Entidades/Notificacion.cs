namespace Brumam.Entidades
{
    public class Notificacion
    {
        public int IdNotificacion { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        public string TipoNotificacion { get; set; } = string.Empty;

        public DateTime FechaNotificacion { get; set; }

        public bool Leido { get; set; }

        public int IdUsuario { get; set; }
    }
}