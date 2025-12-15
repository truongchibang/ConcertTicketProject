using ConcertTicketProject.ViewModels;

namespace ConcertTicketProject.Services
{
    public interface IStatisticsService
    {
        Task<AdminDashboardViewModel> GetAdminDashboardAsync();
        Task<OrganizationEventStatsViewModel> GetEventStatsAsync(int eventId);
        Task<EventStatisticsViewModel> GetEventStatisticsAsync(int id);
    }
}
