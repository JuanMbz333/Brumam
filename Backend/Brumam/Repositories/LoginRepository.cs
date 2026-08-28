using Brumam.Entidades;
using Brumam.Repositories.Interfaces;
using Bruman.Data;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly DatabaseService _context;

        public LoginRepository(DatabaseService context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Login>> GetLogin()
        {
            return await _context.Login.ToListAsync();
        }

        public async Task<Login?> GetLoginById(int id)
        {
            return await _context.Login.FindAsync(id);
        }

        public async Task<bool> PostLogin(Login login)
        {
            await _context.Login.AddAsync(login);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PutLogin(Login login)
        {
            var data = await _context.Login.FindAsync(login.IdLogin);

            if (data == null)
            {
                return false;
            }

            _context.Entry(data).CurrentValues.SetValues(login);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteLogin(int id)
        {
            var data = await _context.Login.FindAsync(id);

            if (data == null)
            {
                return false;
            }

            _context.Login.Remove(data);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}