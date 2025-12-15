using ConcertTicketProject.Test;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ConcertTicketProject.Services
{
    public interface IAuthService
    {
        Task<bool> Register(string email, string password);

        Task<User> Login(string email, string password, string ip);

        Task SendResetPassword(string email);
        Task<User?> HandleGoogleLoginAsync(ClaimsPrincipal principal, string ip);
    }
}
