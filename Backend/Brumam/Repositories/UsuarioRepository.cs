using Brumam.Entidades;
using Bruman.Data;
using Bruman.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bruman.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DatabaseService _context;

        public UsuarioRepository(DatabaseService context)
        {
            _context = context;
        }

        // Llamar Toda la tabla 
        public async Task<List<Usuario>> GetUsuario()
        {
            return await _context.Usuario.ToListAsync();
        }


        // Llamar Por Id
        public async Task<Usuario> GetUsuarioById(int id)
        {
            return await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        public async Task<Usuario> PostUsuario(Usuario usuario)
        {
            _context.Usuario.Add(usuario);

            await _context.SaveChangesAsync();

            return usuario;
        }

        // Actualizar Usuario
        public async Task<Usuario> PutUsuario(Usuario usuario)
        {
            _context.Usuario.Update(usuario);

            await _context.SaveChangesAsync();

            return usuario;
        }

        // Eliminar usuario 
        public async Task<Usuario> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
            {
                return null;
            }

            _context.Usuario.Remove(usuario);

            await _context.SaveChangesAsync();

            return usuario;
        }
    }
}