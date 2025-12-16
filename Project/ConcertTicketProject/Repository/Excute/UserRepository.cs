using ConcertTicketProject.ModelsProject;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Repository.Excute
{
    public class UserRepository : IUserRepository
    {
        private readonly ConcertTicketDbContext _context;
        public UserRepository(ConcertTicketDbContext context) 
        {
            _context = context;
        }
        public async Task AddAsync(User user)
        {
            _context.Users.Add(user); 
            await _context.SaveChangesAsync();
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user); 
            await _context.SaveChangesAsync();
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
