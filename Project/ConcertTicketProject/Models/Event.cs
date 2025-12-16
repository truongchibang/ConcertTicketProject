using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class Event
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Venue { get; set; } = null!;

    public string? Description { get; set; }

    public string? PriceRange { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsFeatured { get; set; }

    public int Stock { get; set; }

    public int? UserId { get; set; }

    public int? CategoryId { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<EventChangeRequest> EventChangeRequests { get; set; } = new List<EventChangeRequest>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual User? User { get; set; }
}
