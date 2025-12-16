using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.Repository
{
    public interface IAuditLogRepository
    {
        Task LogAction(int? userId, string action, string changes, string entity);
        Task<List<AuditLog>> GetByUserIdAsync(int id);
        Task<Dictionary<int, DateTime>> GetProcessedTimesForRequestsAsync(IEnumerable<int> requestIds);
    }
}
