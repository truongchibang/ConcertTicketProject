using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.ViewModels
{
    public class EventStatisticsViewModel
    {
        public Event Event { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public List<TicketTypeSale> TicketTypeSales { get; set; } // { Type, Sold, Revenue }
        public List<string> MonthlyRevenueLabels { get; set; }
        public List<decimal> MonthlyRevenueData { get; set; }
    }
}
