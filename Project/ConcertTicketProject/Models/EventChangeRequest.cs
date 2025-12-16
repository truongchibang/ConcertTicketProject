using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class EventChangeRequest
{
    public int Id { get; set; }

    public int? EventId { get; set; }

    public DateTime? NewDate { get; set; }

    public string? NewVenue { get; set; }

    public string? Reason { get; set; }

    public string? Status { get; set; }

    public int? RequestedBy { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? RequestDate { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Event? Event { get; set; }

    public virtual User? RequestedByNavigation { get; set; }
}
