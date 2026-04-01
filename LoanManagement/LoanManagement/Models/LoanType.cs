using System;
using System.Collections.Generic;

namespace LoanManagement.Models;

public partial class LoanType
{
    public int LoanTypeId { get; set; }

    public string? TypeName { get; set; }

    public string? Description { get; set; }

    public decimal? MaxAmount { get; set; }

    public decimal? InterestRate { get; set; }

    public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
