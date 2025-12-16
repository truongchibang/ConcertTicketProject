using ConcertTicketProject.ModelsProject;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConcertTicketProject.Repository.Excute
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ConcertTicketDbContext _context;

        public OrderRepository(ConcertTicketDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        public async Task<Order> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Ticket)
                .ThenInclude(t => t.Event)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
               .Include(o => o.OrderItems)
               .ThenInclude(oi => oi.Ticket)
               .ThenInclude(t => t.Event)
               .Where(o => o.UserId == userId)
               .OrderByDescending(o => o.OrderDate)
               .ToListAsync();
        }

        public async Task UpdateAsync(Order order)
        {
            _context.Orders.Update(order);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}