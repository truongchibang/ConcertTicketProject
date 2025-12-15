using ConcertTicketProject.Test;

namespace ConcertTicketProject.Repository
{
    public interface IResetTokenRepository
    {
        Task<ResetToken> GetValidTokenAsync(string token);
        Task AddAsync(ResetToken token);
        Task UpdateAsync(ResetToken token);
    }
}
