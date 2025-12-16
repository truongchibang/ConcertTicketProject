namespace ConcertTicketProject.Repository
{
    public interface IReservationRepository
    {
        Task<int> CreateReservationAsync(int userId, int ticketId, int quantity, TimeSpan expiry);
        Task ReleaseExpiredReservationsAsync(); // Để background gọi
        Task ConfirmReservationsForOrderAsync(int orderId, IEnumerable<int> reservationIds); // Khi thanh toán thành công
        Task CancelReservationsForOrderAsync(int orderId); // Khi thất bại
    }
}
