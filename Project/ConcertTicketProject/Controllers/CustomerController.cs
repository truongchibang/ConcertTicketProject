using ConcertTicketProject.Repository;
using ConcertTicketProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        public CustomerController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        [Authorize(Roles = "3")]
        public async Task<IActionResult> MyTickets()
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (!userIdNullable.HasValue || userIdNullable.Value <= 0)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;

            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);

            var viewModel = orders.Select(order => new MyTicketOrderViewModel
            {
                OrderId = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,

                EventName = order.OrderItems.FirstOrDefault()?.Ticket.Event.Name ?? "Không xác định",
                EventImageUrl = order.OrderItems.FirstOrDefault()?.Ticket.Event.ImageUrl ?? "https://via.placeholder.com/400x300",
                EventDate = order.OrderItems.FirstOrDefault()?.Ticket.Event.Date ?? DateTime.MinValue,
                EventVenue = order.OrderItems.FirstOrDefault()?.Ticket.Event.Venue ?? "Không xác định",

                OrderItems = order.OrderItems.Select(oi => new OrderItemDetail
                {
                    TicketType = oi.Ticket.Type,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            }).ToList();

            return View(viewModel);
        }
    }
}
