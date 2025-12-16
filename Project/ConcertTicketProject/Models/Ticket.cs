using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class Ticket
{
    public int Id { get; set; }

    public int? EventId { get; set; }

    public string Type { get; set; } = null!;

    public decimal Price { get; set; }

    public int QuantityAvailable { get; set; }

    public virtual Event? Event { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
