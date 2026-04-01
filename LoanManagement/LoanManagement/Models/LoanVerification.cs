using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class LoanVerification
{
    public int VerificationId { get; set; }

    public int? LoanId { get; set; }

    public int? OfficerId { get; set; }

    public string? VerificationStatus { get; set; }

    public string? Remarks { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public virtual LoanApplication? Loan { get; set; }

    public virtual User? Officer { get; set; }
}
