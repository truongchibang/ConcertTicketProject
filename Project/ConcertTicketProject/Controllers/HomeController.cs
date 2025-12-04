using ConcertTicketProject.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

public class HomeController : Controller
{
    private readonly IEventRepository _eventRepository;

    public HomeController(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedEvents = await _eventRepository.GetFeaturedEventsAsync(),
            NewEvents = await _eventRepository.GetNewEventsAsync(),
            BestSellers = await _eventRepository.GetBestSellersAsync(),
            Categories = await _eventRepository.GetCategoriesAsync()
        };
        return View(model);
    }
}