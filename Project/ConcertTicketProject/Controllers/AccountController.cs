using ConcertTicketProject.Models;
using ConcertTicketProject.Repository;
using ConcertTicketProject.Services;
using ConcertTicketProject.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;


//using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ConcertTicketProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        public readonly IResetTokenRepository _resetTokenRepository;

        public AccountController(IAuthService authService, IResetTokenRepository resetTokenRepository)
        {
            _authService = authService;
            _resetTokenRepository = resetTokenRepository;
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
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.RoleId.ToString())
        };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                });
                HttpContext.Session.SetInt32("UserId", user.Id); 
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

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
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

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Token không hợp lệ.";
                return RedirectToAction("Login");
            }

            var resetToken = await _resetTokenRepository.GetValidTokenAsync(token);
            if (resetToken == null)
            {
                TempData["Error"] = "Token không hợp lệ hoặc đã hết hạn.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel
            {
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.ResetPassword(model.Token, model.NewPassword);
            if (result)
            {
                TempData["Success"] = "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập với mật khẩu mới.";
                return RedirectToAction("Login");
            }
            else
            {
                TempData["Error"] = "Token không hợp lệ hoặc đã hết hạn.";
                return View(model);
            }
        }
    }
}
