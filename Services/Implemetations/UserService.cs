using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            return await _context.User
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.Password == password &&
                    x.IsActive);
        }
        public async Task CreateAsync(User user)
        {
            user.UserId = Guid.NewGuid();

            user.IsActive = true;

            user.Role = "Petugas";

            var exist = await _context.User
    .AnyAsync(x => x.Email == user.Email);

            if (exist)
            {
                throw new Exception("Email sudah digunakan.");
            }

            _context.User.Add(user);

            await _context.SaveChangesAsync();
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.User.ToListAsync();
        }

        public async Task<bool> IsExistAsync(string email)
        {
            return await _context.User
                .AnyAsync(x => x.Email == email);
        }
    }
}