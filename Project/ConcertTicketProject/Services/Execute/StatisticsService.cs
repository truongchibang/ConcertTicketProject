using ConcertTicketProject.ModelsProject;
using ConcertTicketProject.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConcertTicketProject.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly ConcertTicketDbContext _context;

        public StatisticsService(ConcertTicketDbContext context)
        {
            _context = context;
        }

        // ADMIN: Toàn hệ thống
        public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
        {
            var now = DateTime.Now;
            var startDate = now.AddMonths(-11); // 12 tháng gần nhất

            // Doanh thu theo tháng
            var monthlyRevenue = await _context.Orders
                .Where(o => o.Status == "Confirmed" && o.OrderDate >= startDate)
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(o => o.TotalAmount) })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync();

            // Người dùng mới theo tháng (dùng AuditLogs với Action = "Register")
            var monthlyUsers = await _context.AuditLogs
                .Where(a => a.Action == "Register" && a.Timestamp >= startDate)
                .GroupBy(a => new { a.Timestamp.Year, a.Timestamp.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync();

            // Top 10 event bán chạy (tính từ OrderItems.Quantity)
            var topEvents = await _context.Events
                .Select(e => new
                {
                    Event = e,
                    SoldTickets = e.Tickets.SelectMany(t => t.OrderItems.Where(oi => oi.Order.Status == "Confirmed")).Sum(oi => oi.Quantity)
                })
                .OrderByDescending(x => x.SoldTickets)
                .Take(10)
                .Select(x => new TopEventDto
                {
                    EventName = x.Event.Name,
                    SoldCount = x.SoldTickets,
                    Revenue = x.Event.Tickets.SelectMany(t => t.OrderItems.Where(oi => oi.Order.Status == "Confirmed")).Sum(oi => oi.Price * oi.Quantity)
                })
                .ToListAsync();

            var labels = Enumerable.Range(0, 12).Select(i => now.AddMonths(-11 + i).ToString("MM/yyyy")).ToArray();

            return new AdminDashboardViewModel
            {
                MonthlyRevenueLabels = labels,
                MonthlyRevenueData = labels.Select((l, i) =>
                {
                    var m = now.AddMonths(-11 + i);
                    return monthlyRevenue.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Total ?? 0M;
                }).ToArray(),

                NewUsersData = labels.Select((l, i) =>
                {
                    var m = now.AddMonths(-11 + i);
                    return monthlyUsers.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Count ?? 0;
                }).ToArray(),

                TopEvents = topEvents,
                TotalRevenue = monthlyRevenue.Sum(x => x.Total),
                TotalTicketsSold = topEvents.Sum(x => x.SoldCount),
                TotalUsers = await _context.Users.CountAsync()
            };
        }

        // STAFF/ORGANIZATION: Theo dõi 1 event
        public async Task<OrganizationEventStatsViewModel> GetEventStatsAsync(int eventId)
        {
            var @event = await _context.Events
                .Include(e => e.Tickets)
                .Include(e => e.Reviews)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (@event == null) return null;

            var startDate = DateTime.Now.AddDays(-30);

            // Vé bán theo ngày từ OrderItems
            var dailySales = await _context.OrderItems
                .Where(oi => oi.Ticket.EventId == eventId && oi.Order.Status == "Confirmed" && oi.Order.OrderDate >= startDate)
                .GroupBy(oi => oi.Order.OrderDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .OrderBy(x => x.Date)
                .ToListAsync();

            // Rating theo ngày (trung bình rating)
            var dailyRatings = await _context.Reviews
                .Where(r => r.EventId == eventId && r.Date >= startDate)
                .GroupBy(r => r.Date.Date)
                .Select(g => new { Date = g.Key, AvgRating = g.Average(r => r.Rating) })
                .OrderBy(x => x.Date)
                .ToListAsync();

            var labels = Enumerable.Range(0, 31)
                .Select(i => startDate.AddDays(i).ToString("dd/MM")).ToArray();

            return new OrganizationEventStatsViewModel
            {
                EventName = @event.Name,
                DailySalesLabels = labels,
                DailySalesData = labels.Select(l =>
                {
                    var d = DateTime.ParseExact(l, "dd/MM", null);
                    return dailySales.FirstOrDefault(x => x.Date == d)?.Count ?? 0;
                }).ToArray(),
                DailyRatingLabels = labels,
                DailyRatingData = labels.Select(l =>
                {
                    var d = DateTime.ParseExact(l, "dd/MM", null);
                    return dailyRatings.FirstOrDefault(x => x.Date == d)?.AvgRating ?? 0.0;
                }).ToArray(),
                TotalTicketsSold = await _context.OrderItems
                    .Where(oi => oi.Ticket.EventId == eventId && oi.Order.Status == "Confirmed")
                    .SumAsync(oi => oi.Quantity),
                AverageRating = @event.Reviews.Any() ? @event.Reviews.Average(r => (double)r.Rating) : 0
            };
        }

        public async Task<EventStatisticsViewModel> GetEventStatisticsAsync(int id)
        {
            var evt = await _context.Events
        .Include(e => e.Tickets)
        .Include(e => e.Reviews)
        .FirstOrDefaultAsync(e => e.Id == id);

            if (evt == null)
            {
                return null; // hoặc throw NotFound nếu cần
            }

            // Lấy tất cả OrderItems liên quan đến các Ticket của sự kiện này
            var ticketIds = evt.Tickets.Select(t => t.Id).ToList();

            var orderItems = await _context.OrderItems
                .Where(oi => ticketIds.Contains((int)oi.TicketId))
                .ToListAsync();

            // Tổng vé bán và doanh thu
            var totalTicketsSold = orderItems.Sum(oi => oi.Quantity);
            var totalRevenue = orderItems.Sum(oi => oi.Quantity * oi.Price);

            // Thống kê theo loại vé
            var ticketTypeSales = evt.Tickets.Select(t => new TicketTypeSale
            {
                Type = t.Type,
                Sold = orderItems.Where(oi => oi.TicketId == t.Id).Sum(oi => oi.Quantity),
                Revenue = orderItems.Where(oi => oi.TicketId == t.Id).Sum(oi => oi.Quantity * oi.Price)
            }).OrderByDescending(t => t.Sold).ToList();

            // Doanh thu theo tháng (ví dụ 12 tháng gần nhất)
            var monthlyRevenue = await _context.OrderItems
                .Where(oi => ticketIds.Contains((int)oi.TicketId))
                .GroupBy(oi => new { oi.Order.OrderDate.Year, oi.Order.OrderDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Revenue = g.Sum(oi => oi.Quantity * oi.Price)
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            // Tạo label và data cho biểu đồ (12 tháng gần nhất hoặc có dữ liệu)
            var labels = new List<string>();
            var data = new List<decimal>();

            var startDate = DateTime.Now.AddMonths(-11); // 12 tháng gần nhất
            for (int i = 0; i < 12; i++)
            {
                var monthDate = startDate.AddMonths(i);
                var monthStr = $"Tháng {monthDate.Month}/{monthDate.Year % 100}";
                labels.Add(monthStr);

                var revenue = monthlyRevenue.FirstOrDefault(m => m.Year == monthDate.Year && m.Month == monthDate.Month)?.Revenue ?? 0;
                data.Add(revenue);
            }

            return new EventStatisticsViewModel
            {
                Event = evt,
                TotalTicketsSold = totalTicketsSold,
                TotalRevenue = totalRevenue,
                TicketTypeSales = ticketTypeSales,
                MonthlyRevenueLabels = labels,
                MonthlyRevenueData = data
            };
        }
    }
}