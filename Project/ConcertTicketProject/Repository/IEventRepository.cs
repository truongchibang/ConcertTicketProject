using ConcertTicketProject.ModelsProject;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetFeaturedEventsAsync();
    Task<IEnumerable<Event>> GetNewEventsAsync(int count);
    Task<IEnumerable<Event>> GetBestSellersAsync(int count);
    Task<IEnumerable<Category>> GetCategoriesAsync();
    Task<IEnumerable<Event>> GetSameCategoryEventsAsync(int? categoryId, int count);
    Task<IEnumerable<Event>> GetNewestRecommendationsAsync(int count);
    Task<IEnumerable<Event>> GetBestSellerRecommendationsAsync(int count);
    Task<Event> GetEventByIdAsync(int eventId);
    Task<List<Event>> GetEventsByOrganizationAsync(int userId);
    Task UpdateEventAsync(int id,DateTime newDate,string newVenue,string reason,int userId);
    Task<List<EventChangeRequest>> GetPendingChangesAsync();
    Task ApproveChangeAsync(int requestId,int adminId);
    Task RejectChangeAsync(int requestId, int adminId);
    Task CreateEventAsync(Event evnt, int userId);
    Task<List<EventChangeRequest>> GetChangeRequestsByOrganizationAsync(int userId);
    Task AddReviewAsync(Review review);
    Task<(IEnumerable<Event> Events, int TotalCount)> GetFilteredEventsAsync(string search, int categoryId, decimal minPrice, decimal maxPrice, string sortBy, int page, int pageSize);
}