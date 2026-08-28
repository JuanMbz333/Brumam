using Brumam.Entidades;
using Bruman.Data;
using Brumam.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DatabaseService _context;

        public UsuarioRepository(DatabaseService context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> GetUsuario()
        {
            return await _context.Usuario.ToListAsync();
        }

        // Llamar Por Id
        public async Task<Usuario?> GetUsuarioById(int id)
        {
            return await _context.Usuario
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        // Crear Usuario
        public async Task<bool> PostUsuario(Usuario usuario)
        {
            var correoExiste = await _context.Usuario
                .AnyAsync(u => u.Correo == usuario.Correo);

            if (correoExiste)
            {
                throw new Exception("El correo ya está registrado.");
            }

            var documentoExiste = await _context.Usuario
                .AnyAsync(u => u.Documento == usuario.Documento);

            if (documentoExiste)
            {
                throw new Exception("El documento ya está registrado.");
            }

            await _context.Usuario.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return true;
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