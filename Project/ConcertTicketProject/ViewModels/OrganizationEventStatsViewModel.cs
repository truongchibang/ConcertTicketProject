namespace ConcertTicketProject.ViewModels
{
    public class OrganizationEventStatsViewModel
    {
        public string EventName { get; set; }
        public string[] DailySalesLabels { get; set; }
        public int[] DailySalesData { get; set; }
        public string[] DailyRatingLabels { get; set; }
        public double[] DailyRatingData { get; set; }
        public int TotalTicketsSold { get; set; }
        public double AverageRating { get; set; }
    }
}
