using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface INotificacionRepository
    {
        Task<List<Notificacion>> GetNotificacion();
        Task<Notificacion> GetNotificacionById(int id);
        Task<Notificacion> PostNotificacion(Notificacion notificacion);
        Task<Notificacion> PutNotificacion(Notificacion notificacion);
        Task<Notificacion> DeleteNotificacion(int id);
    }
}