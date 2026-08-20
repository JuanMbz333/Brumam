using Brumam.Entidades;
using Bruman.Data;
using Bruman.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
        public class TallaRepository : ITallaRepository
        {
            private readonly DatabaseService _context;

            public TallaRepository(DatabaseService context)
            {
                _context = context;
            }

            // Llamar Toda la tabla 
            public async Task<List<Talla>> GetTalla()
            {
                return await _context.Talla.ToListAsync();
            }


            // Llamar Por Id
            public async Task<Talla> GetTallaById(int id)
            {
                return await _context.Talla.FirstOrDefaultAsync(u => u.IdTalla == id);
            }

            public async Task<Talla> PostTalla(Talla talla)
            {
                _context.Talla.Add(talla);

                await _context.SaveChangesAsync();

                return talla;
            }

            // Actualizar Usuario
            public async Task<Talla> PutTalla(Talla talla)
            {
                _context.Talla.Update(talla);

                await _context.SaveChangesAsync();

                return talla;
            }

            // Eliminar usuario 
            public async Task<Talla> DeleteTalla(int id)
            {
                var talla = await _context.Talla
                    .FirstOrDefaultAsync(u => u.IdTalla == id);

                if (talla == null)
                {
                    return null;
                }

                _context.Talla.Remove(talla);

                await _context.SaveChangesAsync();

                return talla;
            }
        }
    }


