using ConcertTicketProject.ModelsProject;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ConcertTicketProject.Repository
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ConcertTicketDbContext _context;

        public TicketRepository(ConcertTicketDbContext context)
        {
            _context = context;
        }

        public async Task<Ticket> GetByIdAsync(int? id)
        {
            return await _context.Tickets.FindAsync(id);
        }

        public async Task<List<Ticket>> GetTicketsByEventIdAsync(int eventId)
        {
            return await _context.Tickets
                .Where(t => t.EventId == eventId)
                .ToListAsync();
        }

        public async Task UpdateAsync(Ticket ticket)
        {
            _context.Tickets.Update(ticket);
            // Không SaveChanges ở đây, để controller quyết định
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}