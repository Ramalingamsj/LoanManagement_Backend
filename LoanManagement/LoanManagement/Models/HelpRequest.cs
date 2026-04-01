using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class HelpRequest
{
    public int HelpId { get; set; }

    public int? CustomerId { get; set; }

    public string? Issue { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? Customer { get; set; }
}
