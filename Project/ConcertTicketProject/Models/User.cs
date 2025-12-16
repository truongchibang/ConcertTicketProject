using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? RoleId { get; set; }

    public string? LoginHistory { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<EventChangeRequest> EventChangeRequestApprovedByNavigations { get; set; } = new List<EventChangeRequest>();

    public virtual ICollection<EventChangeRequest> EventChangeRequestRequestedByNavigations { get; set; } = new List<EventChangeRequest>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual ICollection<ResetToken> ResetTokens { get; set; } = new List<ResetToken>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Role? Role { get; set; }
}
