namespace ConcertTicketProject.ViewModels
{
    public class MyTicketOrderViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }

        public string EventName { get; set; }
        public string EventImageUrl { get; set; }
        public DateTime EventDate { get; set; }
        public string EventVenue { get; set; }

        public List<OrderItemDetail> OrderItems { get; set; } = new();
    }
}
