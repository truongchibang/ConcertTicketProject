namespace ConcertTicketProject.ViewModels
{
    public class OrderItemDetail
    {
        public string TicketType { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal => Quantity * Price;
    }
}
