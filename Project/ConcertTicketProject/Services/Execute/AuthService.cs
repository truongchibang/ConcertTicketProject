using BCrypt.Net;
using ConcertTicketProject.ModelsProject;
using ConcertTicketProject.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using VMS_G4.Services;

namespace ConcertTicketProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly ConcertTicketDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;
        private readonly IResetTokenRepository _resetTokenRepository;

        public AuthService(ConcertTicketDbContext context, INotificationService notificationService, IAuditLogRepository auditLogRepository, IUserRepository userRepository, IResetTokenRepository resetTokenRepository)
        {
            _context = context;
            _notificationService = notificationService;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
            _resetTokenRepository = resetTokenRepository;
        }

        public async Task<bool> Register(string email, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Email == email))
                return false;
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Email = email,
                PasswordHash = hash,
                RoleId = 3 
            };
            await _userRepository.AddAsync(user);
            var body = $"<h3>Chào mừng đến với ConcertTicket</h3><p>Chúc {email} sắp tới sẽ đặt được những vé sự kiện chất lượng của chúng tôi.</p>";
            await _notificationService.SendEmailAsync(email, "Xin chào người dùng mới", body);
            await LogAction(user.Id, "Register", "User registered");
            return true;
        }

        public async Task<User?> Login(string email, string password, string ip)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                await LogAction(null, "Login Failed", $"Email not found: {email}");
                return null;
            }
            if(user.PasswordHash == null)
            {
                return null;
            }
            if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                if(user.IsActive == false)
                {
                    await LogAction(user.Id, "Login Failed", $"Inactive account login attempt from IP: {ip}");
                    return null;
                }
                await LogAction(user.Id, "Login Success", $"IP: {ip}");
                return user;
            }
            else
            {
                await LogAction(user.Id, "Login Failed", $"Wrong password from IP: {ip}");
                return null;
            }
        }

        public async Task SendResetPassword(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) return;

            var token = Guid.NewGuid().ToString();
            var expiry = DateTime.Now.AddMinutes(15);

            var reset = new ResetToken
            {
                UserId = user.Id,
                Token = token,
                ExpiryDate = expiry
            };
            await _resetTokenRepository.AddAsync(reset);

            var link = $"https://localhost:7005/Account/ResetPassword?token={token}";
            var body = $"<h3>Đặt lại mật khẩu</h3><p>Click <a href='{link}'>vào đây</a> để đặt lại mật khẩu (hiệu lực 15 phút).</p>";

            await _notificationService.SendEmailAsync(email, "Đặt lại mật khẩu", body);
            await LogAction(user.Id, "Password Reset Request", "Reset link sent");
        }

        public async Task<bool> ResetPassword(string token, string newPassword)
        {
            var resetToken = await _resetTokenRepository.GetValidTokenAsync(token);

            if (resetToken == null) return false;

            resetToken.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            resetToken.Used = true;
            await _resetTokenRepository.UpdateAsync(resetToken);

            await LogAction(resetToken.UserId, "Password Reset Success", "Password changed via reset link");
            return true;
        }

        public async Task<User?> HandleGoogleLoginAsync(ClaimsPrincipal principal, string ip)
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            var name = principal.FindFirst(ClaimTypes.Name)?.Value ?? email;
            if (string.IsNullOrEmpty(email))
            {
                await LogAction(null, "Google Login Failed", "No email from Google");
                return null;
            }
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                user = new User
                {
                    Email = email,
                    PasswordHash = "", 
                    RoleId = 3 
                };
                await _userRepository.AddAsync(user);
                var body = $"<h3>Chào mừng {name}!</h3><p>Bạn đã đăng nhập thành công bằng Google. Chúc bạn mua vé vui vẻ!</p>";
                await _notificationService.SendEmailAsync(email, "Chào mừng đến ConcertTicket!", body);
                await LogAction(user.Id, "Google Register", $"New user from Google: {email}");
            }
            else
            {
                await LogAction(user.Id, "Google Login Success", $"IP: {ip}");
            }

            return user;
        }

        private async Task LogAction(int? userId, string action, string changes)
        {
            await _auditLogRepository.LogAction(userId, action, changes, "User");
        }
    }
}