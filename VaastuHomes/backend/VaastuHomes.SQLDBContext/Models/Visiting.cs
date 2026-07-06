using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class Visiting
{
    public int VisitingId { get; set; }

    public int CustomerId { get; set; }

    public int PropertyId { get; set; }

    public DateTime VisitingDate { get; set; }

    public string VisitingStatus { get; set; } = null!;

    public string? Feedback { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Property Property { get; set; } = null!;
}
