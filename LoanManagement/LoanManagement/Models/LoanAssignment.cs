using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class LoanAssignment
{
    public int AssignmentId { get; set; }

    public int? LoanId { get; set; }

    public int? OfficerId { get; set; }

    public DateTime? AssignedDate { get; set; }

    public virtual LoanApplication? Loan { get; set; }

    public virtual User? Officer { get; set; }
}
