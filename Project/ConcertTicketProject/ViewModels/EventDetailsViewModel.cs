using ConcertTicketProject.ModelsProject;

namespace ConcertTicketProject.ModelsViews
{
    public class EventDetailsViewModel
    {
        public Event Event { get; set; }
        public IEnumerable<Ticket> Tickets { get; set; } = new List<Ticket>();
        public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
        public IEnumerable<Event> SimilarEvents { get; set; } = new List<Event>();
    }
}
