using ConcertTicketProject.Models;
using ConcertTicketProject.ModelsProject;
using Microsoft.EntityFrameworkCore;

namespace ConcertTicketProject.Repository.Excute
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly ConcertTicketDbContext _context;
        private readonly ITicketRepository _ticketRepository;

        public ReservationRepository(ConcertTicketDbContext context, ITicketRepository ticketRepository)
        {
            _context = context;
            _ticketRepository = ticketRepository;
        }

        public async Task<int> CreateReservationAsync(int userId, int ticketId, int quantity, TimeSpan expiry)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null || ticket.QuantityAvailable < quantity)
            {
                throw new InvalidOperationException("Không đủ vé để giữ.");
            }

            // Trừ tạm thời
            ticket.QuantityAvailable -= quantity;
            await _ticketRepository.UpdateAsync(ticket);

            var reservation = new Reservation
            {
                UserId = userId,
                TicketId = ticketId,
                Quantity = quantity,
                ExpiresAt = DateTime.Now.Add(expiry)
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            return reservation.Id;
        }

        public async Task ReleaseExpiredReservationsAsync()
        {
            var expired = await _context.Reservations
                .Where(r => r.ExpiresAt < DateTime.Now && r.OrderId == null)
                .ToListAsync();

            foreach (var res in expired)
            {
                var ticket = await _ticketRepository.GetByIdAsync(res.TicketId);
                if (ticket != null)
                {
                    ticket.QuantityAvailable += res.Quantity;
                    await _ticketRepository.UpdateAsync(ticket);
                }
            }

            _context.Reservations.RemoveRange(expired);
            await _context.SaveChangesAsync();
        }

        public async Task ConfirmReservationsForOrderAsync(int orderId, IEnumerable<int> reservationIds)
        {
            var reservations = await _context.Reservations
                .Where(r => reservationIds.Contains(r.Id))
                .ToListAsync();

            foreach (var res in reservations)
            {
                res.OrderId = orderId;
            }

            await _context.SaveChangesAsync();
        }

        public async Task CancelReservationsForOrderAsync(int orderId)
        {
            var reservations = await _context.Reservations
                .Where(r => r.OrderId == orderId)
                .ToListAsync();

            foreach (var res in reservations)
            {
                var ticket = await _ticketRepository.GetByIdAsync(res.TicketId);
                if (ticket != null)
                {
                    ticket.QuantityAvailable += res.Quantity;
                    await _ticketRepository.UpdateAsync(ticket);
                }
            }

            _context.Reservations.RemoveRange(reservations);
            await _context.SaveChangesAsync();
        }
    }
}
