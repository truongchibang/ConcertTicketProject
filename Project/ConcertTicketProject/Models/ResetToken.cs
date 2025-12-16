using System;
using System.Collections.Generic;

namespace ConcertTicketProject.ModelsProject;

public partial class ResetToken
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiryDate { get; set; }

    public bool? Used { get; set; }

    public virtual User? User { get; set; }
}
