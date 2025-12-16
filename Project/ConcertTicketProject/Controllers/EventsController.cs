using ConcertTicketProject.ModelsViews;
using ConcertTicketProject.SignalR;
using ConcertTicketProject.ModelsProject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _eventRepository;
        private readonly IHubContext<ReviewHub> _hubContext;
        public EventsController(IEventRepository eventRepository, IHubContext<ReviewHub> hubContext)
        {
            _eventRepository = eventRepository;
            _hubContext = hubContext;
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

        [Authorize]
        public async Task<IActionResult> AddReview(int eventId, string comment, int rating)
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (!userIdNullable.HasValue || userIdNullable.Value <= 0)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;
            var eventDetail = await _eventRepository.GetEventByIdAsync(eventId);
            if (eventDetail == null) return NotFound();
            var review = new Review
            {
                UserId = userId,
                EventId = eventId,
                Comment = comment,
                Rating = rating,
                Date = DateTime.Now
            };
            await _eventRepository.AddReviewAsync(review);
            var reviewHtml = await RenderReviewToHtml(review);
            await _hubContext.Clients
                .Group($"Event_{eventId}")
                .SendAsync("ReceiveReview", reviewHtml);
            return RedirectToAction("Details", new { id = eventId });
        }

        private async Task<string> RenderReviewToHtml(Review review)
        {
            var html = $@"
            <div class='review-card rounded bg-light p-4 mb-3 animate__animated animate__fadeIn'>
               <div class='d-flex justify-content-between align-items-start'>
                  <div>
                      <div class='star-rating mb-2'>
                         {string.Join("", Enumerable.Range(1, 5).Select(i =>
                                $"<i class='fas fa-star {(i <= review.Rating ? "text-warning" : "text-muted")}'></i>"))}
                      </div>
                      <p class='mb-1'><strong>Khách hàng #{review.UserId}</strong></p>
                      <p class='mb-2'>{(string.IsNullOrEmpty(review.Comment) ? "<em>Không có bình luận</em>" : review.Comment)}</p>
                  </div>
                  <small class='text-muted'>{review.Date:dd/MM/yyyy HH:mm}</small>
              </div>
            </div>";
            return html;
        }
    }
}
