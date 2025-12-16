using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.ViewModels
{
    public class TicketQuantityViewModel
    {
        public Ticket Ticket { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
}
