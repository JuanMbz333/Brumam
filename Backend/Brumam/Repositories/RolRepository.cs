using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Bruman.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{

        public class RolRepository : IRolRepository
        {
            private readonly DatabaseService _context;

            public RolRepository(DatabaseService context)
            {
                _context = context;
            }

            // Llamar Toda la tabla 
            public async Task<List<Rol>> GetRol()
            {
                return await _context.Rol.ToListAsync();
            }


            // Llamar Por Id
            public async Task<Rol> GetRolById(int id)
            {
                return await _context.Rol.FirstOrDefaultAsync(u => u.IdRol == id);
            }

            public async Task<Rol> PostRol(Rol rol)
            {
                _context.Rol.Add(rol);

                await _context.SaveChangesAsync();

                return rol;
            }

            // Actualizar Usuario
            public async Task<Rol> PutRol(Rol rol)
            {
                _context.Rol.Update(rol);

                await _context.SaveChangesAsync();

                return rol;
            }

            // Eliminar usuario 
            public async Task<Rol> DeleteRol(int id)
            {
                var rol = await _context.Rol
                    .FirstOrDefaultAsync(u => u.IdRol == id);

                if (rol == null)
                {
                    return null;
                }

                _context.Rol.Remove(rol);

                await _context.SaveChangesAsync();

                return rol;
            }
        }
    }


