using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class AuditLog
{
    public int Id { get; set; }

    public string EntityName { get; set; } = null!;

    public string Action { get; set; } = null!;

    public int? UserId { get; set; }

    public DateTime Timestamp { get; set; }

    public string? Changes { get; set; }

    public virtual User? User { get; set; }
}
