using ConcertTicketProject.ModelsProject;
using ConcertTicketProject.Repository;
using ConcertTicketProject.Services;
using ConcertTicketProject.Services.Execute;
using ConcertTicketProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConcertTicketProject.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IEventRepository _eventRepository;
        private readonly IStatisticsService _statisticsService;
        private readonly ICloudinaryService _cloudinaryService;

        public DashboardController(IUserRepository userRepository, IEventRepository eventRepository, IStatisticsService statisticsService, ICloudinaryService cloudinaryService)
        {
            _userRepository = userRepository;
            _eventRepository = eventRepository;
            _statisticsService = statisticsService;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<IActionResult> Index()
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (userIdNullable == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (user.RoleId == 3)
                return RedirectToAction("Index", "Home");
            if (user.RoleId == 1)
                return View("AdminDashboard", await _statisticsService.GetAdminDashboardAsync());
            if (user.RoleId == 2)
                return View("OrganizationDashboard", await _eventRepository.GetEventsByOrganizationAsync(userId));
            return Forbid();
        }

        [HttpGet]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> CreateEventAsync()
        {
            ViewBag.Categories = new SelectList(await _eventRepository.GetCategoriesAsync(), "Id", "Name");
            return View(new Event());
        }

        [HttpPost]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> CreateEvent(Event model, List<Ticket> tickets, IFormFile imageFile)
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (userIdNullable == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!ModelState.IsValid || tickets == null || !tickets.Any())
            {
                TempData["Error"] = "Vui lòng thêm ít nhất một loại vé.";
                ViewBag.Categories = new SelectList(await _eventRepository.GetCategoriesAsync(), "Id", "Name");
                return View(model);
            }
            if (imageFile != null && imageFile.Length > 0)
            {
                model.ImageUrl = await _cloudinaryService.UploadImageAsync(imageFile);
            }
            var userId = userIdNullable.Value;
            model.Tickets = tickets;
            await _eventRepository.CreateEventAsync(model, userId);
            TempData["Success"] = "Tạo sự kiện thành công!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> EventStats(int id)
        {
            var evt = await _eventRepository.GetEventByIdAsync(id);
            if (evt == null)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || evt.UserId != userId.Value)
                return NotFound();

            var stats = await _statisticsService.GetEventStatisticsAsync(id);

            var model = new EventStatisticsViewModel
            {
                Event = evt,
                TotalTicketsSold = stats.TotalTicketsSold,
                TotalRevenue = stats.TotalRevenue,
                TicketTypeSales = stats.TicketTypeSales,
                MonthlyRevenueLabels = stats.MonthlyRevenueLabels,
                MonthlyRevenueData = stats.MonthlyRevenueData,
            };
            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> EventRequests()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await _eventRepository.GetChangeRequestsByOrganizationAsync(userId.Value);

            return View(requests);
        }

        [HttpGet]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> EditEvent(int id)
        {
            var eventItem = await _eventRepository.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }
            return View(eventItem);
        }

        [HttpPost]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> EditEvent(int id, DateTime newDate, string newVenue, string reason)
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (userIdNullable == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;
            await _eventRepository.UpdateEventAsync(id, newDate, newVenue, reason, userId);
            TempData["Success"] = "Yêu cầu thay đổi đã gửi (nếu cần duyệt).";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return View(users);
        }

        [HttpGet]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> AdminStats()
        {
            return View(await _statisticsService.GetAdminDashboardAsync());
        }

        [HttpGet]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Không cho Admin tự chỉnh sửa chính mình (tùy chọn, khuyến khích)
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId.HasValue && user.Id == currentUserId.Value)
            {
                TempData["Error"] = "Bạn không thể chỉnh sửa tài khoản Admin của chính mình.";
                return RedirectToAction("ManageUsers");
            }
            var choosen = await _userRepository.GetByIdAsync(currentUserId.Value);
            if (currentUserId.HasValue && user.RoleId == choosen.RoleId)
            {
                TempData["Error"] = "Bạn không thể chỉnh sửa tài khoản Admin.";
                return RedirectToAction("ManageUsers");
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                CurrentRoleId = (int)user.RoleId,
                IsActive = (bool)user.IsActive
            };

            ViewBag.Roles = new List<SelectListItem>
            {
                new SelectListItem { Value = "1", Text = "Admin" },
                new SelectListItem { Value = "2", Text = "Organization" },
                new SelectListItem { Value = "3", Text = "Customer" }
             };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "1")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Admin" },
            new SelectListItem { Value = "2", Text = "Organization" },
            new SelectListItem { Value = "3", Text = "Customer" }
        };
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId.HasValue && user.Id == currentUserId.Value)
            {
                TempData["Error"] = "Bạn không thể thay đổi tài khoản Admin của chính mình.";
                return RedirectToAction("ManageUsers");
            }
            var choosen = await _userRepository.GetByIdAsync(currentUserId.Value);
            if (currentUserId.HasValue && user.RoleId == choosen.RoleId)
            {
                TempData["Error"] = "Bạn không thể chỉnh sửa tài khoản Admin.";
                return RedirectToAction("ManageUsers");
            }
            user.RoleId = model.NewRoleId;
            user.IsActive = model.IsActive;

            await _userRepository.UpdateAsync(user);

            TempData["Success"] = $"Đã cập nhật người dùng {user.Email} thành công!";
            return RedirectToAction("ManageUsers");
        }

        [HttpGet]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> ApproveChanges()
        {
            var pending = await _eventRepository.GetPendingChangesAsync();
            return View(pending);
        }

        [HttpPost]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> ApproveChange(int requestId, bool approve)
        {
            var userIdNullable = HttpContext.Session.GetInt32("UserId");
            if (userIdNullable == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var userId = userIdNullable.Value;
            if (approve == true)
            {
                await _eventRepository.ApproveChangeAsync(requestId, userId);
            }
            else
            {
                await _eventRepository.RejectChangeAsync(requestId, userId);
            }

            TempData["Success"] = approve ? "Đã duyệt thay đổi." : "Đã từ chối yêu cầu.";
            return RedirectToAction("ApproveChanges");
        }
    }
}