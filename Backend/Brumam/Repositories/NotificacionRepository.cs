using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Brumam.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class NotificacionRepository : INotificacionRepository
    {
        private readonly DatabaseService _context;

        public NotificacionRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar toda la tabla
        public async Task<List<Notificacion>> GetNotificacion()
        {
            return await _context.Notificacion.ToListAsync();
        }

        // Llamar por Id
        public async Task<Notificacion> GetNotificacionById(int id)
        {
            return await _context.Notificacion
                .FirstOrDefaultAsync(n => n.IdNotificacion == id);
        }

        // Crear
        public async Task<Notificacion> PostNotificacion(Notificacion notificacion)
        {
            _context.Notificacion.Add(notificacion);

            await _context.SaveChangesAsync();

            return notificacion;
        }

        // Actualizar
        public async Task<Notificacion> PutNotificacion(Notificacion notificacion)
        {
            _context.Notificacion.Update(notificacion);

            await _context.SaveChangesAsync();

            return notificacion;
        }

        // Eliminar
        public async Task<Notificacion> DeleteNotificacion(int id)
        {
            var notificacion = await _context.Notificacion
                .FirstOrDefaultAsync(n => n.IdNotificacion == id);

            if (notificacion == null)
            {
                return null;
            }

            _context.Notificacion.Remove(notificacion);

            await _context.SaveChangesAsync();

            return notificacion;
        }
    }
}