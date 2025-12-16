using ConcertTicketProject.ModelsProject;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Repository.Excute
{
    public class ResetTokenRepository : IResetTokenRepository
    {
        private readonly ConcertTicketDbContext _context;
        public ResetTokenRepository(ConcertTicketDbContext context) 
        { 
            _context = context; 
        }

        public async Task<ResetToken> GetValidTokenAsync(string token)
        {
            return await _context.ResetTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == token && rt.Used!= true && rt.ExpiryDate > DateTime.Now);
        }

        public async Task AddAsync(ResetToken token) 
        { 
            _context.ResetTokens.Add(token); 
            await _context.SaveChangesAsync(); 
        }

        public async Task UpdateAsync(ResetToken token)
        {
            _context.ResetTokens.Update(token); 
            await _context.SaveChangesAsync();
        }
    }
}
