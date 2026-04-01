using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class BackgroundVerification
{
    public int Id { get; set; }

    public int? LoanId { get; set; }

    public int? OfficerId { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public virtual LoanApplication? Loan { get; set; }

    public virtual User? Officer { get; set; }
}
