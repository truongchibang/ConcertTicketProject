using Microsoft.AspNetCore.Mvc;
using ConcertTicketProject;
using ConcertTicketProject.ModelsProject;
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
        //if (User.Identity.IsAuthenticated)
        //{
        //    var roleIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        //    if (int.TryParse(roleIdClaim, out int roleId))
        //    {
        //        if (roleId == 1 || roleId == 2)
        //        {
        //            return RedirectToAction("Index", "Dashboard");
        //        }
        //    }
        //}

        if (maxPrice <= 0) maxPrice = decimal.MaxValue;
        
        const int pageSize = 12;
        var (filteredEvents, totalCount) = await _eventRepository.GetFilteredEventsAsync(search, categoryId, minPrice, maxPrice, sortBy, page, pageSize);
        var model = new HomeViewModel
        {
            FeaturedEvents = await _eventRepository.GetFeaturedEventsAsync(),
            NewEvents = await _eventRepository.GetNewEventsAsync(8),
            BestSellers = await _eventRepository.GetBestSellersAsync(8),
            Categories = await _eventRepository.GetCategoriesAsync(),
            SameCategoryEvents = await _eventRepository.GetSameCategoryEventsAsync(categoryId > 0 ? categoryId : 1, 8),
            NewestRecommendations = await _eventRepository.GetNewestRecommendationsAsync(5),
            BestSellerRecommendations = await _eventRepository.GetBestSellerRecommendationsAsync(5),

            FilteredEvents = filteredEvents,
            SearchQuery = search,
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice == decimal.MaxValue ? 0 : maxPrice,
            SortBy = sortBy,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        return View(model);
    }
}