namespace ConcertTicketProject.ViewModels
{
    public class AdminDashboardViewModel
    {
        public string[] MonthlyRevenueLabels { get; set; }
        public decimal[] MonthlyRevenueData { get; set; }
        public int[] NewUsersData { get; set; }
        public List<TopEventDto> TopEvents { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalUsers { get; set; }
    }
}
