using ConcertTicketProject.Repository;
using ConcertTicketProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertTicketProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IStatisticsService _statsService;
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public AdminController(IStatisticsService statsService, IUserRepository userRepository, IAuditLogRepository auditLogRepository)
        {
            _statsService = statsService;
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = await _statsService.GetAdminDashboardAsync();
            return View(model);
        }

        public async Task<IActionResult> ManageUsers(string search = "")
        {
            var users = await _userRepository.GetAllAsync();
            if (!string.IsNullOrEmpty(search))
                users = users.Where(u => u.Email.Contains(search)).ToList();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActive(int userId, bool isActive)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return NotFound();

            user.IsActive = isActive;
            await _userRepository.UpdateAsync(user);

            await _auditLogRepository.LogAction(HttpContext.Session.GetInt32("UserId"), "User Toggle", $"Toggled user {userId} to {isActive}","Manage User");
            TempData["Success"] = "Cập nhật trạng thái thành công";
            return RedirectToAction("ManageUsers");
        }

        public async Task<IActionResult> ViewUserLogs(int userId)
        {
            var logs = await _auditLogRepository.GetByUserIdAsync(userId);
            ViewBag.UserEmail = (await _userRepository.GetByIdAsync(userId)).Email;
            return View(logs);
        }
    }
}
