using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class Feedback
{
    public int FeedbackId { get; set; }

    public int? CustomerId { get; set; }

    public string? Message { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? Customer { get; set; }
}
