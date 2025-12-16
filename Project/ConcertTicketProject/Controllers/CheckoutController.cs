using ConcertTicketProject.Repository;
using ConcertTicketProject.Services;
using ConcertTicketProject.ModelsProject;
using ConcertTicketProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConcertTicketProject.Controllers
{
    [Authorize] // Bắt buộc đăng nhập để thanh toán
    public class CheckoutController : Controller
    {
        private readonly IEventRepository _eventRepository;
        private readonly ITicketRepository _ticketRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IReservationRepository _reservationRepository;


        private readonly string _vnpUrl = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
        private readonly string _vnpTmnCode = "ZE08YF3N";
        private readonly string _vnpHashSecret = "GSS7Q7B6JF91MV75FJX7KQH8O76LCPQ4";
        private readonly string _vnpReturnUrl = "https://localhost:7005/Checkout/PaymentCallback";
        public CheckoutController(IEventRepository eventRepository, IOrderRepository orderRepository, IUserRepository userRepository, ITicketRepository ticketRepository = null, IReservationRepository reservationRepository = null)
        {
            _eventRepository = eventRepository;
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _ticketRepository = ticketRepository;
            _reservationRepository = reservationRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int eventId, Dictionary<int, int> quantities)
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (!userIdNullable.HasValue || userIdNullable.Value <= 0)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;
            var evt = await _eventRepository.GetEventByIdAsync(eventId);
            if (evt == null) return NotFound();
            var selectedTickets = new List<TicketQuantityViewModel>();
            decimal totalAmount = 0;
            foreach (var kv in quantities.Where(q => q.Value > 0))
            {
                var ticket = evt.Tickets.FirstOrDefault(t => t.Id == kv.Key);
                if (ticket != null && ticket.QuantityAvailable >= kv.Value)
                {
                    selectedTickets.Add(new TicketQuantityViewModel
                    {
                        Ticket = ticket,
                        Quantity = kv.Value,
                        Subtotal = ticket.Price * kv.Value
                    });
                    totalAmount += ticket.Price * kv.Value;
                }
            }
            if (!selectedTickets.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một loại vé.";
                return RedirectToAction("Details", "Events", new { id = eventId });
            }
            var model = new CheckoutViewModel
            {
                Event = evt,
                Tickets = selectedTickets,
                TotalAmount = totalAmount
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(int eventId, Dictionary<int, int> quantities)
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (!userIdNullable.HasValue || userIdNullable.Value <= 0)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;

            if (quantities == null || !quantities.Any(q => q.Value > 0))
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một loại vé.";
                return RedirectToAction("Details", "Events", new { id = eventId });
            }

            var evt = await _eventRepository.GetEventByIdAsync(eventId);
            if (evt == null)
            {
                TempData["Error"] = "Sự kiện không tồn tại.";
                return RedirectToAction("Details", "Events", new { id = eventId });
            }
            var selectedTickets = new List<TicketQuantityViewModel>();
            decimal totalAmount = 0;
            foreach (var kv in quantities.Where(q => q.Value > 0))
            {
                var ticket = evt.Tickets.FirstOrDefault(t => t.Id == kv.Key);
                if (ticket != null && ticket.QuantityAvailable >= kv.Value)
                {
                    selectedTickets.Add(new TicketQuantityViewModel
                    {
                        Ticket = ticket,
                        Quantity = kv.Value,
                        Subtotal = ticket.Price * kv.Value
                    });
                    totalAmount += ticket.Price * kv.Value;
                }
            }
            if (!selectedTickets.Any())
            {
                TempData["Error"] = "Vé đã hết hoặc số lượng không hợp lệ.";
                return RedirectToAction("Details", "Events", new { id = eventId });
            }

            var reservationIds = new List<int>();
            try
            {
                foreach (var kv in quantities.Where(q => q.Value > 0))
                {
                    var ticket = evt.Tickets.FirstOrDefault(t => t.Id == kv.Key);
                    if (ticket == null || ticket.QuantityAvailable < kv.Value)
                    {
                        throw new InvalidOperationException("Không đủ vé.");
                    }
                    reservationIds.Add(await _reservationRepository.CreateReservationAsync(userId, ticket.Id, kv.Value, TimeSpan.FromMinutes(15)));
                }
            }
            catch
            {
                // Nếu lỗi giữ vé → giải phóng các reservation đã tạo
                await _reservationRepository.CancelReservationsForOrderAsync(0); // 0 nghĩa là không order
                TempData["Error"] = "Không đủ vé. Vui lòng thử lại.";
                return RedirectToAction("Details", "Events", new { id = eventId });
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = "Pending",
                OrderItems = selectedTickets.Select(t => new OrderItem
                {
                    TicketId = t.Ticket.Id,
                    Quantity = t.Quantity,
                    Price = t.Ticket.Price
                }).ToList()
            };
            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            HttpContext.Session.SetString("ReservationIds", string.Join(",", reservationIds));

            var vnpay = new VnPayLibrary();
            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", _vnpTmnCode);
            vnpay.AddRequestData("vnp_Amount", ((long)(totalAmount * 100)).ToString()); // VNPay dùng "xu"
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_ExpireDate", DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", GetIpAddress());
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang #{order.Id} - {evt.Name}");
            vnpay.AddRequestData("vnp_OrderType", "250006");
            vnpay.AddRequestData("vnp_ReturnUrl", _vnpReturnUrl);
            vnpay.AddRequestData("vnp_TxnRef", order.Id.ToString());
            var paymentUrl = vnpay.CreateRequestUrl(_vnpUrl, _vnpHashSecret);
            return Redirect(paymentUrl);
        }

        [HttpGet]
        public async Task<IActionResult> PaymentCallback()
        {
            if (Request.Query.Count > 0)
            {
                var vnpay = new VnPayLibrary();
                foreach (var key in Request.Query.Keys)
                {
                    vnpay.AddResponseData(key, Request.Query[key]);
                }
                var vnpSecureHash = Request.Query["vnp_SecureHash"];
                var orderId = Convert.ToInt64(vnpay.GetResponseData("vnp_TxnRef"));
                var vnpResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                var vnpTransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                bool checkSignature = vnpay.ValidateSignature(vnpSecureHash, _vnpHashSecret);
                if (checkSignature)
                {
                    if (vnpResponseCode == "00" && vnpTransactionStatus == "00")
                    {

                        var order = await _orderRepository.GetByIdAsync((int)orderId);
                        if (order != null)
                        {
                            order.Status = "Confirmed";
                            await _orderRepository.UpdateAsync(order);
                            await _orderRepository.SaveChangesAsync();

                            var reservationIdsStr = HttpContext.Session.GetString("ReservationIds");
                            if (!string.IsNullOrEmpty(reservationIdsStr))
                            {
                                var ids = reservationIdsStr.Split(',').Select(int.Parse);
                                await _reservationRepository.ConfirmReservationsForOrderAsync(order.Id, ids);
                            }
                        }
                        else
                        {
                            var reservationIdsStr = HttpContext.Session.GetString("ReservationIds");
                            if (!string.IsNullOrEmpty(reservationIdsStr))
                            {
                                var ids = reservationIdsStr.Split(',').Select(int.Parse);
                                await _reservationRepository.CancelReservationsForOrderAsync(order.Id);
                            }
                        }
                            TempData["Success"] = $"Thanh toán thành công đơn hàng #{orderId}!";
                        return RedirectToAction("OrderSuccess", new { orderId });
                    }
                    else
                    {
                        TempData["Error"] = "Thanh toán thất bại. Vui lòng thử lại.";
                    }
                }
                else
                {
                    TempData["Error"] = "Chữ ký không hợp lệ.";
                }
            }
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> OrderSuccess(int orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                TempData["Error"] = "Đơn hàng không tồn tại.";
                return RedirectToAction("Index", "Home");
            }
            return View(order);
        }
        private string GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
    }
}