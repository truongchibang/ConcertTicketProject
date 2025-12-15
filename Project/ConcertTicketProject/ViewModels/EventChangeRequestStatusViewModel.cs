namespace ConcertTicketProject.ViewModels
{
    public class EventChangeRequestStatusViewModel
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime? NewDate { get; set; }
        public string? NewVenue { get; set; }
        public int RequestedBy { get; set; }
        public DateTime RequestDate { get; set; }  
        public string Status { get; set; } = "Pending";
        public int? ApprovedBy { get; set; }

        public DateTime? ProcessedAt { get; set; }

        public string StatusDisplay => Status switch
        {
            "Pending" => "Đang chờ duyệt",
            "Approved" => "Đã duyệt",
            "Rejected" => "Bị từ chối",
            _ => Status
        };

        public string StatusBadgeClass => Status switch
        {
            "Pending" => "bg-warning text-dark",
            "Approved" => "bg-success",
            "Rejected" => "bg-danger",
            _ => "bg-secondary"
        };
    }
}
