using ConcertTicketProject.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetFeaturedEventsAsync();
    Task<IEnumerable<Event>> GetNewEventsAsync(int count = 10);
    Task<IEnumerable<Event>> GetBestSellersAsync(int count = 10);
    Task<IEnumerable<Category>> GetCategoriesAsync();
    Task<IEnumerable<Event>> GetSameCategoryEventsAsync(int categoryId, int count = 10);
    Task<IEnumerable<Event>> GetNewestRecommendationsAsync(int count = 10);
    Task<IEnumerable<Event>> GetBestSellerRecommendationsAsync(int count = 10);
    // Add for filters/search/sorting/pagination
    Task<(IEnumerable<Event> Events, int TotalCount)> GetFilteredEventsAsync(string search, int categoryId, decimal minPrice, decimal maxPrice, string sortBy, int page, int pageSize);
}