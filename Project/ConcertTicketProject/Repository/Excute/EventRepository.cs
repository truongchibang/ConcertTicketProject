using ConcertTicketProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Repository.Excute
{
    public class EventRepository : IEventRepository
    {
        private readonly ConcertTicketDbContext _context;

        public EventRepository(ConcertTicketDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _context.Events
                .Where(e => e.IsDeleted != true) 
                .OrderBy(e => e.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Event>> GetFeaturedEventsAsync()
        {
            return await _context.Events.Where(e => e.IsDeleted != true && e.IsFeatured != true).OrderBy(e => e.Date).ToListAsync() ?? new List<Event>();
        }

        public async Task<IEnumerable<Event>> GetNewEventsAsync()
        {
            return await _context.Events.Where(e => e.IsDeleted != true).OrderByDescending(e => e.Date).Take(10).ToListAsync() ?? new List<Event>();
        }

        public async Task<IEnumerable<Event>> GetBestSellersAsync()
        {
            // Simulate best-sellers by low stock or join with Orders for sales count
            return await _context.Events.Where(e => e.IsDeleted != true).OrderBy(e => e.Stock).Take(10).ToListAsync() ?? new List<Event>();
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.ToListAsync() ?? new List<Category>();
        }
    }
}
