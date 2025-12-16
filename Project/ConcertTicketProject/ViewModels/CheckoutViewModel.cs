using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.ViewModels
{
    public class CheckoutViewModel
    {
        public Event Event { get; set; }
        public List<TicketQuantityViewModel> Tickets { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }
}
