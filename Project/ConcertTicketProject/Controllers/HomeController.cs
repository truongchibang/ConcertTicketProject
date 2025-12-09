using Microsoft.AspNetCore.Mvc;
using ConcertTicketProject.Repository;
using ConcertTicketProject.Models;
using System.Threading.Tasks;

public class HomeController : Controller
{
    private readonly IEventRepository _eventRepository;

    public HomeController(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<IActionResult> Index(string search = "", int categoryId = 0, decimal minPrice = 0, decimal maxPrice = 0, string sortBy = "DateAsc", int page = 1)
    {
        const int pageSize = 12;
        var (filteredEvents, totalCount) = await _eventRepository.GetFilteredEventsAsync(search, categoryId, minPrice, maxPrice, sortBy, page, pageSize);

        var model = new HomeViewModel
        {
            FeaturedEvents = await _eventRepository.GetFeaturedEventsAsync(),
            NewEvents = await _eventRepository.GetNewEventsAsync(),
            BestSellers = await _eventRepository.GetBestSellersAsync(),
            Categories = await _eventRepository.GetCategoriesAsync(),
            SameCategoryEvents = await _eventRepository.GetSameCategoryEventsAsync(categoryId > 0 ? categoryId : 1),
            NewestRecommendations = await _eventRepository.GetNewestRecommendationsAsync(),
            BestSellerRecommendations = await _eventRepository.GetBestSellerRecommendationsAsync(),
            SearchQuery = search,
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            SortBy = sortBy,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        return View(model);
    }
}