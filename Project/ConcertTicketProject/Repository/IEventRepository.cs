using ConcertTicketProject.Models;

namespace ConcertTicketProject.Repository
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<IEnumerable<Event>> GetFeaturedEventsAsync();
        Task<IEnumerable<Event>> GetNewEventsAsync();
        Task<IEnumerable<Event>> GetBestSellersAsync();
        Task<IEnumerable<Category>> GetCategoriesAsync();
    }
}
