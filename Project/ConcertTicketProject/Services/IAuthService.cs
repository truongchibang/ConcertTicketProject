using ConcertTicketProject.ModelsProject;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Security.Claims;

namespace ConcertTicketProject.Services
{
    public interface IAuthService
    {
        Task<bool> Register(string email, string password);

        Task<User> Login(string email, string password, string ip);

        Task SendResetPassword(string email);
        Task<bool> ResetPassword(string token, string newPassword);
        Task<User?> HandleGoogleLoginAsync(ClaimsPrincipal principal, string ip);
    }
}
