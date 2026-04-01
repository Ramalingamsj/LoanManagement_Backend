using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class LoanApplication
{
    public int LoanId { get; set; }

    public int? CustomerId { get; set; }

    public int? LoanTypeId { get; set; }

    public decimal? Amount { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<BackgroundVerification> BackgroundVerifications { get; set; } = new List<BackgroundVerification>();

    public virtual User? Customer { get; set; }

    public virtual ICollection<LoanAssignment> LoanAssignments { get; set; } = new List<LoanAssignment>();

    public virtual LoanType? LoanType { get; set; }

    public virtual ICollection<LoanVerification> LoanVerifications { get; set; } = new List<LoanVerification>();
}
