namespace ConcertTicketProject.ViewModels
{
    public class EventChangeRequestViewModel
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime CurrentDate { get; set; }
        public string CurrentVenue { get; set; }

        public DateTime? NewDate { get; set; }
        public string NewVenue { get; set; }
        public string Reason { get; set; }
    }
}
