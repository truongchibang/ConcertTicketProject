using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.Repository
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order> GetByIdAsync(int id);
        Task UpdateAsync(Order order);
        Task SaveChangesAsync();
        Task<List<Order>> GetOrdersByUserIdAsync(int userId);
    }
}
