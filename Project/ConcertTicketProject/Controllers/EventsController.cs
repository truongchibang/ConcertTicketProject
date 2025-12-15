using ConcertTicketProject.ModelsViews;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConcertTicketProject.Test;

namespace ConcertTicketProject.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _eventRepository;
        public EventsController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var eventDetail = await _eventRepository.GetEventByIdAsync(id);

            if (eventDetail == null) return NotFound();

            var model = new EventDetailsViewModel
            {
                Event = eventDetail,
                Tickets = eventDetail.Tickets,
                Reviews = eventDetail.Reviews.OrderByDescending(r => r.Date).ToList(),
                SimilarEvents = await _eventRepository.GetSameCategoryEventsAsync(eventDetail.CategoryId, 4)
            };

            return View(model);
        }
    }
}
