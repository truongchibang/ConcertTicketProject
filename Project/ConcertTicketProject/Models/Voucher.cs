using System;
using System.Collections.Generic;

namespace ConcertTicketProject.Models;

public partial class Voucher
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public decimal DiscountPercent { get; set; }

    public DateTime ExpiryDate { get; set; }
}
