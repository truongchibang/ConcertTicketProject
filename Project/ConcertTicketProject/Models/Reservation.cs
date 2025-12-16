using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class Reservation
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TicketId { get; set; }

    public int Quantity { get; set; }

    public DateTime ReservedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public int? OrderId { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
