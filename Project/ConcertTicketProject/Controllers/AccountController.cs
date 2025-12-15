using ConcertTicketProject.Models;
using ConcertTicketProject.Services;
using ConcertTicketProject.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

//using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ConcertTicketProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password)
        {
            if (await _authService.Register(email, password))
                return RedirectToAction("Login");
            ModelState.AddModelError("", "Email đã tồn tại");
            return View();
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string returnUrl = null)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var user = await _authService.Login(email, password, ip);
            if (user != null)
            {
                // Tạo claims cho authentication
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.RoleId.ToString()) // "1" cho admin, "2" cho organization
        };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                // Sign in để set cookie (phải await)
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                {
                    IsPersistent = true, // Giữ cookie sau đóng browser
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                });
                HttpContext.Session.SetInt32("UserId", user.Id); // Sửa thành SetInt32 để khớp GetInt32
                                                                 // Redirect ưu tiên ReturnUrl nếu an toàn, иначе dựa trên role
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }
                else
                {
                    var roleId = user.RoleId;
                    if (roleId == 3) return LocalRedirect("/Home/Index");
                    if (roleId == 1 || roleId == 2) return LocalRedirect("/Dashboard/Index");
                }
            }
            ModelState.AddModelError("", "Sai email/mật khẩu hoặc khóa");
            return View();
        }

        public IActionResult GoogleLogin(string returnUrl = "/")
        {
            var props = new AuthenticationProperties { RedirectUri = Url.Action("GoogleCallback") };
            props.Items["returnUrl"] = returnUrl;
            return Challenge(props, GoogleDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> GoogleCallback(string returnUrl = "/")
        {
            var authenticateResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!authenticateResult.Succeeded)
                return BadRequest("Google login failed");

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var user = await _authService.HandleGoogleLoginAsync(authenticateResult.Principal, ip);

            if (user == null)
                return BadRequest("Không thể đăng nhập bằng Google");

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserEmail", user.Email);
            var roleId = user.RoleId;
            if (roleId == 3) return LocalRedirect("/Home/Index");
            if (roleId == 1) return LocalRedirect("/Dashboard/Admin");
            if (roleId == 2) return LocalRedirect("/Dashboard/Organization");
            return LocalRedirect(returnUrl);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet] public IActionResult ForgotPassword() 
        {
            return View(); 
        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) 
            {
                return View(model); 
            }
            await _authService.SendResetPassword(model.Email);
            TempData["Success"] = "Link reset mật khẩu đã được gửi đến email của bạn";
            return View();
        }
    }
}
