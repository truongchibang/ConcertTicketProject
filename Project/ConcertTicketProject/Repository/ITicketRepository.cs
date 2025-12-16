using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.Repository
{
    public interface ITicketRepository
    {
        Task<Ticket> GetByIdAsync(int? id);
        Task UpdateAsync(Ticket ticket);
        Task SaveChangesAsync();
        // Có thể thêm nếu cần
        Task<List<Ticket>> GetTicketsByEventIdAsync(int eventId);
    }
}
