using ConcertTicketProject.ModelsProject;
using ConcertTicketProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Repository.Excute
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ConcertTicketDbContext _context;
        public AuditLogRepository(ConcertTicketDbContext context)
        {
            _context = context;
        }
        public async Task LogAction(int? userId, string action, string changes, string entity)
        {
            _context.AuditLogs.Add(new AuditLog
            {
                EntityName = entity,
                Action = action,
                UserId = userId,
                Timestamp = DateTime.Now,
                Changes = changes
            });
            await _context.SaveChangesAsync();
        }
        public async Task<List<AuditLog>> GetByUserIdAsync(int id)
        {
            return await _context.AuditLogs.Where(x => x.UserId == id).ToListAsync();
        }

        public async Task<Dictionary<int, DateTime>> GetProcessedTimesForRequestsAsync(IEnumerable<int> requestIds)
        {
            if (!requestIds.Any())
                return new Dictionary<int, DateTime>();

            var requestIdList = requestIds.ToList();

            var relevantLogs = await _context.AuditLogs
                .Where(a => a.Action == "Approve Event Change" || a.Action == "Reject Event Change")
                .ToListAsync(); 
            var processedLogs = relevantLogs
                .Where(a =>
                {
                    if (string.IsNullOrEmpty(a.EntityName))
                        return false;

                    var parts = a.EntityName.Split(' ');
                    if (parts.Length == 0)
                        return false;

                    if (!int.TryParse(parts[^1], out int parsedId)) 
                        return false;

                    return requestIdList.Contains(parsedId);
                })
                .Select(a =>
                {
                    var parts = a.EntityName.Split(' ');
                    int requestId = int.Parse(parts[^1]);
                    return new { RequestId = requestId, a.Timestamp };
                })
                .ToDictionary(x => x.RequestId, x => x.Timestamp);

            return processedLogs;
        }
    }
}
